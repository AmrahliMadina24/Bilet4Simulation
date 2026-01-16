using Bilet4Madina.Models.Common;

namespace Bilet4Madina.Models
{
    public class Employee : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public int TeamId { get; set; }
        public Team Team { get; set; } = null!;

    }
}
