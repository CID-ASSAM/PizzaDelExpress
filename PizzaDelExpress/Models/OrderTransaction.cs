using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PizzaDelExpress.Models
{
    public class OrderTransaction
    {
        public OrderTransaction()
        {
            IsActive = true;
            CreatedDate = DateTime.Now;
            CreatedBy = "Pizza Boy";
        }
        [JsonIgnore]
        [Key]
        public int Id { get; set; }
        [JsonIgnore]
        public int OrderID { get; set; }
        [JsonIgnore]
        public int StatusID { get; set; }
        [JsonIgnore]
        public int CustomerID { get; set; }
        [JsonIgnore]
        public int PizzaID { get; set; }
        public int Quantity { get; set; }
        [JsonIgnore]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        [JsonIgnore]
        public bool IsActive { get; set; }
        [JsonIgnore]
        public string CreatedBy { get; set; }
        [JsonIgnore]
        public DateTime CreatedDate { get; set; }
        [JsonIgnore]
        public string? ModifiedBy { get; set; }
        [JsonIgnore]
        public DateTime? ModifiedDate { get; set; }
    }
}
