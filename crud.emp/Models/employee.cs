using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace crud.emp.Models
{
    public class employee
    {
        [Key]
        [DisplayName("ID")]
        public int Emp_id { get; set; }
        [Required]
        [MaxLength(100)]
        [DisplayName("Name")]
        public string name { get; set; }
        [Required]
        [DisplayName("Age")]
        public int age { get; set; }
        [Required]
        [DisplayName("Gender")]
        public string emp_Gender { get; set; }
        [Required]
        [DisplayName("DOJ")]
        public DateTime Doj  { get; set; }
        [Required]
        [DisplayName("Designation")]
        public string Designation{ get; set; }
        [Required]
        [DisplayName("Salary")]
        public int salry { get; set; }
        
    }
}
