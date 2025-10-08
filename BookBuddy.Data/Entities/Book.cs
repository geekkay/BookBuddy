using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookBuddy.Data.Entities
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Author { get; set; } = string.Empty;

        public string? Category { get; set; }
        public string? Summary { get; set; }

        [Required]
        public bool IsAvailable { get; set; } = true; // true = available, false = borrowed

        // Foreign Key
        [Required]
        public string OwnerId { get; set; } = string.Empty;

        [ForeignKey("OwnerId")]
        public BookBuddyUser? Owner { get; set; }
    }
}
