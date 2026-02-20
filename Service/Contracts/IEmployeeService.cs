using Entities.Models;
using Shared.DataTransferObjects;
using Shared.RequestFeatures;
using System.Dynamic;

namespace Service.Contracts
{
    
        public interface IEmployeeService
        {
        // Get all employees of a company
            Task<(IEnumerable<ExpandoObject> employees, MetaData metaData)> GetEmployeesAsync(Guid companyId,EmployeeParameters employeeParameters, bool trackChanges);
        // Get single employee for a company
            Task<EmployeeDto> GetEmployeeAsync(Guid companyId, Guid id, bool trackChanges);
        // Create employee for a company
            Task<EmployeeDto> CreateEmployeeForCompanyAsync(Guid companyId, EmployeeForCreationDto employeeForCreation, bool trackChanges);
        // Delete employee for a company
            Task DeleteEmployeeForCompanyAsync(Guid companyId, Guid id, bool trackChanges);
        // Update employee for a company
            Task UpdateEmployeeForCompanyAsync(Guid companyId, Guid id, EmployeeForUpdateDto employeeForUpdate, bool compTrackChanges, bool empTrackChanges);
        // Patch Get employee for patching
        Task<(EmployeeForUpdateDto employeeToPatch, Employee employeeEntity)> GetEmployeeForPatchAsync(Guid companyId, Guid id, bool compTrackChanges, bool empTrackChanges);
        // Patch employee
            Task SaveChangesForPatchAsync(EmployeeForUpdateDto employeeToPatch, Employee employeeEntity);
            
        }



    
}
