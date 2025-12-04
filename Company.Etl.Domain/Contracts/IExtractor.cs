using Company.Etl.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Company.Etl.Domain.Entities;

namespace Company.Etl.Domain.Contracts
{
    public interface IExtractor
    {
        // El extractor trabaja con entidades 'Raw'
        Task<IEnumerable<RawProduct>> ExtractAsync(Guid batchId, string sourceName);
    }
}
