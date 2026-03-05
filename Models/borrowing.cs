using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libraryManagementSystem.Models
{
    internal class borrowing
    { public int books_id { get; set;  }
        public int users_id { get; set;}
        public int borrow_id { get; set; }
        public Boolean isreturned {  get; set; }
        public DateTime return_date { get; set; }
        public DateTime borrow_date { get; set; }

    }
}
