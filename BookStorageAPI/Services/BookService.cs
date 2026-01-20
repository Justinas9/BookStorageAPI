using Microsoft.EntityFrameworkCore;
using BookStorageAPI.Data;
using BookStorageAPI.DTOs;
using BookStorageAPI.Models;

namespace BookStorageAPI.Services
{
    public class BookService : IBookService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<BookService> _logger;

        public BookService(ApplicationDbContext context, ILogger<BookService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<BookDto>> GetAllBooksAsync()
        {
            var books = await _context.Books
                .Include(b => b.Authors)
                .OrderBy(b => b.Title)
                .ToListAsync();

            return books.Select(MapToDto);
        }

        public async Task<BookDto?> GetBookByIdAsync(int id)
        {
            var book = await _context.Books
                .Include(b => b.Authors)
                .FirstOrDefaultAsync(b => b.Id == id);

            return book == null ? null : MapToDto(book);
        }

        public async Task<BookDto> CreateBookAsync(CreateBookDto bookDto)
        {
            // Patikrinti ar ISBN jau egzistuoja
            if (await IsbnExistsAsync(bookDto.ISBN))
            {
                throw new InvalidOperationException($"Knyga su ISBN '{bookDto.ISBN}' jau egzistuoja sistemoje.");
            }

            // Validacija
            if (bookDto.Authors == null || !bookDto.Authors.Any())
            {
                throw new InvalidOperationException("Knyga turi turėti bent vieną autorių.");
            }

            var book = new Book
            {
                ISBN = bookDto.ISBN.Trim(),
                Title = bookDto.Title.Trim(),
                Pages = bookDto.Pages,
                Description = bookDto.Description?.Trim(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Authors = bookDto.Authors.Select(a => new Author
                {
                    Name = a.Name.Trim(),
                    Surname = a.Surname.Trim()
                }).ToList()
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Sukurta nauja knyga: {Title} (ISBN: {ISBN})", book.Title, book.ISBN);

            return MapToDto(book);
        }

        public async Task<BookDto?> UpdateBookAsync(int id, UpdateBookDto bookDto)
        {
            var book = await _context.Books
                .Include(b => b.Authors)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
                return null;

            // Patikrinti ISBN unikalumą (išskyrus dabartinę knygą)
            if (await IsbnExistsAsync(bookDto.ISBN, id))
            {
                throw new InvalidOperationException($"Knyga su ISBN '{bookDto.ISBN}' jau egzistuoja sistemoje.");
            }

            // Validacija
            if (bookDto.Authors == null || !bookDto.Authors.Any())
            {
                throw new InvalidOperationException("Knyga turi turėti bent vieną autorių.");
            }

            // Atnaujinti knygos duomenis
            book.ISBN = bookDto.ISBN.Trim();
            book.Title = bookDto.Title.Trim();
            book.Pages = bookDto.Pages;
            book.Description = bookDto.Description?.Trim();
            book.UpdatedAt = DateTime.UtcNow;

            // Ištrinti senus autorius ir pridėti naujus
            _context.Authors.RemoveRange(book.Authors);
            book.Authors = bookDto.Authors.Select(a => new Author
            {
                Name = a.Name.Trim(),
                Surname = a.Surname.Trim(),
                BookId = book.Id
            }).ToList();

            await _context.SaveChangesAsync();

            _logger.LogInformation("Atnaujinta knyga: {Title} (ID: {Id})", book.Title, book.Id);

            return MapToDto(book);
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return false;

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Ištrinta knyga: {Title} (ID: {Id})", book.Title, book.Id);

            return true;
        }

        public async Task<IEnumerable<BookDto>> SearchBooksAsync(string? searchTerm)
        {
            var query = _context.Books.Include(b => b.Authors).AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(b => b.SearchColumn!.Contains(searchTerm));
            }

            var books = await query.OrderBy(b => b.Title).ToListAsync();
            return books.Select(MapToDto);
        }

        public async Task<bool> IsbnExistsAsync(string isbn, int? excludeBookId = null)
        {
            var query = _context.Books.Where(b => b.ISBN == isbn);

            if (excludeBookId.HasValue)
            {
                query = query.Where(b => b.Id != excludeBookId.Value);
            }

            return await query.AnyAsync();
        }

        private static BookDto MapToDto(Book book)
        {
            return new BookDto
            {
                Id = book.Id,
                ISBN = book.ISBN,
                Title = book.Title,
                Pages = book.Pages,
                Description = book.Description,
                Authors = book.Authors.Select(a => new AuthorDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Surname = a.Surname
                }).ToList()
            };
        }
    }
}