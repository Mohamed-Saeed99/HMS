using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Contracts.Reports
{
    public class TrialBalanceResponse
    {
        public int AccountId { get; set; }
        public string AccountNumber { get; set; }
        public string AccountName { get; set; }
        public decimal OpeningDebit { get; set; }    // رصيد أول المدة مدين
        public decimal OpeningCredit { get; set; }   // رصيد أول المدة دائن
        public decimal TotalDebit { get; set; }      // الحركة مدين
        public decimal TotalCredit { get; set; }     // الحركة دائن
        public decimal BalanceDebit { get; set; }    // الرصيد مدين
        public decimal BalanceCredit { get; set; }   // الرصيد دائن
        public List<TrialBalanceResponse> SubAccounts { get; set; }
    }

    public class TrialBalanceResponseV2
    {
        public int AccountId { get; set; }
        public string AccountNumber { get; set; }
        public string AccountName { get; set; }

        // ميزان المراجعة بالمجاميع 
        // دي بتجمع كل القيود المدينة والدائنة للحساب في الفترة
        public decimal TotalDebit { get; set; }      // مجموع مدين
        public decimal TotalCredit { get; set; }     // مجموع دائن

        // ميزان المراجعة بالأرصدة 
        // دي بتوضح الرصيد النهائي للحساب (مدين أو دائن)
        public decimal BalanceDebit { get; set; }    // رصيد مدين
        public decimal BalanceCredit { get; set; }   // رصيد دائن

        // الحسابات الفرعية (Sub Accounts)
        public List<TrialBalanceResponseV2> SubAccounts { get; set; } = new();
    }
}
