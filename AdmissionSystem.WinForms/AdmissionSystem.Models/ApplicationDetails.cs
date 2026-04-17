using System;
using System.Collections.Generic;

namespace AdmissionSystem.WinForms.Models
{
    public class ApplicationDetails
    {
        public long Id { get; set; }
        public string ApplicationNumber { get; set; } = "";
        public string EducationLevelName { get; set; } = "";
        public string Status { get; set; } = "";
        public string CommentText { get; set; } = "";
        public DateTime SubmittedAt { get; set; }
        public string DocumentFileName { get; set; } = "";
        public string DocumentFilePath { get; set; } = "";
        public List<string> Directions { get; set; } = new();
        public List<ApplicationResultItem> Results { get; set; } = new();
    }

    public class ApplicationResultItem
    {
        public string SubjectName { get; set; } = "";
        public decimal ScoreValue { get; set; }
    }
}