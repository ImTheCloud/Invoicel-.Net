using Invoicel.Models;
using System.Data;
using System.Data.OleDb;

namespace Invoicel.Services
{
    public class InvoiceDBService
    {
        private OleDbConnection Connection = new();
        private OleDbDataAdapter Adapter = new();
        private DataTable InvoiceTable = new();
        private string AccessFilePath = Path.Combine(Application.StartupPath, "Invoicel.accdb");

        public InvoiceDBService()
        {
            Connection.ConnectionString = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={AccessFilePath};Persist Security Info=False;";

            string DeleteCommandText = "DELETE FROM INVOICES WHERE IdCustomer=@IdCustomer;";
            string InsertCommandText = "INSERT INTO INVOICES VALUES(@IdCustomer,@CustomerName,@InvoiceNumber,@SkuName,@UnitPrice,@Quantity,@SubTotal,@Currency,@InvoiceDate);";
            string SelectCommandText = "SELECT * FROM INVOICES;";

            OleDbCommand DeleteCommand = new(DeleteCommandText, Connection);
            OleDbCommand InsertCommand = new(InsertCommandText, Connection);
            OleDbCommand SelectCommand = new(SelectCommandText, Connection);

            Adapter.DeleteCommand = DeleteCommand;
            Adapter.InsertCommand = InsertCommand;
            Adapter.SelectCommand = SelectCommand;

            Adapter.DeleteCommand.Parameters.Add("@IdCustomer", OleDbType.VarChar, 50, "IdCustomer");

            Adapter.InsertCommand.Parameters.Add("@IdCustomer", OleDbType.VarChar, 100, "IdCustomer");
            Adapter.InsertCommand.Parameters.Add("@CustomerName", OleDbType.VarChar, 100, "CustomerName");
            Adapter.InsertCommand.Parameters.Add("@InvoiceNumber", OleDbType.VarChar, 100, "InvoiceNumber");
            Adapter.InsertCommand.Parameters.Add("@SkuName", OleDbType.VarChar, 100, "SkuName");
            Adapter.InsertCommand.Parameters.Add("@UnitPrice", OleDbType.Currency, 100, "UnitPrice");
            Adapter.InsertCommand.Parameters.Add("@Quantity", OleDbType.Integer, 100, "Quantity");
            Adapter.InsertCommand.Parameters.Add("@SubTotal", OleDbType.Currency, 30, "SubTotal");
            Adapter.InsertCommand.Parameters.Add("@Currency", OleDbType.VarChar, 20, "Currency");
            Adapter.InsertCommand.Parameters.Add("@InvoiceDate", OleDbType.VarChar, 50, "InvoiceDate");

            DataColumn IdCustomer = new("IdCustomer", Type.GetType("System.String"));
            DataColumn CustomerName = new("CustomerName", Type.GetType("System.String"));
            DataColumn InvoiceNumber = new("InvoiceNumber", Type.GetType("System.String"));
            DataColumn SkuName = new("SkuName", Type.GetType("System.String"));
            DataColumn UnitPrice = new("UnitPrice", Type.GetType("System.Decimal"));
            DataColumn Quantity = new("Quantity", Type.GetType("System.Int16"));
            DataColumn SubTotal = new("SubTotal", Type.GetType("System.Decimal"));
            DataColumn Currency = new("Currency", Type.GetType("System.String"));
            DataColumn InvoiceDate = new("InvoiceDate", Type.GetType("System.String"));

            InvoiceTable.TableName = "Invoices";

            InvoiceTable.Columns.Add(IdCustomer);
            InvoiceTable.Columns.Add(CustomerName);
            InvoiceTable.Columns.Add(InvoiceNumber);
            InvoiceTable.Columns.Add(SkuName);
            InvoiceTable.Columns.Add(UnitPrice);
            InvoiceTable.Columns.Add(Quantity);
            InvoiceTable.Columns.Add(SubTotal);
            InvoiceTable.Columns.Add(Currency);
            InvoiceTable.Columns.Add(InvoiceDate);

            GlobalUsings.InvoiceDataSet.Tables.Clear();
            GlobalUsings.InvoiceDataSet.Tables.Add(InvoiceTable);
        }

        /// <summary>
        /// This method gets all invoices from the database and fill the Invoice DataSet
        /// </summary>
        public async Task SelectAllInvoices()
        {
            GlobalUsings.InvoiceDataSet.Tables["Invoices"].Clear();

            try
            {
                await Connection.OpenAsync();
                Adapter.Fill(GlobalUsings.InvoiceDataSet.Tables["Invoices"]);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                await Connection.CloseAsync();
            }
        }

        /// <summary>
        /// This method get specific invoices based on his ID given in parameter
        /// </summary>
        /// <param name="idCustomer">ID of invoices to find</param>
        /// <returns>List of those invoices found</returns>
        public async Task<List<Invoice>> GetInvoicesById(string idCustomer)
        {
            List<Invoice> invoices = new();
            OleDbCommand command = new("SELECT * FROM INVOICES WHERE IdCustomer=@IdCustomer", Connection);
            command.Parameters.Add("@IdCustomer", OleDbType.VarChar, 50, idCustomer);

            try
            {
                await Connection.OpenAsync();
                OleDbDataReader reader = (OleDbDataReader) await command.ExecuteReaderAsync();
                if(reader.HasRows)
                {
                    while(await reader.ReadAsync())
                    {
                        Invoice invoice = new(
                            reader[0].ToString(), 
                            reader[1].ToString(),
                            reader[2].ToString(),
                            reader[3].ToString(),
                            decimal.Parse(reader[4].ToString()),
                            int.Parse(reader[5].ToString()),
                            decimal.Parse(reader[6].ToString()),
                            reader[7].ToString(),
                            reader[8].ToString()
                        );
                        invoices.Add(invoice);
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                await Connection.CloseAsync();
            }

            return invoices; 
        }


        /// <summary>
        /// This method insert into the database a new Invoice
        /// </summary>
        /// <param name="invoice">Invoice item to insert</param>
        public async Task InsertIntoDB(Invoice invoice)
        {
            try
            {
                await Connection.OpenAsync();
                Adapter.InsertCommand.Parameters[0].Value = invoice.IdCustomer;
                Adapter.InsertCommand.Parameters[1].Value = invoice.CustomerName;
                Adapter.InsertCommand.Parameters[2].Value = invoice.InvoiceNumber;
                Adapter.InsertCommand.Parameters[3].Value = invoice.SkuName;
                Adapter.InsertCommand.Parameters[4].Value = invoice.UnitPrice;
                Adapter.InsertCommand.Parameters[5].Value = invoice.Quantity;
                Adapter.InsertCommand.Parameters[6].Value = invoice.SubTotal;
                Adapter.InsertCommand.Parameters[7].Value = invoice.Currency;
                Adapter.InsertCommand.Parameters[8].Value = invoice.InvoiceDate;

                await Adapter.InsertCommand.ExecuteNonQueryAsync();
                
            }
            catch (OleDbException ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                await Connection.CloseAsync();
            }
        }
    }
}
