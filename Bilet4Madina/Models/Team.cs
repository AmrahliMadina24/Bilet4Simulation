using Bilet4Madina.Models.Common;

namespace Bilet4Madina.Models
{
    public class Team : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public ICollection<Employee> Employees { get; set; } = [];

    }
}
