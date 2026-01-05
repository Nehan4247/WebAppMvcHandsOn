using DAL.Interfaces;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    public class OneToOneRepo : IOneToOne
    {
        public readonly AppDatabase _rep;

        public OneToOneRepo(AppDatabase obj) 
        {
            _rep= obj;
        }

        public async Task<IEnumerable<Users>> GetUserDetails()
        {
            return await _rep.users.Include("UserProfile").ToListAsync();
        }

        public async Task<IEnumerable<UserProfile>> GetUserProfileDetails()
        {
            return await _rep.userProfiles.Include("Users").ToListAsync();
        }
        public async Task<IEnumerable<BankAccount>> GetBankAccounts()
        {
            return await _rep.bankAccounts.Include("KYCDetails").ToListAsync();
        }
        public async Task<IEnumerable<KYCDetails>> GetKYCDetails()
        {
            return await _rep.kycdetails.Include("BankAccount").ToListAsync();
        }


    }
}
