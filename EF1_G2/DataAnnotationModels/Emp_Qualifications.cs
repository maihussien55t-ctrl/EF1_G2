using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF1_G2.DataAnnotationModels
{
    internal class Emp_Qualifications
    {
        [Key]
        [Column("Emp_Id")]
        public int EmployeeId { get; set; }

        public string Qualifications { get; set; }
    }
}
