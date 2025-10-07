using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace EFCoreMigrationOnMyDb
{
    public class ProjectManagementData
    {
        // Id به شکل پارامتری: خودت موقع درج مقدار میدی (ValueGeneratedNever)
        public Guid Id { get; set; }

        public string? ProjectName { get; set; }
        public string? TaskName { get; set; }
        public string? AssignedTo { get; set; }
        public DateTime StartDate { get; set; }
        public int DaysRequired { get; set; }
        public DateTime EndDate { get; set; }

        // مقدار این ستون توسط دیتابیس هنگام INSERT تعیین میشه (GETDATE())
        public DateTime CreatedAt { get; set; }
    }
}
