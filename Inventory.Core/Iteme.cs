using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Core
{
    public class Iteme
    {
        public int Id { get; set; }
        public string Name { get; set; }

        //موجودی محصول در انبار 
        public int Quantity { get; set; }

       // ستونی که هم زمانی رو کنتزل میکنه
       //یا [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
