using BugManagement.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BugManagement.Domain.Entities
{
   
 

    /// <summary>
    /// Core domain entity — only business data lives here, no EF/framework concerns.
    /// </summary>
    public class Bug
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;          // Short summary

        public string Description { get; set; } = string.Empty;    // Full details

        public string ReportedBy { get; set; } = string.Empty;     // Who raised it

        public string? AssignedTo { get; set; }                    // Who is fixing it (nullable)

        public BugStatus Status { get; set; } = BugStatus.Open;    // Default: Open

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}
