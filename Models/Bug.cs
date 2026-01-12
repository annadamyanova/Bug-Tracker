using System;
using System.ComponentModel.DataAnnotations;

namespace BugTracker.Models
{
    public class Bug
    {
        public int Id { get; set; }

       
        [Required]
        public required string Description { get; set; } 

        public DateTime DateOfDiscovery { get; set; }

        [Required]
        public required string Status { get; set; } 

        [Required]
        public required string Programmer { get; set; } 
    }
}