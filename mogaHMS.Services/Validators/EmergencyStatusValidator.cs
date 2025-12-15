using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Validators
{
    public static class EmergencyStatusValidator
    {
        private static readonly Dictionary<EmergencyStatus, EmergencyStatus[]> Allowed =
            new()
            {
            { EmergencyStatus.Waiting, new[] { EmergencyStatus.UnderTriage } },

            { EmergencyStatus.UnderTriage, new[]
                {
                    EmergencyStatus.UnderAssessment,
                    EmergencyStatus.Waiting
                }
            },

            { EmergencyStatus.UnderAssessment, new[]
                {
                    EmergencyStatus.UnderTreatment
                }
            },

            { EmergencyStatus.UnderTreatment, new[]
                {
                    EmergencyStatus.ReadyForDischarge,
                    EmergencyStatus.Admitted,
                    EmergencyStatus.Transferred
                }
            },

            { EmergencyStatus.ReadyForDischarge, new[]
                {
                    EmergencyStatus.Discharged
                }
            }
            };

        public static bool CanTransition(EmergencyStatus from, EmergencyStatus to)
            => Allowed.TryGetValue(from, out var targets) && targets.Contains(to);
    }
}
