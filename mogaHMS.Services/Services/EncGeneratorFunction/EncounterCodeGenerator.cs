using mogaHMS.Domain.Interfaces.EncGenerator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Services.EncGeneratorFunction
{
    public class EncounterCodeGenerator : IEncounterCodeGenerator
    {
        private readonly IUnitOfWork _unitOfWork;

        public EncounterCodeGenerator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<string> GenerateAsync(EncounterType type,CancellationToken cancellationToken = default)
        {
            var year = DateTime.UtcNow.Year;
            var prefix = type switch
            {
                EncounterType.Outpatient => "OP",
                EncounterType.Inpatient => "IP",
                EncounterType.Emergency => "ER",
                EncounterType.Diagnostic => "DX",
                _ => "EN"
            };

            var count = await _unitOfWork.Repository<Encounter>()
                .CountAsync(e =>
                    e.Type == type &&
                    e.CreatedOn.Year == year,
                    cancellationToken);

            var nextNumber = count + 1;

            return $"{prefix}-{year}-{nextNumber:D6}";
        }
    }

}
