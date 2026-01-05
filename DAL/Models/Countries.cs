using DAL.Models.DAL.Models.DAL.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    namespace DAL.Models
    {
        namespace DAL.Models
        {
            public class Country
            {
                public int CountryId { get; set; }
                public string CountryName { get; set; }

                public ICollection<State> States { get; set; }
            }
        }

        public class State
        {
            public int StateId { get; set; }
            public string StateName { get; set; }

            public int CountryId { get; set; }

            public Country Country { get; set; }
        }
    }

}
