using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF1_G2.DataAnnotationModels
{
    internal class Transaction
    {
        [Key]
        public int Id { get; set; }

        public required string Description { get; set; }

        public decimal Amout { get; set; }

        public DateTime Date { get; set; }

        [Column("AL_Id")]
        public int AirlineId { get; set; }
    }
}
