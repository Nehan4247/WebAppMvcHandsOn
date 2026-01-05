using DAL.Models;
using DAL.Models.DAL.Models;
using DAL.Models.DAL.Models.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IOneToOne
    {
        Task<IEnumerable<Users>> GetUserDetails();
        Task<IEnumerable<UserProfile>> GetUserProfileDetails();
        Task<IEnumerable<BankAccount>> GetBankAccounts();
        Task<IEnumerable<KYCDetails>> GetKYCDetails();
    }
    public interface IOneToMany
    {
        Task<IEnumerable<Country>> GetCountries();
        Task<IEnumerable<State>> GetStates();

    }
}
