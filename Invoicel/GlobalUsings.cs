using System.Data;

namespace Invoicel
{
    public class GlobalUsings
    {
        public static DataSet InvoiceDataSet = new();
        public static DataSet CustomerDataSet = new();
        public static DataSet BillingDataSet = new();
        public static List<string> InvoiceCategories = new()
        {
            "CustomerId",
            "CustomerName",
            "InvoiceNumber",
            "SkuName",
            "UnitPrice",
            "Quantity",
            "Subtotal",
            "Currency",
            "Date",
        };
        public static List<string> BillingCategories = new()
        {
            "CustomerId",
            "CustomerName",
            "OfferName",
            "UnitPrice",
            "Quantity",
            "Subtotal",
            "Currency",
            "Date"
        };
        public static List<string> CustomerCategories = new()
        {
            "IdCustomer",
            "NameCustomer",
            "FocusCode",
            "Margin"
        };
    }
}
