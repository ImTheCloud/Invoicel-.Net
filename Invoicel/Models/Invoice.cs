
namespace Invoicel.Models
{
    public class Invoice
    {
        public string IdCustomer {  get; set; }
        public string CustomerName { get; set; }
        public string InvoiceNumber { get; set; }
        public string SkuName { get; set; }
        public decimal UnitPrice {  get; set; }
        public int Quantity { get; set; }
        public decimal SubTotal { get; set; }
        public string Currency {  get; set; }
        public string InvoiceDate { get; set; }

        public Invoice() { }

        public Invoice(string idCustomer, string customerName, string invoiceNumber, string skuName, decimal unitPrice, int quantity, decimal subTotal, string currency,string invoiceDate)
        {
            IdCustomer = idCustomer;
            CustomerName = customerName;
            InvoiceNumber = invoiceNumber;
            SkuName = skuName;
            UnitPrice = unitPrice;
            Quantity = quantity;
            SubTotal = subTotal;
            Currency = currency;
            InvoiceDate = invoiceDate;
        }

        public bool IsEqualsTo(Invoice invoice)
        {
            return IdCustomer == invoice.IdCustomer &&
                CustomerName == invoice.CustomerName &&
                InvoiceNumber == invoice.InvoiceNumber &&
                SkuName == invoice.SkuName &&
                UnitPrice == invoice.UnitPrice &&
                Quantity == invoice.Quantity &&
                SubTotal == invoice.SubTotal &&
                Currency == invoice.Currency &&
                InvoiceDate == invoice.InvoiceDate;
        }
    }
}
