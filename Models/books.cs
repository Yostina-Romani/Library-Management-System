using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libraryManagementSystem.Models
{
    internal class books
    { public int books_id { get; set; }
        public string books_name { get; set; }
        public int quantity {  get; set; }
        public int availabe_quantity { get; set; }
        public int cat_id {  get; set; }

    }
}
