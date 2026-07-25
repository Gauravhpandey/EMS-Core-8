using EMS.Application.Departments.DTOs;

namespace EMS.Application.Departments.Interfaces
{
    public interface IDepartmentReadRepository
    {
        Task<IEnumerable<DepartmentDto>> GetAllAsync();
    }
}