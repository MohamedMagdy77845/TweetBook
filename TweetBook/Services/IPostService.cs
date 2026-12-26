using Microsoft.AspNetCore.Identity;
using TweetBook.Domain;

namespace TweetBook.Services
{
    public interface IPostService
    {
        Task<List<Post>> GetPostsAsync(GetAllPostsFilter filter = null, PaginationFilter paginationFilter = null);   // default value
        Task<Post> GetPostByIdAsync(Guid postId);
        Task<Post> GetPostByNameAsync(string postName);
        Task<bool> CreatePostAsync(Post post);
        Task<bool> UpdatePostAsync(Post postToUpdate);
        Task<bool> DeletePostAsync(Guid postId);
        Task<bool> UserOwnsPostAsync(Guid postId, string userId);

        Task<List<Post>> GetAllTagsAsync();
        Task<bool> DeleteTagAsync(string tagName);
    }
}
