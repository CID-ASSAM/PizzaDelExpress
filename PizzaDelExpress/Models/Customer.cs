using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PizzaDelExpress.Models
{
    public class Customer
    {
        public Customer()
        {
            IsActive = true;
            CreatedDate = DateTime.Now;
            CreatedBy = "Pizza Boy";
        }
        [JsonIgnore]
        public int Id { get; set; }
        public string Name { get; set; }

        [Required(ErrorMessage = "Mobile Number is required.")]
        // Regex for a 10-digit number
        [RegularExpression(@"^([0-9]{10})$", ErrorMessage = "Invalid Mobile Number. Must be 10 digits.")]
        public string Phone { get; set; }
        public string Address { get; set; }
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
