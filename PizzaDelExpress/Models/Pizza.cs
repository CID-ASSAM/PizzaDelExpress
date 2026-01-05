using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PizzaDelExpress.Models
{
    public class Pizza
    {
        public Pizza()
        {
            IsActive = true;
            CreatedDate = DateTime.Now;
            CreatedBy = "Pizza Boy";
        }
        
        [Key]
        public int Id { get; set; }

        [JsonPropertyName("pizzaName")]
        public string PName { get; set; }
        public string Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [JsonPropertyName("price (Rs₹)")]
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
