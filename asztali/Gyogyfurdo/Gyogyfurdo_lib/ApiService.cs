using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Gyogyfurdo_lib
{
    public class ApiService
    {
        private readonly HttpClient _http;
        private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };
        public ApiService(string baseUrl = "http://localhost:5156") =>
            _http = new HttpClient { BaseAddress = new Uri(baseUrl+ "/api/") };
        public async Task<List<DataItem>> GetAllAsync()
        {
            var res = await _http.GetAsync("furdo");
            return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<List<DataItem>>(JsonOpts) ?? [] : [];
        }
        public async Task<DataItem?> GetByIdAsync(int id)
        {
            var res = await _http.GetAsync($"furdo/{id}");
            return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<DataItem>(JsonOpts) : null;
        }
        public async Task<DataItem?> CreateAsync(DataItemInput input)
        {
            var res = await _http.PostAsJsonAsync("furdo", input);
            return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<DataItem>(JsonOpts) : null;
        }
    }
}
