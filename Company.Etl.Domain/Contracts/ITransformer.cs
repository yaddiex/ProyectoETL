using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Company.Etl.Domain.Entities;

namespace Company.Etl.Domain.Contracts
{
    public interface ITransformer<TIn, TOut>
    {
        // Transforma y retorna solo los elementos válidos, con sus errores
        (List<TOut> ValidData, List<TIn> InvalidData) Transform(IEnumerable<TIn> rawData, Guid batchId, string sourceName);
    }
}
