using HealthLine.DTOs.StaffDTOs;

namespace HealthLine.DTOs.DepartmentDTOs
{
    public class DepartmentDetailsDTO
    {
        public required DepartmentDTO Department { get; init; }
        public required IReadOnlyList<StaffDTO> Staff { get; init; }
    }
}
