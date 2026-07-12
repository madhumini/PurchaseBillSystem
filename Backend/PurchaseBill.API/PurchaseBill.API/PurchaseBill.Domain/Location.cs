using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PurchaseBill.Domain.Entities
{
    public class Location
    {
        public int Id { get; set; }

        public string Location_Code { get; set; } = string.Empty;

        public string Location_Name { get; set; } = string.Empty;

        public DateTime Created_Date { get; set; }
    }
}
