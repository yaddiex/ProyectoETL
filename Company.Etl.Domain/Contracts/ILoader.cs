using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Company.Etl.Domain.Entities;

namespace Company.Etl.Domain.Contracts
{
    public interface ILoader<T>
    {
        // Carga los datos transformados y auditados
        Task<int> LoadAsync(IEnumerable<T> data);
    }
}
