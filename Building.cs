using System.ComponentModel.DataAnnotations;

namespace CampusRooms.Models
{
    public class Building
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = "";

        // One building can have many rooms
        public ICollection<Room> Rooms { get; set; }
            = new List<Room>();
    }
}