using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ConsoleApp1.Models
{
    [Table("Organizers")]
    public class Organizer
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        [Column("organizer_name")]
        public string Name { get; set; }

        [MaxLength(100)]
        public string CompanyName { get; set; }

        [Required]
        public bool IsVerfied { get; set; }
        public OrganizerProfile Profile { get; set; }
        public ICollection<Event> Events { get; set; }
    
    
    }

}
