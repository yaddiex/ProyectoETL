using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Serilog;
using Company.Etl.Domain.Contracts;
using Company.Etl.Domain.Entities;
using System.Net.Http.Headers;


namespace Company.Etl.Persistence.Extractor
{

    // NOTA: Implementación Stub para cumplir el requisito. 
    // Aquí se integraría la lógica de HttpClient, reintentos (Polly) y deserialización.

    public class ApiExtractorStub : IExtractor
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger _logger;
        // Configuración de reintentos (Polly) sería inyectada aquí

        public ApiExtractorStub(HttpClient httpClient, ILogger logger)
        {
            _httpClient = httpClient;
            _logger = logger.ForContext<ApiExtractorStub>();

            // Configuración mínima del cliente HTTP
            _httpClient.BaseAddress = new Uri("http://external.api.com/");
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<IEnumerable<RawProduct>> ExtractAsync(Guid batchId, string sourceName)
        {
            _logger.Information("Extrayendo datos de API externa (STUB)...");

            // Simulación de la llamada a la API con reintentos/circuit breaker
            // var response = await _httpClient.GetAsync("api/products/batch?pageSize=500");
            // response.EnsureSuccessStatusCode();
            // var json = await response.Content.ReadAsStringAsync();
            // var rawData = JsonSerializer.Deserialize<List<RawProduct>>(json);

            // STUB: Devolver datos simulados
            var rawData = new List<RawProduct>
        {
            new() { ProductId = "API001", Name = "API Gadget X", PriceString = "99.99", StockQuantity = "150", SourceSystem = sourceName },
            new() { ProductId = "API002", Name = "API Widget Y", PriceString = "49.50", StockQuantity = "0", SourceSystem = sourceName },
            new() { ProductId = "API003", Name = "Invalid API Product", PriceString = "Free", StockQuantity = "10", SourceSystem = sourceName } // Inválido por precio
        };

            await Task.Delay(200); // Simular latencia de red

            _logger.Information("Extracción API STUB exitosa. Registros devueltos: {Count}.", rawData.Count);
            return rawData;
        }
    }
}
