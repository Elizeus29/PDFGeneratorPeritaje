using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnderFirePeritaje.Models.Entity
{
    public class WorkTable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ModelBrand { get; set; }
        public string ExactClass { get; set; }
        public string Trace { get; set; }   
        public string Series { get; set; }
        public string CertNumber { get; set; }
        public string CertIssuer { get; set; }

        public MeterType MeterType { get; set; }
        public DateTime? DeletedAt { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string UniqueGUID { get; set; }
    }

}
