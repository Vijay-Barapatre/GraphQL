using GraphQL.Learning.Api.GraphQL.DataLoaders;
using GraphQL.Learning.Api.Models;

namespace GraphQL.Learning.Api.GraphQL.Types;

/// <summary>
/// GraphQL type configuration for Author.
/// 
/// LEARNING NOTE - Step 2: Object Types
/// =====================================
/// Type classes allow you to customize how your C# class
/// is represented in the GraphQL schema.
/// 
/// You can:
/// - Add descriptions for documentation
/// - Rename fields
/// - Add computed fields
/// - Configure resolvers for related data
/// - Ignore certain properties
/// 
/// This type uses DataLoader for efficient book loading!
/// </summary>
public class AuthorType : ObjectType<Author>
{
    protected override void Configure(IObjectTypeDescriptor<Author> descriptor)
    {
        // Add description to the type (shown in GraphQL docs)
        descriptor.Description("Represents an author who writes books.");

        // Configure the Id field
        descriptor
            .Field(a => a.Id)
            .Description("The unique identifier of the author.");

        // Configure the Name field
        descriptor
            .Field(a => a.Name)
            .Description("The full name of the author.");

        // Configure the Biography field
        descriptor
            .Field(a => a.Biography)
            .Description("A short biography of the author.");

        // Configure the BirthDate field
        descriptor
            .Field(a => a.BirthDate)
            .Description("The date the author was born.");

        // Configure the Books field to use DataLoader
        // This prevents N+1 queries!
        descriptor
            .Field(a => a.Books)
            .Description("The books written by this author.")
            .ResolveWith<AuthorResolvers>(r => r.GetBooks(default!, default!));
    }

    /// <summary>
    /// Resolver methods for Author type.
    /// Separated for cleaner organization.
    /// </summary>
    private class AuthorResolvers
    {
        /// <summary>
        /// Resolves books using DataLoader.
        /// 
        /// LEARNING NOTE:
        /// Instead of fetching books for each author individually,
        /// DataLoader batches all author IDs and loads books in one query.
        /// </summary>
        public async Task<IEnumerable<Book>> GetBooks(
            [Parent] Author author,
            BooksByAuthorDataLoader dataLoader)
        {
            return await dataLoader.LoadAsync(author.Id);
        }
    }
}
