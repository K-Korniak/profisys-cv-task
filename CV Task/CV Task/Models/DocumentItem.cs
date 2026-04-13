using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CsvHelper.Configuration.Attributes;

namespace CV_Task.Models
{
    public class DocumentItem
    {
        [Ignore]public int Id { get; set; }

        public int DocumentId { get; set; }
        public int Ordinal { get; set; }
        public string Product {  get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public int TaxRate { get; set; }

        [Ignore]public DocumentModel Document { get; set; }
    }
}
