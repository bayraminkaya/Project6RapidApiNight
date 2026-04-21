using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Project6RapidApiNight.Dtos;

namespace Project6RapidApiNight.Controllers
{
    public class MovieController : Controller
    {
        public async Task<IActionResult> MovieList()
        {
            
            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://imdb-top-100-movies.p.rapidapi.com/"),
                Headers =
    {
        { "x-rapidapi-key", "72871b03bbmsh863a7685c159b38p1fae28jsn72b39200cea6" },
        { "x-rapidapi-host", "imdb-top-100-movies.p.rapidapi.com" },
    },
            };
            using (var response = await client.SendAsync(request))
            {
                response.EnsureSuccessStatusCode();
                var body = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ImdbMovieDto>>(body);
                return View(values);
            }
            
        }
    }
}
