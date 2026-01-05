using DAL.Interfaces;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    public class EmpRepo : IEmpRepo
    {
        public readonly AppDatabase _db;
        public EmpRepo(AppDatabase db)
        {
            _db = db;
        }


        public async Task AddEmp(Employee obj)
        {
            await _db.employees.AddAsync(obj);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<Employee>> GetEmployeeList()
        {
            return await _db.employees.ToListAsync();
        }

        public async Task<Employee> GetEmployeeById(int id) 
        {
            return await _db.employees.FindAsync(id);
        }

        public async Task DeleteEmployee(int id)
        {
            var res = await _db.employees.FindAsync(id);
            if (res != null)
            {

                _db.employees.Remove(res);
                await _db.SaveChangesAsync();
            }
        }

        public async Task UpdateEmployee(Employee obj)
        {
            _db.employees.Update(obj);
            await _db.SaveChangesAsync();
        }

        
    }
}
