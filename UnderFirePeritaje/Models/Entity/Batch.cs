using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnderFirePeritaje.Models.Entity
{
    public class Batch
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public int UserId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int TotalMeters { get; set; }
        public int TotalMetersApproved { get; set; }
        public int TotalMetersRejected { get; set; }
        public int TotalMetersReviewed { get; set; }
        public int UniqueIdentifier { get; set; }       
        public DateTime? RequestDate { get; set; }

        // Relación con la clase Cliente
        public Client Client { get; set; }
    }
}