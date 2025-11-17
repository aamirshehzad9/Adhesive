using System.Net.Http.Json;
using Adhesive.Client.Models;

namespace Adhesive.Client.Services;

public class ApiService
{
    private readonly HttpClient _httpClient;

    public ApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<Customer>> GetCustomersAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/customers");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return System.Text.Json.JsonSerializer.Deserialize<List<Customer>>(json) ?? new();
            }
            return new();
        }
        catch
        {
            return new();
        }
    }

    public async Task<List<Account>> GetAccountsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/accounts/company/1");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return System.Text.Json.JsonSerializer.Deserialize<List<Account>>(json) ?? new();
            }
            return new();
        }
        catch
        {
            return new();
        }
    }

    public async Task<CreateJournalResponse> PostJournalAsync(CreateJournalRequest request)
    {
        try
        {
            var json = System.Text.Json.JsonSerializer.Serialize(request);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("/api/journals", content);

            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                return System.Text.Json.JsonSerializer.Deserialize<CreateJournalResponse>(responseJson)
                    ?? new CreateJournalResponse { Success = true };
            }
            return new CreateJournalResponse { Success = false, Message = response.StatusCode.ToString() };
        }
        catch (Exception ex)
        {
            return new CreateJournalResponse { Success = false, Message = ex.Message };
        }
    }
}

public class CreateJournalResponse
{
    public bool Success { get; set; }
    public int JournalId { get; set; }
    public string? Message { get; set; }
}
