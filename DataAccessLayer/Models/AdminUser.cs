using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Models
{
    public class AdminUser
    {
        [Key]
        public int Id { get; set; }
        [Required,StringLength(25)]
        public string EmailId { get; set; }=string.Empty;

        [Required, StringLength(15)]
        public string Password { get; set; }=string.Empty ;

    }
}
