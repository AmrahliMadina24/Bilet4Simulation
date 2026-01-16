namespace Bilet4Madina.ViewModels.EmployeeViewModels
{
    public class EmployeeCreateVM
    {
        public string FullName { get; set; } = string.Empty;
        public int TeamId { get; set; }
        public IFormFile Image { get; set; } = null!;

    }
}
