using System.Text.Json.Serialization;

namespace PizzaDelExpress.Models
{
    public class OrderStatus
    {
        public OrderStatus()
        {
            IsActive = true;
            CreatedDate = DateTime.Now;
            CreatedBy = "Pizza Boy";
        }

        public int Id { get; set; }
        public string Status { get; set; }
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
