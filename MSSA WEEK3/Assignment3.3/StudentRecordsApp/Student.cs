using System;
using System.Collections.Generic;
using System.Text;

namespace StudentRecordsApp
{
    public enum MonthOfAdmission
    {
        January,
        February,
        March,
        April,
        May,
        June,
        July,
        August,
        September,
        October,
        November,
        December
    }

    public class Student
    {
        public int StudId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public MonthOfAdmission AdmissionMonth { get; set; }
        public char Grade { get; set; }
    }
}
