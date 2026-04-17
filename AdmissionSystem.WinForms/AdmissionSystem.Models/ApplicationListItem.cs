using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdmissionSystem.WinForms.Models
{
    public class ApplicationListItem
    {
        public long Id { get; set; }
        public string ApplicationNumber { get; set; } = "";
        public string EducationLevelName { get; set; } = "";
        public string Status { get; set; } = "";
        public string CommentText { get; set; } = "";
        public DateTime SubmittedAt { get; set; }
    }
}
