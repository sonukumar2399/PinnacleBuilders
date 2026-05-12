using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Models
{
    public class UserDetails
    {
        [Key]
        public int Id { get; set; }

        [Required,StringLength(35)]
        public string FirstName { get; set; }=string.Empty;

        [Required, StringLength(35)]
        public string LastName { get; set; }= string.Empty;

        [Required, StringLength(50)]
        public string EmailId { get; set; }=string.Empty;

        [Required, StringLength(15)]
        public string Max_Budget { get; set; } = string.Empty;

        [Required, StringLength(10)]
        public string Phone { get; set; } = string.Empty;

        [Required, StringLength(35)]
        public string Location { get; set; } = string.Empty;

        [Required, StringLength(35)]
        public string Property_Type {  get; set; } = string.Empty;

    }
}
