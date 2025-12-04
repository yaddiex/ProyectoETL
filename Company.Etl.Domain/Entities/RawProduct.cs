using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.Etl.Domain.Entities
{
    public class RawProduct
    {
        // Campos del CSV/API/BD
        public string ProductId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string PriceString { get; set; } = string.Empty; // Podría venir como string
        public string StockQuantity { get; set; } = string.Empty;
        public string SourceSystem { get; set; } = string.Empty;
    }

    // Para la capa de Dominio, podríamos definir una interfaz de validación
    public interface IValidatable
    {
        bool IsValid { get; }
        List<string> ValidationErrors { get; }
    }
}
