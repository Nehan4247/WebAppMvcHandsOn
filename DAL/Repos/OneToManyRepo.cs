using DAL.Interfaces;
using DAL.Models;
using DAL.Models.DAL.Models;
using DAL.Models.DAL.Models.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    public class OneToManyRepo : IOneToMany
    {
        public readonly AppDatabase _rep;
        public OneToManyRepo(AppDatabase obj)
        {
            _rep = obj;
        }
        public async Task<IEnumerable<Country>> GetCountries()
        {
            return await _rep.Countries.Include("States").ToListAsync();
        }
        public async Task<IEnumerable<State>> GetStates()
        {
            return await _rep.states.Include("Country").ToListAsync();
        }
    }
}
