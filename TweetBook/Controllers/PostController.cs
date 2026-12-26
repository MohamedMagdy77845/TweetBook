using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Update.Internal;
using TweetBook.Contrracts.v1;
using TweetBook.Contrracts.v1.Requests;
using TweetBook.Domain;
using TweetBook.Helpers;
using TweetBook.Services;
using TweetBook.Extensions;
using TweetBook.Constracts.Contrracts.v1.Responses;
using TweetBook.Constracts.Contrracts.v1.Requests.Queries;
using AutoMapper;
using System.Drawing.Printing;
using TweetBook.Contrracts.v1.Responses;

namespace TweetBook.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class PostController : Controller
    {
        private IPostService _postService;
        private readonly IMapper _mapper;
        private IUriService _uriService;

        public PostController(IPostService postService, IMapper mapper, IUriService uriService)
        {
            _postService = postService;
            _mapper = mapper;
            _uriService = uriService;
        }


        [HttpGet(ApiRoutes.Posts.GetAll)]
        public async Task<IActionResult> GetAll([FromQuery] GetAllPostsQuery query, PaginationQuery paginationQuery)
        {
            var pagination = _mapper.Map<PaginationFilter>(paginationQuery);

            var userId = HttpContext.GetUserId();

            var filter = _mapper.Map<GetAllPostsFilter>(query);
            var postResponse = await _postService.GetPostsAsync(filter, pagination);

            if (pagination == null || pagination.PageNumber < 1 || pagination.PageSize < 1)
            {
                return Ok(new PaggedResponse<Post>(postResponse));
            }

            var paginationResponse = PaginationHelpers.CreatePaginatedResponse(_uriService, pagination, postResponse);
            
            return Ok(paginationResponse);
        }

        [HttpGet(ApiRoutes.Posts.Get)]
        public async Task<IActionResult> Get([FromRoute] Guid postId)
        {
            var userOwnsPost = await _postService.UserOwnsPostAsync(postId, HttpContext.GetUserId());

            if (!userOwnsPost)
            {
                return BadRequest(new { error = "You do not own this post!" });
            }

            var post = await _postService.GetPostByIdAsync(postId);

            if (post == null)
                return NotFound();

            return Ok(new Response<Post>(post));
        }       

        
        [HttpPut(ApiRoutes.Posts.Update)]
        public async Task<IActionResult> Update([FromRoute] Guid postId, [FromBody] UpdatePostRequest request)
        {
            var userOwnsPost = await _postService.UserOwnsPostAsync(postId, HttpContext.GetUserId());

            if (!userOwnsPost)
            {
                return BadRequest(new { error = "you Do Not have this post !" });
            }

            var post = await _postService.GetPostByIdAsync(postId);
            post.Name = request.Name;
            
            var updated = await _postService.UpdatePostAsync(post);

            if(updated)
                return Ok(new Response<Post>(post));

            return NotFound();

        }



        [HttpPost(ApiRoutes.Posts.Create)]
        public async Task<IActionResult> Create([FromBody] CreatePostRequest postRequest)
        {
            var post = new Post
            {
                Name = postRequest.Name,
                UserId = HttpContext.GetUserId() 
            }; 

            await _postService.CreatePostAsync(post);

            //var baseUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host.ToUriComponent()}";
            //var locationUri = baseUrl + "/" + ApiRoutes.Posts.Get.Replace("{postId}", post.Id.ToString());
  
            var locationUri = _uriService.GetPostUri(post.Id.ToString());

            return Created(locationUri, new Response<Post>(post));

        }

        [HttpDelete(ApiRoutes.Posts.Delete)]
        public async Task<IActionResult> Delete([FromRoute] Guid postId)
        {
            var userOwnsPost = await _postService.UserOwnsPostAsync(postId, HttpContext.GetUserId());

            if (!userOwnsPost)
            {
                return BadRequest(new { error = "You do not own this post!" });
            }

            var Deleted = await _postService.DeletePostAsync(postId);

            if(Deleted)
                return NoContent();

            return NotFound();


        }
    }
}
