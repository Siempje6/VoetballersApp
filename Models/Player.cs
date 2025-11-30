using System.ComponentModel.DataAnnotations;


namespace VoetballersApp.Models
{
    public class Player
    {
        [Key]
        public int PlayerId { get; set; }


        [Required]
        public string FirstName { get; set; }


        [Required]
        public string LastName { get; set; }


        public int ShirtNumber { get; set; }


        // Foreign key
        public int TeamId { get; set; }


        // Navigation property
        public Team Team { get; set; }
    }
}