using NetCoreAI.Project3_RapidApi.ViewModels;
using Newtonsoft.Json;
using System.Net.Http.Headers;

// HttpClient nesnesini oluşturman lazım (Eğer yukarıda tanımlı değilse)
var client = new HttpClient();

var request = new HttpRequestMessage
{
    Method = HttpMethod.Get,
    RequestUri = new Uri("https://imdb-top-100-movies.p.rapidapi.com/series/"),
    Headers =
    {
        { "x-rapidapi-key", "REMOVED" },
        { "x-rapidapi-host", "imdb-top-100-movies.p.rapidapi.com" },
    },
};

using (var response = await client.SendAsync(request))
{
    response.EnsureSuccessStatusCode();
    var body = await response.Content.ReadAsStringAsync();

    // JSON verisini listeye çeviriyoruz
    var apiSeriesViewModels = JsonConvert.DeserializeObject<List<ApiSeriesViewModel>>(body);

    foreach (var series in apiSeriesViewModels)
    {
        Console.WriteLine(series.rank + "-" + series.title + "-Film Puanı: " + series.rating + "-Yapım Yılı: " + series.year);
    }
}

Console.ReadLine();