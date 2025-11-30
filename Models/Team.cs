using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace VoetballersApp.Models
{
    public class Team
    {
        [Key]
        public int TeamId { get; set; }


        [Required]
        public string Name { get; set; }


        // Navigation property: 1 team heeft meerdere spelers
        public List<Player> Players { get; set; } = new List<Player>();
    }
}