namespace SportClubProject.Application.DTOs.BranchDto
{
    public class BranchResponseDto
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;


    }
}
