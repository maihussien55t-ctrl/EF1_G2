using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EF1_G2.DataAnnotationModels
{
    internal class Aircraft
    {
        [Key]
        public int Id { get; set; }

        public int Capacity { get; set; }

        [Required]
        public string Model { get; set; }

        public string Maj_pilot { get; set; }
        public string Assistant { get; set; }
        public string Host1 { get; set; }
        public string Host2 { get; set; }

        [Column("AL_Id")]
        public int AirlineId { get; set; }
    }
}
