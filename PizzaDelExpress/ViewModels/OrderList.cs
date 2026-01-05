namespace PizzaDelExpress.ViewModels
{
    public class OrderList
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerAddress { get; set; }
        public string Pizza { get; set; }
        public int Quantity { get; set; }
        public string Status { get; set; }
        public DateTime CreatedOn { get; set; }
    }

    

}
