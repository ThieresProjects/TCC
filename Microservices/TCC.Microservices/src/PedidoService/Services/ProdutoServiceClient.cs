using System.Text;
using System.Text.Json;
using PedidoService.Interfaces;
using Shared.DTOs;

namespace PedidoService.Services;

public class ProdutoServiceClient : IProdutoServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ProdutoServiceClient> _logger;

    public ProdutoServiceClient(HttpClient httpClient, ILogger<ProdutoServiceClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<ProdutoDisponibilidadeDto>> ValidarEstoqueAsync(ValidacaoEstoqueRequest request)
    {
        try
        {
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync("/api/produtos/validar-estoque", content);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<ApiResponse<List<ProdutoDisponibilidadeDto>>>(
                responseJson, 
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return apiResponse?.Data ?? new List<ProdutoDisponibilidadeDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao validar estoque");
            throw;
        }
    }

    public async Task<bool> ReservarEstoqueAsync(ValidacaoEstoqueRequest request)
    {
        try
        {
            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync("/api/produtos/reservar-estoque", content);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao reservar estoque");
            return false;
        }
    }
}
