using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnderFirePeritaje.Models.Entity
{
    public class VisualMeterFailure
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public MeterType MeterType { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}