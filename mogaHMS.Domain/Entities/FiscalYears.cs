using mogaHMS.Domain.Constants;
using System.ComponentModel.DataAnnotations.Schema;

namespace mogaHMS.Domain.Entities;

[Table("FiscalYears", Schema = SchemaNames.Accounting)]
public class FiscalYear : BaseEntity
{
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public FiscalYearStatus Status { get; set; } = FiscalYearStatus.Open;
}
