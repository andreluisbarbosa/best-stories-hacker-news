using BestStoriesApi.Models;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace BestStoriesApi.Services;

public class HackerNewsService
{
    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;
    private const string BestStoriesUrl = "https://hacker-news.firebaseio.com/v0/beststories.json";
    private const string ItemUrl = "https://hacker-news.firebaseio.com/v0/item/{0}.json";


    public HackerNewsService(HttpClient httpClient, IMemoryCache cache)
    {
        _httpClient = httpClient;
        _cache = cache;
    }

    public async Task<IEnumerable<Story>> GetBestStoriesAsync(int n)
    {
        return await _cache.GetOrCreateAsync("best_stories", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5); // Cache de 5 min

            var response = await _httpClient.GetAsync(BestStoriesUrl);
            var storyIds = await JsonSerializer.DeserializeAsync<List<int>>(await response.Content.ReadAsStreamAsync());

            var semaphore = new SemaphoreSlim(40);
            
            var tasks = storyIds!.Take(200).Select(async id => 
            {
                await semaphore.WaitAsync();
                try 
                {
                    return await GetStoryDetailsAsync(id);
                }
                finally 
                {
                    semaphore.Release();
                }
            });

            var stories = await Task.WhenAll(tasks);

            return stories.OrderByDescending(s => s.Score).Take(n);
        }) ?? Enumerable.Empty<Story>();
    }

    private async Task<Story> GetStoryDetailsAsync(int id)
    {
        var response = await _httpClient.GetAsync(string.Format(ItemUrl, id));
        using var json = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        var root = json.RootElement;

        return new Story
        {
            Title = root.GetProperty("title").GetString() ?? "",
            Uri = root.TryGetProperty("url", out var url) ? url.GetString()! : "",
            PostedBy = root.GetProperty("by").GetString() ?? "",
            Time = DateTimeOffset.FromUnixTimeSeconds(root.GetProperty("time").GetInt64()).DateTime,
            Score = root.GetProperty("score").GetInt32(),
            CommentCount = root.TryGetProperty("descendants", out var d) ? d.GetInt32() : 0
        };
    }
}
