using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Company.Etl.Domain.Contracts;
using Company.Etl.Domain.Entities;
using Serilog;

namespace Company.Etl.Application.Services
{
    public interface IEtlOrchestrator
    {
        Task ExecuteEtlFlowAsync();
    }

    // Clase que orquesta el flujo ETL, aplicando el OCP (Open/Closed Principle)
    // ya que podemos añadir nuevos extractores sin modificar esta clase si están registrados.
    public class EtlOrchestrator : IEtlOrchestrator
    {
        private readonly IExtractor _csvExtractor;
        private readonly IExtractor _dbExtractor;
        private readonly IExtractor _apiExtractor;
        private readonly ITransformer<RawProduct, DomainProduct> _productTransformer;
        private readonly ILoader<DomainProduct> _dwLoader;
        private readonly ILogger _logger;

        public EtlOrchestrator(
            IExtractor csvExtractor,
            IExtractor dbExtractor,
            IExtractor apiExtractor,
            ITransformer<RawProduct, DomainProduct> productTransformer,
            ILoader<DomainProduct> dwLoader,
            ILogger logger)
        {
            _csvExtractor = csvExtractor;
            _dbExtractor = dbExtractor;
            _apiExtractor = apiExtractor;
            _productTransformer = productTransformer;
            _dwLoader = dwLoader;
            _logger = logger.ForContext<EtlOrchestrator>();
        }

        public async Task ExecuteEtlFlowAsync()
        {
            _logger.Information("--------------------------------------------------");
            _logger.Information("Inicio de Orquestación ETL - Nuevo Lote.");
            var batchId = Guid.NewGuid();
            var allProductsToLoad = new List<DomainProduct>();
            var totalRecordsExtracted = 0;
            var totalRecordsLoaded = 0;

            // 1. Extracción y Transformación de CSV
            await ProcessSource(_csvExtractor, "CSV_Source", batchId, allProductsToLoad);

            // 2. Extracción y Transformación de BD Relacional
            await ProcessSource(_dbExtractor, "RelationalDB_Source", batchId, allProductsToLoad);

            // 3. Extracción y Transformación de API (Stub)
            await ProcessSource(_apiExtractor, "ExternalAPI_Source", batchId, allProductsToLoad);

            // Actualizar totales después de todas las extracciones
            totalRecordsExtracted = allProductsToLoad.Count;

            // 4. Carga de Datos Consolidados (Load)
            if (allProductsToLoad.Any())
            {
                _logger.Information("Iniciando carga de {Count} productos consolidados al Data Warehouse...", allProductsToLoad.Count);

                // Aquí se maneja la Idempotencia y Bulk Insert dentro del Loader
                totalRecordsLoaded = await _dwLoader.LoadAsync(allProductsToLoad);

                _logger.Information("Carga finalizada. {Loaded} registros cargados/actualizados.", totalRecordsLoaded);
            }
            else
            {
                _logger.Warning("No se encontraron registros válidos para cargar en el Data Warehouse.");
            }

            _logger.Information("Lote {BatchId} completado. Extraídos: {Extracted}, Cargados: {Loaded}.",
                batchId, totalRecordsExtracted, totalRecordsLoaded);
            _logger.Information("--------------------------------------------------");
        }

        private async Task ProcessSource(IExtractor extractor, string sourceName, Guid batchId, List<DomainProduct> consolidatedList)
        {
            _logger.Information("--> Iniciando flujo para el origen {Source}.", sourceName);
            try
            {
                // E: Extract
                var rawData = await extractor.ExtractAsync(batchId, sourceName);
                if (!rawData.Any())
                {
                    _logger.Warning("El origen {Source} no devolvió datos para el lote {BatchId}.", sourceName, batchId);
                    return;
                }

                // T: Transform
                var (validData, invalidData) = _productTransformer.Transform(rawData, batchId, sourceName);

                // Consolidar datos válidos
                consolidatedList.AddRange(validData);

                _logger.Information("Flujo {Source} finalizado. Válidos: {Valid}, Inválidos: {Invalid}.",
                    sourceName, validData.Count, invalidData.Count);
            }
            catch (Exception ex)
            {
                // Logging de errores con reintentos/circuit breaker opcional (aquí solo logging)
                _logger.Error(ex, "Error crítico en el flujo ETL para el origen {Source}.", sourceName);
            }
        }
    }