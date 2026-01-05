using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{ 
    [Table("tbl_Movies")]
    public class Movies
    {
        [Key]
        public int MovieId { get; set; }

        [Required(ErrorMessage = "Movie Name Required")]
        public string? MovieName { get; set; }

        [Required(ErrorMessage = "Release Date Required")]
        public DateTime ReleaseDate { get; set; }
    }
}
