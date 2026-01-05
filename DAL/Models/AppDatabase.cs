using DAL.Models.DAL.Models;
using DAL.Models.DAL.Models.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public  class AppDatabase : DbContext
    {
        public AppDatabase(DbContextOptions<AppDatabase> options) : base(options) { }

        // options // ur Connection string  --> data source , initial catalog
        public DbSet<Employee> employees { get; set; } // table

        public DbSet<Movies> movies { get; set; }

        public DbSet<ValidateModel> validateModels { get; set; }

        public DbSet<Users> users { get; set; }

        public DbSet<UserProfile>  userProfiles { get; set; }
        public DbSet<Country> Countries { get; set; }

        public DbSet<State> states { get; set; }

        public DbSet<BankAccount> bankAccounts { get; set; }
        public DbSet<KYCDetails> kycdetails { get; set; }

    }
}
