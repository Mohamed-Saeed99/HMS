namespace mogaHMS.Services.Validators

{
    public static class AdmissionStatusValidator
    {
        private static readonly Dictionary<AdmissionStatus, AdmissionStatus[]> AllowedTransitions =
            new()
            {
            {
                AdmissionStatus.Admitted,
                new[]
                {
                    AdmissionStatus.UnderTreatment,
                    AdmissionStatus.InSurgery,
                    AdmissionStatus.InICU,
                    AdmissionStatus.Transferred,
                    AdmissionStatus.Discharged,
                    AdmissionStatus.LAMA
                }
            },

            {
                AdmissionStatus.UnderTreatment,
                new[]
                {
                    AdmissionStatus.InSurgery,
                    AdmissionStatus.InICU,
                    AdmissionStatus.Transferred,
                    AdmissionStatus.Discharged,
                    AdmissionStatus.LAMA
                }
            },

            {
                AdmissionStatus.InSurgery,
                new[]
                {
                    AdmissionStatus.UnderTreatment,
                    AdmissionStatus.InICU
                }
            },

            {
                AdmissionStatus.InICU,
                new[]
                {
                    AdmissionStatus.UnderTreatment,
                    AdmissionStatus.Deceased
                }
            },

            {
                AdmissionStatus.Transferred,
                new[]
                {
                    AdmissionStatus.UnderTreatment,
                    AdmissionStatus.InICU
                }
            },

            {
                AdmissionStatus.Discharged,
                Array.Empty<AdmissionStatus>()
            },

            {
                AdmissionStatus.LAMA,
                Array.Empty<AdmissionStatus>()
            },

            {
                AdmissionStatus.Deceased,
                Array.Empty<AdmissionStatus>()
            }
            };

        public static bool CanTransition(
            AdmissionStatus current,
            AdmissionStatus next)
        {
            return AllowedTransitions.TryGetValue(current, out var allowed)
                   && allowed.Contains(next);
        }
    }
}
