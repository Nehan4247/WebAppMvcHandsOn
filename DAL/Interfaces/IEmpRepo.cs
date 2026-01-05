using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IEmpRepo
    {
        Task AddEmp(Employee emp);

        Task<IEnumerable<Employee>> GetEmployeeList();

        Task<Employee> GetEmployeeById(int id);

        Task DeleteEmployee(int id);

        Task UpdateEmployee(Employee obj);

    }
}
