using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Borvidekek.Common;

/// <summary>A saját borvidék REST API hívásai (a JokeApiHandler mintájára).</summary>
public class BorvidekApiHandler
{
    readonly HttpClient _httpClient;
    static readonly JsonSerializerOptions _options = new(JsonSerializerDefaults.Web);

    public BorvidekApiHandler(string base_url)
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(base_url)
        };
        _httpClient.DefaultRequestHeaders.Accept.Clear();
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    /// <summary>GET /api/regions – null, ha az API nem érhető el.</summary>
    public async Task<List<Region>?> GetRegionsAsync(CancellationToken cancellationToken = default)
    {
        List<Region>? response = null;
        try
        {
            HttpResponseMessage responseMessage = await _httpClient.GetAsync("api/regions", cancellationToken);
            if (responseMessage.IsSuccessStatusCode)
            {
                string str = await responseMessage.Content.ReadAsStringAsync(cancellationToken);
                response = JsonSerializer.Deserialize<List<Region>>(str, _options);
            }
        }
        catch { }

        return response;
    }

    /// <summary>GET /api/regions/{id} – null, ha nincs ilyen ID vagy hiba történt.</summary>
    public async Task<Region?> GetRegionAsync(int id, CancellationToken cancellationToken = default)
    {
        Region? response = null;
        try
        {
            HttpResponseMessage responseMessage = await _httpClient.GetAsync($"api/regions/{id}", cancellationToken);
            if (responseMessage.IsSuccessStatusCode)
            {
                string str = await responseMessage.Content.ReadAsStringAsync(cancellationToken);
                response = JsonSerializer.Deserialize<Region>(str, _options);
            }
        }
        catch { }

        return response;
    }

    /// <summary>POST /api/regions – a státuszkódot adja vissza (201 siker, 409 ID már létezik), null, ha az API nem érhető el.</summary>
    public async Task<HttpStatusCode?> PostRegionAsync(Region region, CancellationToken cancellationToken = default)
    {
        try
        {
            HttpResponseMessage responseMessage = await _httpClient.PostAsJsonAsync("api/regions", region, _options, cancellationToken);
            return responseMessage.StatusCode;
        }
        catch
        {
            return null;
        }
    }
}
