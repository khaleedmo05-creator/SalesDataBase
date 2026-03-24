using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SalesDataBase.SalesDatabase.models
{
    internal class Customer
    {
        public int CustomerId { get; set; }
        [Column(TypeName = "varchar(100)")]
        [Unicode(false)]

        public string Name { get; set; }
        [Column(TypeName = "varchar(80)")]

        public string Email { get; set; }

        public string CreaditCardNumber { get; set; }

        public ICollection<Sale> Sales { get; set; }
    }
}
