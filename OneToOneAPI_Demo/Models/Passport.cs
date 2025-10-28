using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OneToOneAPI_Demo.Models
{
    public class Passport
    {
        [Key, ForeignKey("Person")] // Same key used for 1-to-1
        public int PersonId { get; set; }

        [Required]
        public string PassportNumber { get; set; }

        public DateTime IssueDate { get; set; }
        public DateTime ExpiryDate { get; set; }

        // Navigation Property
        public Person Person { get; set; }
    }
}
