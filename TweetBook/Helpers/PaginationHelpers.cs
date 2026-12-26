using TweetBook.Constracts.Contrracts.v1.Requests.Queries;
using TweetBook.Constracts.Contrracts.v1.Responses;
using TweetBook.Contrracts.v1.Responses;
using TweetBook.Domain;
using TweetBook.Services;

namespace TweetBook.Helpers
{
    public class PaginationHelpers
    {
        public static object CreatePaginatedResponse<T>(IUriService _uriService, PaginationFilter pagination, List<T> response)
        {
            var nextPage = pagination.PageNumber > 1
            ? _uriService.GetAllPostsUri(new PaginationQuery(pagination.PageNumber + 1, pagination.PageSize)).ToString()
            : null;

            var previousPage = pagination.PageNumber - 1 >= 1
            ? _uriService.GetAllPostsUri(new PaginationQuery(pagination.PageNumber - 1, pagination.PageSize)).ToString()
            : null;

            var paginationResponse = new PaggedResponse<T>
            {
                Data = response,
                PageNumber = pagination.PageNumber >= 1 ? pagination.PageNumber : (int?)null,
                PageSize = pagination.PageSize >= 1 ? pagination.PageSize : (int?)null,
                NextPage = response.Any() ? nextPage : null,
                PreviousPage = previousPage
            };

            return paginationResponse;
        }

    }
}
