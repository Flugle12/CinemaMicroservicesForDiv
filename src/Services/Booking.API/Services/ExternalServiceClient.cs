using System;


namespace Booking.API.Services;

public interface IExternalServiceClient
{
    Task<CustomerDto> GetCustomerAsync(int customerId);
    Task<SessionDto> GetSessionAsync(int sessionId);
    Task<bool> ValidateCustomerAsync(int customerId);
    Task<bool> ValidateSessionAsync(int sessionId);
}

public class ExternalServiceClient : IExternalServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ExternalServiceClient> _logger;
    private readonly IConfiguration _configuration;

    public ExternalServiceClient(HttpClient httpClient, ILogger<ExternalServiceClient> logger, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task<CustomerDto> GetCustomerAsync(int customerId)
    {
        try
        {
            _logger.LogInformation($"Fetching customer {customerId} from Customer Service");
            var response = await _httpClient.GetAsync($"http://localhost:5001/api/customers/{customerId}");
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning($"Customer {customerId} not found in Customer Service");
                return null;
            }

            var content = await response.Content.ReadAsStringAsync();
            return System.Text.Json.JsonSerializer.Deserialize<CustomerDto>(content, 
                new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error fetching customer: {ex.Message}");
            throw;
        }
    }

    public async Task<SessionDto> GetSessionAsync(int sessionId)
    {
        try
        {
            _logger.LogInformation($"Fetching session {sessionId} from Cinema Service");
            var response = await _httpClient.GetAsync($"http://localhost:5002/api/sessions/{sessionId}");
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning($"Session {sessionId} not found in Cinema Service");
                return null;
            }

            var content = await response.Content.ReadAsStringAsync();
            return System.Text.Json.JsonSerializer.Deserialize<SessionDto>(content,
                new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error fetching session: {ex.Message}");
            throw;
        }
    }

    public async Task<bool> ValidateCustomerAsync(int customerId)
    {
        try
        {
            var customer = await GetCustomerAsync(customerId);
            return customer != null;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> ValidateSessionAsync(int sessionId)
    {
        try
        {
            var session = await GetSessionAsync(sessionId);
            return session != null;
        }
        catch
        {
            return false;
        }
    }
}

public class CustomerDto
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string PromoCode { get; set; }
}

public class SessionDto
{
    public int Id { get; set; }
    public int HallId { get; set; }
    public string MovieTitle { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public decimal TicketPrice { get; set; }
    public int AvailableSeats { get; set; }
}
