using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Company.Etl.Domain.Contracts;

namespace Company.Etl.Domain.Entities
{
    public class DomainProduct
    {
    // Campos limpios y validados
    public Guid Id { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Stock { get; set; }
        public bool IsActive { get; set; }
        // Campos de Auditoría
        public string SourceSystem { get; set; } = string.Empty;
        public DateTime EtlTimestamp { get; set; }
        public Guid EtlBatchId { get; set; }
    }

    public interface IAuditable
    {
        string SourceSystem { get; set; }
        DateTime EtlTimestamp { get; set; }
        Guid EtlBatchId { get; set; }
    }
}
