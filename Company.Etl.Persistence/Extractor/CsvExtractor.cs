using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Serilog;
using Company.Etl.Domain.Contracts;
using Company.Etl.Domain.Entities;
using CsvHelper;
using CsvHelper.Configuration;


namespace Company.Etl.Persistence.Extractor
{
    // Configuración del mapeo del CSV (para que CsvHelper sepa cómo leer las columnas)
    public sealed class RawProductCsvMap : ClassMap<RawProduct>
    {
        public RawProductCsvMap()
        {
            // Mapeo de columnas a propiedades. Los nombres a la derecha son los del archivo CSV.
            Map(m => m.ProductId).Name("SKU_Id");
            Map(m => m.Name).Name("ProductName");
            Map(m => m.PriceString).Name("RetailPrice");
            Map(m => m.StockQuantity).Name("UnitsInStock");
            // 'SourceSystem' será seteado por el extractor, no viene del CSV
            Map(m => m.SourceSystem).Ignore();
        }
    }

    public class CsvExtractor : IExtractor
    {
        private readonly ILogger _logger;
        private readonly string _csvPath;
        private readonly string _separator;
        private readonly Encoding _encoding;

        public CsvExtractor(ILogger logger)
        {
            _logger = logger.ForContext<CsvExtractor>();
            // Hardcodeado para el ejemplo. En una aplicación real, se obtendría de la configuración.
            _csvPath = "products.csv";
            _separator = ",";
            _encoding = Encoding.UTF8;
        }

        public async Task<IEnumerable<RawProduct>> ExtractAsync(Guid batchId, string sourceName)
        {
            if (!File.Exists(_csvPath))
            {
                _logger.Error("Archivo CSV no encontrado en la ruta: {Path}", _csvPath);
                return Enumerable.Empty<RawProduct>();
            }

            _logger.Information("Extrayendo datos de CSV: {Path}", _csvPath);

            var records = new List<RawProduct>();
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                Delimiter = _separator,
                Encoding = _encoding,
                HasHeaderRecord = true, // Asumimos encabezados
                MissingFieldFound = null // Ignorar campos faltantes
            };

            try
            {
                using var reader = new StreamReader(_csvPath, _encoding);
                using var csv = new CsvReader(reader, config);

                // Registra el mapa de clases
                csv.Context.RegisterClassMap<RawProductCsvMap>();

                // Leer todos los registros
                records = csv.GetRecords<RawProduct>()
                    .ToList();

                // Aplicar campos de auditoría de origen a los RawProducts
                records.ForEach(r => r.SourceSystem = sourceName);

                _logger.Information("Extracción CSV exitosa. Registros leídos: {Count}.", records.Count);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error durante la lectura del archivo CSV: {Path}", _csvPath);
            }

            return records;
        }
    }
}
