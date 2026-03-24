using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SalesDataBase.SalesDatabase.models
{
    internal class Product
    {
        public int Id { get; set; }
        [Column(TypeName = "varchar(50)")]
        [Unicode(false)]
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; } = "No description";
        public ICollection<Sale> Sales { get; set; }
    }
}
