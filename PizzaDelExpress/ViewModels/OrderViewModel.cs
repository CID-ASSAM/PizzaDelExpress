using System.ComponentModel.DataAnnotations.Schema;

namespace PizzaDelExpress.ViewModels
{
    public class OrderViewModel
    {
        public int PizzaID { get; set; }
        public int Quantity { get; set; }
                
    }
}
