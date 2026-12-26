using TweetBook.Constracts.Contrracts.v1.Requests.Queries;
using TweetBook.Domain;

namespace TweetBook.Services
{
    public interface IUriService
    {
        public Uri GetPostUri(string postId);
        public Uri GetAllPostsUri(PaginationQuery pagination = null);   // default value
    }
}
