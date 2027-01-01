using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using TweetBook.Contrracts.v1.Requests;
using TweetBook.Contrracts.v1.Responses;
using TweetBook.Contrracts.v1;
using TweetBook.Data;
using TweetBook;
using TweetBook.Domain;
using System.Text.Json;

namespace TweetBook_IntegrationTests
{
    public class IntegrationTest : IDisposable
    {
        protected readonly HttpClient TestClient;
        private readonly IServiceProvider _serviceProvider;

        protected IntegrationTest()
        {
            var dbName = Guid.NewGuid().ToString();

            var appFactory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.ConfigureServices(services =>
                    {
                        services.RemoveAll(typeof(DbContextOptions<DataContext>));
                        services.RemoveAll(typeof(Microsoft.EntityFrameworkCore.Infrastructure.IDbContextOptionsConfiguration<DataContext>));

                        services.AddDbContext<DataContext>(options =>
                            options.UseInMemoryDatabase(dbName));
                    });
                });

            _serviceProvider = appFactory.Services;
            TestClient = appFactory.CreateClient();
        }

        protected async Task AuthenticateAsync()
        {
            TestClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("bearer", await GetJwtAsync());
        }

        protected async Task<Post> CreatePostAsync(CreatePostRequest request)
        {
            var response = await TestClient.PostAsJsonAsync(requestUri: ApiRoutes.Posts.Create, request);
            var raw = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"CreatePost failed ({response.StatusCode}): {raw}");

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var envelope = JsonSerializer.Deserialize<PostEnvelope>(raw, options);
            var created = envelope?.Data;

            if (created is null || created.Id == Guid.Empty)
                throw new Exception($"CreatePost returned empty/null Id. Raw body: {raw}");

            return created;
        }
        private async Task<string> GetJwtAsync()
        {
            var response = await TestClient.PostAsJsonAsync(ApiRoutes.identity.Register, new UserRegisterationRequest
            {
                Email = "test@integration.com",
                Password = "SomePass1234!"
            });

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                throw new Exception($"Register failed ({response.StatusCode}): {errorBody}");
            }

            var registrationResponse = await response.Content.ReadFromJsonAsync<AuthSuccessResponse>();
            return registrationResponse.Token;
        }

        private sealed class PostEnvelope
        {
            public Post? Data { get; set; }
        }

        public void Dispose()
        {
            using var serviceScope = _serviceProvider.CreateScope();
            var context = serviceScope.ServiceProvider.GetService<DataContext>();
            context.Database.EnsureDeleted();
        }
    }
}
