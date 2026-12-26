
using Microsoft.AspNetCore.WebUtilities;
using TweetBook.Constracts.Contrracts.v1.Requests.Queries;
using TweetBook.Contrracts.v1;
using TweetBook.Domain;
using static TweetBook.Contrracts.v1.ApiRoutes;

namespace TweetBook.Services
{
    public class UriService : IUriService
    {
        private readonly string _baseUri;

        public UriService(string baseUri)
        {
            _baseUri = baseUri;
        }


        public Uri GetPostUri(string postId)
        {
            return new Uri(_baseUri + ApiRoutes.Posts.Get.Replace(oldValue: "{postId}", newValue: postId));
        }

        public Uri GetAllPostsUri(PaginationQuery pagination = null)
        {

            var uri = new Uri(_baseUri);
             
                return uri;

            var modifieduri = QueryHelpers.AddQueryString(_baseUri, name: "pageNumber", value: pagination.PageNumber.ToString());
            modifieduri = QueryHelpers.AddQueryString(modifieduri, "pageSize", pagination.PageSize.ToString());

            return new Uri(modifieduri);
        }

    }
}
