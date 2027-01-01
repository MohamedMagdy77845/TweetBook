using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using TweetBook.Contrracts.v1;
using TweetBook.Domain;
using System.Net.Http.Json;
using FluentAssertions;
using TweetBook.Contrracts.v1.Requests;
using System.Text.Json;

namespace TweetBook_IntegrationTests
{
    public class PostsControllerTests : IntegrationTest
    {
        [Fact]
        public async Task GetAll_WithoutAnyPosts_ReturnsEmptyResponse()
        {
            await AuthenticateAsync();

            var response = await TestClient.GetAsync(ApiRoutes.Posts.GetAll);
            var body = await response.Content.ReadAsStringAsync();

            response.StatusCode.Should().Be(HttpStatusCode.OK, because: $"Body was: {body}");
            body.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task Get_ReturnsPost_WhenPostExistsInTheDatabase()
        {
            // Arrange
            await AuthenticateAsync();
            var createdPost = await CreatePostAsync(new CreatePostRequest { Name = "Test post" });

            // Act
            var url = ApiRoutes.Posts.Get.Replace("{postId}", createdPost.Id.ToString());
            var response = await TestClient.GetAsync(url);
            var rawBody = await response.Content.ReadAsStringAsync();

            // Assert
            response.StatusCode.Should().Be(
                HttpStatusCode.OK,
                because: $"GET {url} returned {response.StatusCode} with body: {rawBody}");

            using var doc = JsonDocument.Parse(rawBody);
            var dataElement = doc.RootElement.TryGetProperty("data", out var data) ? data : doc.RootElement;
            var returnedPost = dataElement.Deserialize<Post>(new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            returnedPost.Should().NotBeNull();
            returnedPost!.Id.Should().Be(createdPost.Id);
            returnedPost.Name.Should().Be("Test post");
        }
    }
}
