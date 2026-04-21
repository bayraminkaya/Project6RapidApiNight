using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Project6RapidApiNight.Dtos;

namespace Project6RapidApiNight.Controllers
{
    public class CurrencyController : Controller
    {
        public async Task<IActionResult> Index()
        {
            
            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://currency-conversion-and-exchange-rates.p.rapidapi.com/convert?from=USD&to=TRY&amount=1"),
                Headers =
    {
        { "x-rapidapi-key", "72871b03bbmsh863a7685c159b38p1fae28jsn72b39200cea6" },
        { "x-rapidapi-host", "currency-conversion-and-exchange-rates.p.rapidapi.com" },
    },
            };
            using (var response = await client.SendAsync(request))
            {
                response.EnsureSuccessStatusCode();
                var body = await response.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<CurrencyDto>(body);
                ViewBag.v = values.result;
            }
            return View();
        }
    }
}
