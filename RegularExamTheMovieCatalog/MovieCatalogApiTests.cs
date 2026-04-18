using NUnit.Framework;
using RegularExamTheMovieCatalog.Models;
using RestSharp;
using RestSharp.Authenticators;
using System.Net;
using System.Text.Json;


namespace RegularExamTheMovieCatalog
{
    [TestFixture]
    public class Tests
    {
        private RestClient client;

        private const string BaseUrl = "http://144.91.123.158:5000/api";
        private const string StaticToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJKd3RTZXJ2aWNlQWNjZXNzVG9rZW4iLCJqdGkiOiIxYzg0MzRjNi02MzY3LTRlMDQtYWRmOC05ZmI2NGNlYzk3OGMiLCJpYXQiOiIwNC8xOC8yMDI2IDA2OjIwOjMwIiwiVXNlcklkIjoiNjRlYzg2NzAtNTQ0ZC00OTQxLTYxYTUtMDhkZTc2OTcxYWI5IiwiRW1haWwiOiJrb21hbjQ3N0BnbWFpbC5jb20iLCJVc2VyTmFtZSI6ImtvbWFuNCIsImV4cCI6MTc3NjUxNDgzMCwiaXNzIjoiTW92aWVDYXRhbG9nX0FwcF9Tb2Z0VW5pIiwiYXVkIjoiTW92aWVDYXRhbG9nX1dlYkFQSV9Tb2Z0VW5pIn0.8uFkNCZJsbHdopX6sILD2WuA-3ERhshbyeQkOfnAlc8";
        private const string LoginEmail = "koman477@gmail.com";
        private const string LoginPassword = "koliokos";

        private string jwtToken;
        private static string createdMovieId;

        [OneTimeSetUp]
        public void Setup()
        {
            jwtToken = !string.IsNullOrWhiteSpace(StaticToken)
                ? StaticToken
                : GetJwtToken(LoginEmail, LoginPassword);

            var options = new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(jwtToken)
            };

            client = new RestClient(options);
        }

        private string GetJwtToken(string email, string password)
        {
            var tempClient = new RestClient(BaseUrl);
            var request = new RestRequest("/api/User/Authentication", Method.Post);
            request.AddJsonBody(new { email, password });

            var response = tempClient.Execute(request);

            if (response.StatusCode != HttpStatusCode.OK)
            {
                throw new Exception($"Failed to authenticate. Status code: {response.StatusCode}");
            }

            var content = JsonSerializer.Deserialize<JsonElement>(response.Content);
            var token = content.GetProperty("accessToken").GetString();

            if (string.IsNullOrWhiteSpace(token))
            {
                throw new Exception("Token not found in response.");
            }

            return token;
        }
        [Test, Order(1)]
        public void Test_CreateMovie_WithRequiredFields()
        {
            var request = new RestRequest("/Movie/Create", Method.Post);

            request.AddJsonBody(new
            {
                title = "Test Movie " + DateTime.Now.Ticks,
                description = "Test Description"
            });

            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null.And.Not.Empty);

            var responseDto = JsonSerializer.Deserialize<ApiResponseDto>(response.Content!);

            Assert.That(responseDto, Is.Not.Null);
            Assert.That(responseDto!.Movie, Is.Not.Null);
            Assert.That(responseDto.Movie.Id, Is.Not.Null.And.Not.Empty);
            Assert.That(responseDto.Msg, Is.EqualTo("Movie created successfully!"));

            createdMovieId = responseDto.Movie.Id;
        }

        [Test, Order(2)]
        public void Test_EditMovie_WithCreatedMovieId()
        {
            var request = new RestRequest("/Movie/Edit", Method.Put);

            request.AddQueryParameter("movieId", createdMovieId);

            request.AddJsonBody(new
            {
                title = "Edited Movie " + DateTime.Now.Ticks,
                description = "Edited Description"
            });

            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null.And.Not.Empty);

            var responseDto = JsonSerializer.Deserialize<ApiResponseDto>(response.Content!);

            Assert.That(responseDto, Is.Not.Null);
            Assert.That(responseDto!.Msg, Is.EqualTo("Movie edited successfully!"));
        }

        [Test, Order(3)]
        public void Test_GetAllMovies()
        {
            var request = new RestRequest("/Catalog/All", Method.Get);

            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null.And.Not.Empty);

            var movies = JsonSerializer.Deserialize<List<MovieDto>>(response.Content!);

            Assert.That(movies, Is.Not.Null);
            Assert.That(movies!.Count, Is.GreaterThan(0));
        }

        [Test, Order(4)]
        public void Test_DeleteMovie_WithCreatedMovieId()
        {
            var request = new RestRequest("/Movie/Delete", Method.Delete);

            request.AddQueryParameter("movieId", createdMovieId);

            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null.And.Not.Empty);

            var responseDto = JsonSerializer.Deserialize<ApiResponseDto>(response.Content!);

            Assert.That(responseDto, Is.Not.Null);
            Assert.That(responseDto!.Msg, Is.EqualTo("Movie deleted successfully!"));
        }

        [Test, Order(5)]
        public void Test_CreateMovie_WithoutRequiredFields_ShouldReturnBadRequest()
        {
            var request = new RestRequest("/Movie/Create", Method.Post);

            request.AddJsonBody(new
            {
                title = "",
                description = ""
            });

            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test, Order(6)]
        public void Test_EditNonExistingMovie_ShouldReturnBadRequest()
        {
            var request = new RestRequest("/Movie/Edit", Method.Put);

            request.AddQueryParameter("movieId", "123456");

            request.AddJsonBody(new
            {
                title = "Edited",
                description = "Edited"
            });

            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Content, Is.Not.Null.And.Not.Empty);

            var responseDto = JsonSerializer.Deserialize<ApiResponseDto>(response.Content!);

            Assert.That(responseDto, Is.Not.Null);
            Assert.That(responseDto!.Msg,
                Is.EqualTo("Unable to edit the movie! Check the movieId parameter or user verification!"));
        }

        [Test, Order(7)]
        public void Test_DeleteNonExistingMovie_ShouldReturnBadRequest()
        {
            var request = new RestRequest("/Movie/Delete", Method.Delete);

            request.AddQueryParameter("movieId", "123456");

            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Content, Is.Not.Null.And.Not.Empty);

            var responseDto = JsonSerializer.Deserialize<ApiResponseDto>(response.Content!);

            Assert.That(responseDto, Is.Not.Null);
            Assert.That(responseDto!.Msg,
                Is.EqualTo("Unable to delete the movie! Check the movieId parameter or user verification!"));
        }


        [OneTimeTearDown]
        public void TearDown()
        {
            client?.Dispose();
        }
    }
}