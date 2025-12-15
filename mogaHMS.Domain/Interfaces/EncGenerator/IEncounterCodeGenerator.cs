using mogaHMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Interfaces.EncGenerator
{
    public interface IEncounterCodeGenerator
    {
        Task<string> GenerateAsync(EncounterType type, CancellationToken cancellationToken = default);
    }
}
