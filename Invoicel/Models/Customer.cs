namespace Invoicel.Models
{
    public class Customer
    {
        public string IdCustomer {  get; set; }
        public string NameCustomer { get; set; }
        public string FocusCode {  get; set; }
        public decimal Margin { get; set; }

        public Customer() { }

        public Customer(string idCustomer, string nameCustomer, string focusCode, decimal margin)
        {
            IdCustomer = idCustomer;
            NameCustomer = nameCustomer;
            FocusCode = focusCode;
            Margin = margin;
        }
    }
}
