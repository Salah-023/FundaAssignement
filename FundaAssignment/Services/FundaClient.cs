using System.Text.Json;
using FundaAssignment.Models;

namespace FundaAssignment.Services;

/// <summary>
/// Handles HTTP requests to the Funda API with rate limiting and retry logic
/// </summary>
public class FundaClient
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly int _delayBetweenRequestsMs;
    private const int MaxRetries = 2;

    public FundaClient(string apiKey, int requestsPerMinute = 100)
    {
        _httpClient = new HttpClient();
        _apiKey = apiKey;
        
        // Calculate delay to stay under the rate limit (with a small buffer for safety)
        _delayBetweenRequestsMs = (int)Math.Ceiling(60000.0 / (requestsPerMinute * 0.9));
    }

    /// <summary>
    /// Fetches all objects for a given search query by paginating through all pages
    /// </summary>
    public async Task<List<Models.Object>> FetchAllObjectsAsync(string searchQuery)
    {
        var allObjects = new List<Models.Object>();
        int currentPage = 1;
        int totalPages = 1;

        Console.WriteLine($"Fetching data for: {searchQuery}");

        while (currentPage <= totalPages)
        {
            var url = BuildUrl(searchQuery, currentPage);
            var response = await FetchPageWithRetryAsync(url);

            if (response?.Objects != null)
            {
                allObjects.AddRange(response.Objects);
            }

            if (response?.Paging != null)
            {
                totalPages = response.Paging.AantalPaginas;
                Console.WriteLine($"  Page {currentPage}/{totalPages} - Found {response.Objects?.Count ?? 0} objects");
            }

            currentPage++;

            // Pause to respect rate limit (except after the last page)
            if (currentPage <= totalPages)
            {
                await Task.Delay(_delayBetweenRequestsMs);
            }
        }

        Console.WriteLine($"Total objects fetched: {allObjects.Count}\n");
        return allObjects;
    }

    /// <summary>
    /// Fetches a single page with retry logic in case of failures
    /// </summary>
    private async Task<FundaApiResponse?> FetchPageWithRetryAsync(string url)
    {
        for (int attempt = 0; attempt <= MaxRetries; attempt++)
        {
            try
            {
                var response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                
                // Debug: Show first 200 chars if it doesn't look like JSON
                if (!json.TrimStart().StartsWith("{"))
                {
                    Console.WriteLine($"  WARNING: Response doesn't look like JSON. First 200 chars:");
                    Console.WriteLine($"  {json.Substring(0, Math.Min(200, json.Length))}");
                    throw new Exception("API returned non-JSON response (likely HTML error page)");
                }

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                
                return JsonSerializer.Deserialize<FundaApiResponse>(json, options);
            }
            catch (Exception ex)
            {
                if (attempt == MaxRetries)
                {
                    Console.WriteLine($"  ERROR: Failed after {MaxRetries + 1} attempts: {ex.Message}");
                    Console.WriteLine($"  URL was: {url}");
                    throw;
                }

                Console.WriteLine($"  Retry {attempt + 1}/{MaxRetries} due to: {ex.Message}");
                await Task.Delay(1000 * (attempt + 1)); // Exponential backoff
            }
        }

        return null;
    }

    /// <summary>
    /// Builds the API URL with the search query and page number
    /// </summary>
    private string BuildUrl(string searchQuery, int page)
    {
        // Note: json format is specified in the path, not as a query parameter
        return $"http://partnerapi.funda.nl/feeds/Aanbod.svc/json/{_apiKey}/?type=koop&zo={searchQuery}&page={page}&pagesize=25";
    }
}
