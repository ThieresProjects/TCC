using System.Text;
using System.Text.Json;
using PedidoService.Interfaces;
using Shared.DTOs;

namespace PedidoService.Services;

public class PagamentoServiceClient : IPagamentoServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<PagamentoServiceClient> _logger;

    public PagamentoServiceClient(HttpClient httpClient, ILogger<PagamentoServiceClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<ProcessarPagamentoResponse> ProcessarPagamentoAsync(ProcessarPagamentoRequest request)
    {
        try
        {
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync("/api/pagamentos/processar", content);
            
            var responseJson = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<ApiResponse<ProcessarPagamentoResponse>>(
                responseJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return apiResponse?.Data ?? throw new Exception("Resposta inválida do serviço de pagamento");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar pagamento");
            throw;
        }
    }
}
