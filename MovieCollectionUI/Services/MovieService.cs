using System.Net.Http.Json;
using MovieCollectionUI.Models;

namespace MovieCollectionUI.Services
{
    public class MovieService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://localhost:5001/api/movies";

        public MovieService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Movie>> GetMoviesAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<BaseResponse<List<Movie>>>($"{BaseUrl}");
            return response?.Data ?? new List<Movie>();
        }

        public async Task<Movie?> GetMovieAsync(int id)
        {
            var response = await _httpClient.GetFromJsonAsync<BaseResponse<Movie>>($"{BaseUrl}/{id}");
            return response?.Data;
        }

        public async Task<bool> CreateMovieAsync(Movie movie)
        {
            var response = await _httpClient.PostAsJsonAsync($"{BaseUrl}", movie);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateMovieAsync(Movie movie)
        {
            var response = await _httpClient.PutAsJsonAsync($"{BaseUrl}/{movie.Id}", movie);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteMovieAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"{BaseUrl}/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
