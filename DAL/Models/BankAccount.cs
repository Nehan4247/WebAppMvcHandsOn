using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class BankAccount
    {
        public int BankAccountId { get; set; }
        public string AccountNumber { get; set; }
        public string AccountHolderName { get; set; }
        public string AccountType { get; set; }

        public KYCDetails KYCDetails { get; set; }
    }

    public class KYCDetails
    {
        public int KYCDetailsId { get; set; }
        public string DocumentType { get; set; }
        public string DocumentNumber { get; set; }
        public DateTime VerificationDate { get; set; }

        public int BankAccountId { get; set; }

        public BankAccount BankAccount { get; set; }
    }
}
