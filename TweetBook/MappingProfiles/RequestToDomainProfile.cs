using AutoMapper;
using TweetBook.Constracts.Contrracts.v1.Requests.Queries;
using TweetBook.Domain;

namespace TweetBook.MappingProfiles
{
    public class RequestToDomainProfile: Profile
    {
        public RequestToDomainProfile()
        {
            CreateMap<PaginationQuery, PaginationFilter>();
            CreateMap<GetAllPostsQuery, GetAllPostsFilter>();
        }
    }
}
