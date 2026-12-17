using GymManagementSystem.DAL.Models;

namespace GymManagementSystem.Models
{
    public class Plan :BaseEntity 
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public int Duration { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        public ICollection<MemberShip>? MemberShips { get; set; } = new HashSet<MemberShip>();


    }
}
