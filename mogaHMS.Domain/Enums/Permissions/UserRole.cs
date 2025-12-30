using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Enums.Permissions
{
    public enum UserRole
    {
        Manager = 1,
        Employee = 2
    }

    public enum AppPage
    {
        PatientList,
        Admissions,
        AppointmentList,
        Emergency,
        Laboratory,
        Radiology,

        Purchases,
        Stores,
        HRManagment,
        FinanceManagment,
        Reports,
        Settings,
        Permissions
    }
    public enum SystemDepartment
    {
        Reception = 1,
        Finance = 2,
        Stores = 3,
        HR = 4,
        Medical = 5,
        Admin = 6
    }
}
