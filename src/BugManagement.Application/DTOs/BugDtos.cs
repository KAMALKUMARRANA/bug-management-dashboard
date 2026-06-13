using BugManagement.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BugManagement.Application.DTOs
{

    // Response DTO
    public class BugDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ReportedBy { get; set; } = string.Empty;
        public string? AssignedTo { get; set; }
        public string Status { get; set; } = string.Empty;   
        public int StatusId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    //  Create Request 
    public class CreateBugDto
    {
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string ReportedBy { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? AssignedTo { get; set; }

       
        public BugStatus Status { get; set; } = BugStatus.Open;
    }

    //  Update Request 
    public class UpdateBugDto
    {
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string ReportedBy { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? AssignedTo { get; set; }

        [Required]
        public BugStatus Status { get; set; }
    }

    //  Dashboard summary 
    public class BugSummaryDto
    {
        public int Total { get; set; }
        public int Open { get; set; }
        public int WorkInProgress { get; set; }
        public int Hold { get; set; }
        public int Closed { get; set; }
        public int Rejected { get; set; }
    }
}
