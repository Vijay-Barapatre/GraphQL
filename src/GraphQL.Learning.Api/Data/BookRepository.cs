using GraphQL.Learning.Api.Models;

namespace GraphQL.Learning.Api.Data;

/// <summary>
/// In-memory repository for books, authors, and reviews.
/// 
/// LEARNING NOTE:
/// ===============
/// This is a simple in-memory data store for learning purposes.
/// In production, you would use:
/// - Entity Framework Core with SQL Server
/// - MongoDB
/// - PostgreSQL
/// - Any other database
/// 
/// Hot Chocolate integrates seamlessly with EF Core and provides:
/// - Automatic filtering
/// - Automatic sorting
/// - Automatic pagination
/// </summary>
public class BookRepository
{
    // Simulating database tables with static lists
    private static readonly List<Author> _authors = new();
    private static readonly List<Book> _books = new();
    private static readonly List<Review> _reviews = new();
    
    // Auto-increment IDs
    private static int _nextAuthorId = 1;
    private static int _nextBookId = 1;
    private static int _nextReviewId = 1;

    /// <summary>
    /// Static constructor to seed initial data.
    /// This runs once when the class is first accessed.
    /// </summary>
    static BookRepository()
    {
        SeedData();
    }

    /// <summary>
    /// Seeds the repository with sample data.
    /// </summary>
    private static void SeedData()
    {
        // Create Authors
        var author1 = new Author
        {
            Id = _nextAuthorId++,
            Name = "Robert C. Martin",
            Biography = "Software engineer and author, known as 'Uncle Bob'",
            BirthDate = new DateTime(1952, 12, 5)
        };

        var author2 = new Author
        {
            Id = _nextAuthorId++,
            Name = "Martin Fowler",
            Biography = "Software developer and author specializing in software design",
            BirthDate = new DateTime(1963, 12, 18)
        };

        var author3 = new Author
        {
            Id = _nextAuthorId++,
            Name = "Eric Evans",
            Biography = "Creator of Domain-Driven Design methodology",
            BirthDate = new DateTime(1960, 1, 1)
        };

        _authors.AddRange(new[] { author1, author2, author3 });

        // Create Books
        var book1 = new Book
        {
            Id = _nextBookId++,
            Title = "Clean Code",
            Description = "A Handbook of Agile Software Craftsmanship",
            Price = 39.99m,
            AuthorId = author1.Id,
            Author = author1,
            PublishedDate = new DateTime(2008, 8, 1),
            Isbn = "978-0132350884",
            Genre = "Software Engineering"
        };

        var book2 = new Book
        {
            Id = _nextBookId++,
            Title = "Clean Architecture",
            Description = "A Craftsman's Guide to Software Structure and Design",
            Price = 34.99m,
            AuthorId = author1.Id,
            Author = author1,
            PublishedDate = new DateTime(2017, 9, 12),
            Isbn = "978-0134494166",
            Genre = "Software Architecture"
        };

        var book3 = new Book
        {
            Id = _nextBookId++,
            Title = "Refactoring",
            Description = "Improving the Design of Existing Code",
            Price = 49.99m,
            AuthorId = author2.Id,
            Author = author2,
            PublishedDate = new DateTime(2018, 11, 20),
            Isbn = "978-0134757599",
            Genre = "Software Engineering"
        };

        var book4 = new Book
        {
            Id = _nextBookId++,
            Title = "Domain-Driven Design",
            Description = "Tackling Complexity in the Heart of Software",
            Price = 59.99m,
            AuthorId = author3.Id,
            Author = author3,
            PublishedDate = new DateTime(2003, 8, 30),
            Isbn = "978-0321125217",
            Genre = "Software Architecture"
        };

        _books.AddRange(new[] { book1, book2, book3, book4 });

        // Update author's books collections
        author1.Books.AddRange(new[] { book1, book2 });
        author2.Books.Add(book3);
        author3.Books.Add(book4);

        // Create Reviews
        var reviews = new[]
        {
            new Review
            {
                Id = _nextReviewId++,
                BookId = book1.Id,
                Book = book1,
                ReviewerName = "John Developer",
                Comment = "Essential reading for any developer!",
                Rating = 5,
                CreatedAt = DateTime.UtcNow.AddDays(-30)
            },
            new Review
            {
                Id = _nextReviewId++,
                BookId = book1.Id,
                Book = book1,
                ReviewerName = "Jane Coder",
                Comment = "Changed how I write code forever.",
                Rating = 5,
                CreatedAt = DateTime.UtcNow.AddDays(-15)
            },
            new Review
            {
                Id = _nextReviewId++,
                BookId = book3.Id,
                Book = book3,
                ReviewerName = "Alex Engineer",
                Comment = "Great techniques for improving existing codebases.",
                Rating = 4,
                CreatedAt = DateTime.UtcNow.AddDays(-7)
            },
            new Review
            {
                Id = _nextReviewId++,
                BookId = book4.Id,
                Book = book4,
                ReviewerName = "Sam Architect",
                Comment = "The bible of software design. Dense but rewarding.",
                Rating = 5,
                CreatedAt = DateTime.UtcNow.AddDays(-60)
            }
        };

        _reviews.AddRange(reviews);
        
        // Update book's reviews collections
        book1.Reviews.AddRange(reviews.Where(r => r.BookId == book1.Id));
        book3.Reviews.AddRange(reviews.Where(r => r.BookId == book3.Id));
        book4.Reviews.AddRange(reviews.Where(r => r.BookId == book4.Id));
    }

    #region Author Operations
    
    /// <summary>
    /// Gets all authors.
    /// Used in Step 2: Object Types
    /// </summary>
    public IEnumerable<Author> GetAllAuthors() => _authors.AsReadOnly();

    /// <summary>
    /// Gets an author by ID.
    /// Used in Step 3: Arguments
    /// </summary>
    public Author? GetAuthorById(int id) => _authors.FirstOrDefault(a => a.Id == id);

    /// <summary>
    /// Gets authors by their IDs (batch loading).
    /// Used in Step 9: DataLoader
    /// 
    /// LEARNING NOTE:
    /// This method is crucial for DataLoader - it loads multiple authors
    /// in a single "batch" request, solving the N+1 problem.
    /// </summary>
    public IEnumerable<Author> GetAuthorsByIds(IReadOnlyList<int> ids)
    {
        return _authors.Where(a => ids.Contains(a.Id));
    }

    #endregion

    #region Book Operations

    /// <summary>
    /// Gets all books.
    /// Used in Step 2: Object Types
    /// </summary>
    public IEnumerable<Book> GetAllBooks() => _books.AsReadOnly();

    /// <summary>
    /// Gets a book by ID.
    /// Used in Step 3: Arguments
    /// </summary>
    public Book? GetBookById(int id) => _books.FirstOrDefault(b => b.Id == id);

    /// <summary>
    /// Gets books by author ID.
    /// Used for resolving Author.Books field.
    /// </summary>
    public IEnumerable<Book> GetBooksByAuthorId(int authorId) 
        => _books.Where(b => b.AuthorId == authorId);

    /// <summary>
    /// Adds a new book.
    /// Used in Step 4: Mutations
    /// </summary>
    public Book AddBook(string title, string? description, decimal price, 
                        int authorId, string isbn, string genre)
    {
        var author = GetAuthorById(authorId) 
            ?? throw new ArgumentException($"Author with ID {authorId} not found");

        var book = new Book
        {
            Id = _nextBookId++,
            Title = title,
            Description = description,
            Price = price,
            AuthorId = authorId,
            Author = author,
            PublishedDate = DateTime.UtcNow,
            Isbn = isbn,
            Genre = genre
        };

        _books.Add(book);
        author.Books.Add(book);
        
        return book;
    }

    /// <summary>
    /// Updates an existing book.
    /// Used in Step 4: Mutations
    /// </summary>
    public Book? UpdateBook(int id, string? title = null, string? description = null,
                           decimal? price = null, string? genre = null)
    {
        var book = GetBookById(id);
        if (book == null) return null;

        if (title != null) book.Title = title;
        if (description != null) book.Description = description;
        if (price.HasValue) book.Price = price.Value;
        if (genre != null) book.Genre = genre;

        return book;
    }

    /// <summary>
    /// Deletes a book by ID.
    /// Used in Step 4: Mutations
    /// </summary>
    public bool DeleteBook(int id)
    {
        var book = GetBookById(id);
        if (book == null) return false;

        book.Author?.Books.Remove(book);
        _books.Remove(book);
        
        // Also remove associated reviews
        _reviews.RemoveAll(r => r.BookId == id);
        
        return true;
    }

    #endregion

    #region Review Operations

    /// <summary>
    /// Gets all reviews.
    /// </summary>
    public IEnumerable<Review> GetAllReviews() => _reviews.AsReadOnly();

    /// <summary>
    /// Gets reviews for a specific book.
    /// </summary>
    public IEnumerable<Review> GetReviewsByBookId(int bookId) 
        => _reviews.Where(r => r.BookId == bookId);

    /// <summary>
    /// Adds a new review.
    /// Used in Step 4: Mutations
    /// </summary>
    public Review AddReview(int bookId, string reviewerName, string comment, int rating)
    {
        var book = GetBookById(bookId)
            ?? throw new ArgumentException($"Book with ID {bookId} not found");

        if (rating < 1 || rating > 5)
            throw new ArgumentException("Rating must be between 1 and 5");

        var review = new Review
        {
            Id = _nextReviewId++,
            BookId = bookId,
            Book = book,
            ReviewerName = reviewerName,
            Comment = comment,
            Rating = rating,
            CreatedAt = DateTime.UtcNow
        };

        _reviews.Add(review);
        book.Reviews.Add(review);
        
        return review;
    }

    #endregion

    #region Search and Filter Methods
    
    /// <summary>
    /// Searches books by title or genre.
    /// Used in Step 7: Filtering
    /// </summary>
    public IEnumerable<Book> SearchBooks(string? title = null, string? genre = null, 
                                         decimal? minPrice = null, decimal? maxPrice = null)
    {
        var query = _books.AsEnumerable();

        if (!string.IsNullOrEmpty(title))
            query = query.Where(b => b.Title.Contains(title, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrEmpty(genre))
            query = query.Where(b => b.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase));

        if (minPrice.HasValue)
            query = query.Where(b => b.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(b => b.Price <= maxPrice.Value);

        return query;
    }

    #endregion
}
