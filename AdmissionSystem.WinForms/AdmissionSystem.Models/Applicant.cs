using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdmissionSystem.WinForms.Models
{
    public class Applicant
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string FullName { get; set; } = "";
        public string PassportData { get; set; } = "";
        public string Snils { get; set; } = "";
        public string Phone { get; set; } = "";
        public string ParentFullName { get; set; } = "";
        public string PreviousEducationPlace { get; set; } = "";
    }
}