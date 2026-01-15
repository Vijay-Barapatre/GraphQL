using GraphQL.Learning.Api.Data;
using GraphQL.Learning.Api.Models;

namespace GraphQL.Learning.Api.GraphQL.Queries;

/// <summary>
/// The root Query type for our GraphQL schema.
/// 
/// LEARNING NOTE - Step 1: Hello World Query
/// ==========================================
/// This class defines all the "entry points" for reading data in GraphQL.
/// Every public method decorated with [GraphQLName] or using conventions
/// becomes a field in the Query type.
/// 
/// GraphQL Schema Generated:
/// ```graphql
/// type Query {
///   hello: String!
///   books: [Book!]!
///   book(id: Int!): Book
///   authors: [Author!]!
///   author(id: Int!): Author
///   searchBooks(title: String, genre: String, minPrice: Decimal, maxPrice: Decimal): [Book!]!
/// }
/// ```
/// 
/// KEY CONCEPTS:
/// 1. Method name → Field name (GetBooks → books)
/// 2. Return type → Field type
/// 3. Parameters → Field arguments
/// 4. Nullable return types → Nullable in schema
/// </summary>
public class Query
{
    /// <summary>
    /// STEP 1: Hello World Query
    /// ==========================
    /// The simplest possible GraphQL query.
    /// 
    /// Example Query:
    /// ```graphql
    /// query {
    ///   hello
    /// }
    /// ```
    /// 
    /// Response:
    /// ```json
    /// {
    ///   "data": {
    ///     "hello": "Hello, GraphQL World! 🚀"
    ///   }
    /// }
    /// ```
    /// </summary>
    public string Hello() => "Hello, GraphQL World! 🚀";

    /// <summary>
    /// STEP 2: Object Types - Get All Books
    /// =====================================
    /// Returns a list of all books with their nested data.
    /// 
    /// Example Query:
    /// ```graphql
    /// query GetAllBooks {
    ///   books {
    ///     id
    ///     title
    ///     price
    ///     author {
    ///       name
    ///     }
    ///   }
    /// }
    /// ```
    /// 
    /// LEARNING NOTE:
    /// Notice how the client can request nested data (author)
    /// in the same query. This is the power of GraphQL!
    /// </summary>
    public IEnumerable<Book> GetBooks([Service] BookRepository repository)
        => repository.GetAllBooks();

    /// <summary>
    /// STEP 3: Arguments - Get Book by ID
    /// ====================================
    /// Demonstrates how to use query arguments.
    /// 
    /// Example Query:
    /// ```graphql
    /// query GetBook($id: Int!) {
    ///   book(id: $id) {
    ///     id
    ///     title
    ///     description
    ///     price
    ///     reviews {
    ///       rating
    ///       comment
    ///     }
    ///   }
    /// }
    /// ```
    /// 
    /// Variables:
    /// ```json
    /// { "id": 1 }
    /// ```
    /// 
    /// LEARNING NOTE:
    /// - The 'id' parameter becomes a required argument (Int!)
    /// - Return type is Book? (nullable) because the book might not exist
    /// - In the schema: book(id: Int!): Book
    /// </summary>
    public Book? GetBook(int id, [Service] BookRepository repository)
        => repository.GetBookById(id);

    /// <summary>
    /// STEP 2: Object Types - Get All Authors
    /// =======================================
    /// Returns all authors with their books.
    /// 
    /// Example Query:
    /// ```graphql
    /// query GetAllAuthors {
    ///   authors {
    ///     name
    ///     biography
    ///     books {
    ///       title
    ///       price
    ///     }
    ///   }
    /// }
    /// ```
    /// </summary>
    public IEnumerable<Author> GetAuthors([Service] BookRepository repository)
        => repository.GetAllAuthors();

    /// <summary>
    /// STEP 3: Arguments - Get Author by ID
    /// =====================================
    /// Example Query:
    /// ```graphql
    /// query GetAuthor {
    ///   author(id: 1) {
    ///     name
    ///     books {
    ///       title
    ///     }
    ///   }
    /// }
    /// ```
    /// </summary>
    public Author? GetAuthor(int id, [Service] BookRepository repository)
        => repository.GetAuthorById(id);

    /// <summary>
    /// STEP 7: Filtering - Search Books
    /// =================================
    /// Demonstrates manual filtering with optional arguments.
    /// 
    /// Example Query:
    /// ```graphql
    /// query SearchBooks {
    ///   searchBooks(genre: "Software Engineering", minPrice: 30) {
    ///     title
    ///     price
    ///     genre
    ///   }
    /// }
    /// ```
    /// 
    /// LEARNING NOTE:
    /// - All parameters are nullable
    /// - Hot Chocolate also provides automatic filtering with [UseFiltering]
    ///   which we'll explore in the Types section
    /// </summary>
    public IEnumerable<Book> SearchBooks(
        string? title,
        string? genre,
        decimal? minPrice,
        decimal? maxPrice,
        [Service] BookRepository repository)
        => repository.SearchBooks(title, genre, minPrice, maxPrice);

    /// <summary>
    /// STEP 7: Filtering - Books with HotChocolate Filtering
    /// ======================================================
    /// This query enables automatic filtering and sorting.
    /// 
    /// Example Query with Filtering:
    /// ```graphql
    /// query {
    ///   filteredBooks(where: { price: { gte: 40 } }) {
    ///     title
    ///     price
    ///   }
    /// }
    /// ```
    /// 
    /// Example Query with Sorting:
    /// ```graphql
    /// query {
    ///   filteredBooks(order: { price: DESC }) {
    ///     title
    ///     price
    ///   }
    /// }
    /// ```
    /// </summary>
    [UseFiltering]
    [UseSorting]
    public IQueryable<Book> GetFilteredBooks([Service] BookRepository repository)
        => repository.GetAllBooks().AsQueryable();

    /// <summary>
    /// STEP 8: Pagination - Books with Pagination
    /// ===========================================
    /// Enables cursor-based pagination using the Connection pattern.
    /// 
    /// Example Query:
    /// ```graphql
    /// query {
    ///   paginatedBooks(first: 2) {
    ///     edges {
    ///       cursor
    ///       node {
    ///         id
    ///         title
    ///       }
    ///     }
    ///     pageInfo {
    ///       hasNextPage
    ///       hasPreviousPage
    ///       startCursor
    ///       endCursor
    ///     }
    ///     totalCount
    ///   }
    /// }
    /// ```
    /// 
    /// LEARNING NOTE:
    /// The [UsePaging] attribute transforms the return type to:
    /// - Connection type with edges, nodes, and pageInfo
    /// - Supports 'first', 'after', 'last', 'before' arguments
    /// - This is the Relay-style cursor pagination
    /// </summary>
    [UsePaging(IncludeTotalCount = true)]
    public IQueryable<Book> GetPaginatedBooks([Service] BookRepository repository)
        => repository.GetAllBooks().AsQueryable();
}
