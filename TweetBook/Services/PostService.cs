using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using TweetBook.Data;
using TweetBook.Domain;

namespace TweetBook.Services
{
    public class PostService : IPostService
    {
        private DataContext _Db;

        public PostService(DataContext Db)
        {
            _Db = Db;
        }

        public async Task<List<Post>> GetPostsAsync(GetAllPostsFilter filter = null, [FromQuery] PaginationFilter paginationFilter = null)
        {
            var queryable = _Db.Posts.AsNoTracking().AsQueryable();

            if (!string.IsNullOrEmpty(filter?.UserId))
            {
                queryable = queryable.Where(x => x.UserId == filter.UserId);
            }

            if (paginationFilter == null || paginationFilter.PageNumber < 1 || paginationFilter.PageSize < 1)
            {
                return await queryable.ToListAsync();
            }

            var skip = (paginationFilter.PageNumber - 1) * paginationFilter.PageSize;

            return await queryable
                .Skip(skip)
                .Take(paginationFilter.PageSize)
                .ToListAsync();
        }

        public async Task<Post> GetPostByIdAsync(Guid postId)
        {
            return await _Db.Posts.SingleOrDefaultAsync(x => x.Id == postId) ;
             
        }

        public async Task<Post> GetPostByNameAsync(string postName)
        {
            return await _Db.Posts.SingleOrDefaultAsync(x => x.Name == postName);

        }

        public async Task<bool> CreatePostAsync(Post post)
        {

            await _Db.Posts.AddAsync(post);

            var Created = _Db.SaveChanges();

            return Created > 0;

        }


        public async Task<bool> UpdatePostAsync(Post postToUpdate)
        {
            _Db.Posts.Update(postToUpdate);

            var Updated = await _Db.SaveChangesAsync();

            return Updated > 0;

        }

        public async Task<bool> DeletePostAsync(Guid postId)
        {
            var post = await GetPostByIdAsync(postId);

            if (post == null)
                return false;

            _Db.Posts.Remove(post);

            var Deleted = await _Db.SaveChangesAsync();

            return Deleted > 0;

        }

        public async Task<bool> UserOwnsPostAsync(Guid postId, string userId)
        {
            var post =  await _Db.Posts.AsNoTracking().SingleOrDefaultAsync(x => x.Id == postId);

            if(post == null) { return false; }

            if(post.UserId != userId) { return false; }
            
            return true;
        }

        public async Task<List<Post>> GetAllTagsAsync()
        {
            return await _Db.Posts.ToListAsync();
        }

        public async Task<bool> DeleteTagAsync(string tagName)
        {
            var tag = await GetPostByNameAsync(tagName);

            if (tag == null)
                return false;

            _Db.Posts.Remove(tag);

            var Deleted = await _Db.SaveChangesAsync();

            return Deleted > 0;
        }
    }
}
