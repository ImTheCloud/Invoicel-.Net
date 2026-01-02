namespace Invoicel.Models
{
    public class Billing
    {
        public string IdCustomer { get; set; }
        public string CustomerName { get; set; }
        public string OfferName { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal SubTotal { get; set; }
        public string Currency {  get; set; }

        public Billing() { }

        public Billing(string idCustomer, string customerName, string offerName, decimal unitPrice, int quantity, decimal subTotal, string currency)
        {
            IdCustomer = idCustomer;
            CustomerName = customerName;
            OfferName = offerName;
            UnitPrice = unitPrice;
            Quantity = quantity;
            SubTotal = subTotal;
            Currency = currency;
        }

        public bool IsEqualsTo(Billing billing)
        {
            return IdCustomer == billing.IdCustomer &&
                CustomerName == billing.CustomerName &&
                OfferName == billing.OfferName &&
                UnitPrice == billing.UnitPrice &&
                Quantity == billing.Quantity &&
                SubTotal == billing.SubTotal &&
                Currency == billing.Currency;
        }
    }
}
