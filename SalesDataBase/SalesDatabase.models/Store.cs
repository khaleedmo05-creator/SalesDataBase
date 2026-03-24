using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SalesDataBase.SalesDatabase.models
{
    internal class Store
    {
        public int StoreId { get; set; }
        [Column(TypeName = "varchar(80)")]
        [Unicode(false)]

        public string Name { get; set; }

        public ICollection<Sale> Sales { get; set; }
    }
}
