using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TweetBook.Constracts.Contrracts.v1.Responses
{
    public class PaggedResponse<T>
    {
        public PaggedResponse() { }

        public PaggedResponse(IEnumerable<T> data)
        {
            Data = data;
        }

        public IEnumerable<T> Data { get; set; }

        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }

        public string NextPage { get; set; }
        public string PreviousPage { get; set; }
    }
}
