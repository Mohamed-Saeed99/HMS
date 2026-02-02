using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Services.Validators
{
    public static class ValidatorHelper
    {
        public static bool BeAValidEnum<TEnum>(string value) where TEnum : struct
        {
            return Enum.TryParse<TEnum>(value, true, out _);
        }
    }
}
