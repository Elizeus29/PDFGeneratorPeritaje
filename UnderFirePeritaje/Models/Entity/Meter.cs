using System;

namespace UnderFirePeritaje.Models.Entity
{
    public class Meter
    {
        public int Id { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public MeterType Type { get; set; }
        public string Series { get; set; }
        public string NominalTension { get; set; }
        public string CurrentNominal { get; set; }
        public string CurrentMax { get; set; }
        public string MeasureConstant { get; set; }
        public string ExactClass { get; set; }
        public string Frequency { get; set; }
        public string Digits { get; set; }
        public string Status { get; set; }
        public string Register { get; set; }
        public int ManufacturedYear { get; set; }
        public string ManufacturedCountry { get; set; }
        public string ClientNumber { get; set; }
        public string ClienteAddress { get; set; }
        public string ClientCommune { get; set; }
        public string Owner { get; set; }
        public string Provider { get; set; }
        public int BatchId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string FrontImage { get; set; }
        public string SideImage { get; set; }

        // Relación con la clase Batch
        public Batch Batch { get; set; }
    }
}