using MovieCatalogTests.DTOs;
using NUnit.Framework;
using RestSharp;
using System.Net;
using System.Text.Json;

namespace MovieCatalogTests.Tests
{
    public class MovieTests : BaseTest
    {
        private static string CreatedMovieId;
        private JsonSerializerOptions options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        [Test, Order(1)]
        public void CreateMovieTest()
        {
            var request = new RestRequest("/Movie/Create", Method.Post);

            request.AddJsonBody(new
            {
                title = "Test Movie",
                description = "Test Description"
            });

            var response = client.Execute(request);
            var result = JsonSerializer.Deserialize<ApiResponseDto>(response.Content, options);

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(result.Movie);
            Assert.IsFalse(string.IsNullOrEmpty(result.Movie.Id));
            Assert.AreEqual("Movie created successfully!", result.Msg);

            CreatedMovieId = result.Movie.Id;

            
        }

        [Test, Order(2)]
        public void EditMovieTest()
        {
            var request = new RestRequest($"/Movie/Edit?movieId={CreatedMovieId}", Method.Put);

            request.AddJsonBody(new
            {
                title = "Edited Movie",
                description = "Edited Description"
            });

            var response = client.Execute(request);
            var result = JsonSerializer.Deserialize<ApiResponseDto>(response.Content, options);

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("Movie edited successfully!", result.Msg);
        }

        [Test, Order(3)]
        public void GetAllMoviesTest()
        {
            var request = new RestRequest("/Catalog/All", Method.Get);

            var response = client.Execute(request);
            var movies = JsonSerializer.Deserialize<List<MovieDto>>(response.Content, options);

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.IsTrue(movies.Count > 0);
        }

        [Test, Order(4)]
        public void DeleteMovieTest()
        {
            var request = new RestRequest($"/Movie/Delete?movieId={CreatedMovieId}", Method.Delete);

            var response = client.Execute(request);
            var result = JsonSerializer.Deserialize<ApiResponseDto>(response.Content, options);

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.AreEqual("Movie deleted successfully!", result.Msg);
        }

        [Test, Order(5)]
        public void CreateWithoutRequiredFields()
        {
            var request = new RestRequest("/Movie/Create", Method.Post);
            request.AddJsonBody(new { });

            var response = client.Execute(request);

            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Test, Order(6)]
        public void EditNonExisting()
        {
            var request = new RestRequest("/Movie/Edit?movieId=invalid", Method.Put);

            request.AddJsonBody(new
            {
                title = "Test",
                description = "Test"
            });

            var response = client.Execute(request);
            var result = JsonSerializer.Deserialize<ApiResponseDto>(response.Content, options);

            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Test, Order(7)]
        public void DeleteNonExisting()
        {
            var request = new RestRequest("/Movie/Delete?movieId=invalid", Method.Delete);

            var response = client.Execute(request);
            var result = JsonSerializer.Deserialize<ApiResponseDto>(response.Content, options);

            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
