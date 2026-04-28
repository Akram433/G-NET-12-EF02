using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace ConsoleApp1.Models
{
    [Table("OrganizerProfiles")]
    public class OrganizerProfile
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(1000)]
        public string BigGrapghy { get; set; }

        [MaxLength(500)]
        public string WebsiteUrl { get; set; }

        [MaxLength(500)]
        public string LogoUrl { get; set; }

        [Required]
        [ForeignKey("Organizer")]
        public int OrganizerId { get; set; }
        public Organizer Organizer { get; set; }

     
    }

}