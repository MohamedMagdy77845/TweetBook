using Microsoft.AspNetCore.Authorization;

namespace TweetBook.Authorization
{
    public class WorkForCompanyRequirement : IAuthorizationRequirement
    { 
        public string DomainName { get; set; }

        public WorkForCompanyRequirement(string domainName)
        {
            DomainName = domainName;
            
        }

    }
}
