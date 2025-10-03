using System;

namespace UnderFirePeritaje.Models.Entity
{
    public class Execution
    {
        public long Id { get; set; }
        public int MeterId { get; set; }
        public float? Test100_1 { get; set; }
        public float? Test10_1 { get; set; }
        public float? Test100_05 { get; set; }
        public float? Test10_05 { get; set; }
        public TestStatus TestStart { get; set; }
        public TestStatus TestEmptyStart { get; set; }
        public bool Accomplished { get; set; }
        public int UserId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string FrontImage { get; set; }
        public string SideImage { get; set; }
        public int WorkTableId { get; set; }        

        // Relaciones con las clases
        public Meter Meter { get; set; }
        public User User { get; set; }
        public WorkTable WorkTable { get; set; }
        public VisualMeterFailure VisualMeterFailure { get; set; }
        public VisualFunction VisualFunction { get; set; }
        public VisualRegistrator VisualRegistrator { get; set; }
        public VisualCover VisualCover { get; set; }
        public VisualSeal VisualSeal { get; set; }
    }
}