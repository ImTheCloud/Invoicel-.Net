using Invoicel.Models;
using System.Data;
using System.Data.OleDb;

namespace Invoicel.Services
{
    public class BillingDBService
    {
        private OleDbConnection Connection = new();
        private OleDbDataAdapter Adapter = new();
        private DataTable BillingTable = new();
        private string AccessFilePath = Path.Combine(Application.StartupPath, "Invoicel.accdb");

        public BillingDBService() 
        {
            Connection.ConnectionString = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={AccessFilePath};Persist Security Info=False;";

            string DeleteCommandText = "DELETE FROM BILLINGS WHERE IdCustomer=@IdCustomer;";
            string InsertCommandText = "INSERT INTO BILLINGS VALUES(@IdCustomer,@CustomerName,@OfferName,@UnitPrice,@Quantity,@SubTotal,@Currency);";
            string SelectCommandText = "SELECT * FROM BILLINGS;";

            OleDbCommand DeleteCommand = new(DeleteCommandText, Connection);
            OleDbCommand InsertCommand = new(InsertCommandText, Connection);
            OleDbCommand SelectCommand = new(SelectCommandText, Connection);

            Adapter.DeleteCommand = DeleteCommand;
            Adapter.InsertCommand = InsertCommand;
            Adapter.SelectCommand = SelectCommand;

            Adapter.DeleteCommand.Parameters.Add("@IdCustomer", OleDbType.VarChar, 100, "IdCustomer");

            Adapter.InsertCommand.Parameters.Add("@IdCustomer", OleDbType.VarChar, 100, "IdCustomer");
            Adapter.InsertCommand.Parameters.Add("@CustomerName", OleDbType.VarChar, 100, "CustomerName");
            Adapter.InsertCommand.Parameters.Add("@OfferName", OleDbType.VarChar, 100, "OfferName");
            Adapter.InsertCommand.Parameters.Add("@UnitPrice", OleDbType.Currency, 2000,"UnitPrice");
            Adapter.InsertCommand.Parameters.Add("@Quantity", OleDbType.Integer, 2000, "Quantity");
            Adapter.InsertCommand.Parameters.Add("@SubTotal", OleDbType.Currency, 2000, "SubTotal");
            Adapter.InsertCommand.Parameters.Add("@Currency", OleDbType.VarChar, 50, "Currency");

            DataColumn IdCustomer = new("IdCustomer", Type.GetType("System.String"));
            DataColumn CustomerName = new("CustomerName", Type.GetType("System.String"));
            DataColumn OfferName = new("OfferName", Type.GetType("System.String"));
            DataColumn UnitPrice = new("UnitPrice", Type.GetType("System.Decimal"));
            DataColumn Quantity = new("Quantity", Type.GetType("System.Int16"));
            DataColumn SubTotal = new("SubTotal", Type.GetType("System.Decimal"));
            DataColumn Currency = new("Currency", Type.GetType("System.String"));

            BillingTable.TableName = "Billings";

            BillingTable.Columns.Add(IdCustomer);
            BillingTable.Columns.Add(CustomerName);
            BillingTable.Columns.Add(OfferName);
            BillingTable.Columns.Add(UnitPrice);
            BillingTable.Columns.Add(Quantity);
            BillingTable.Columns.Add(SubTotal);
            BillingTable.Columns.Add(Currency);

            GlobalUsings.BillingDataSet.Tables.Clear();
            GlobalUsings.BillingDataSet.Tables.Add(BillingTable);
        }

        /// <summary>
        /// This method gets all billings from the database and fill the Billing DataSet with those data
        /// </summary>
        public async Task SelectAllBillings()
        {
            GlobalUsings.BillingDataSet.Tables["Billings"].Clear();

            try
            {
                await Connection.OpenAsync();
                Adapter.Fill(GlobalUsings.BillingDataSet.Tables["Billings"]);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                await Connection.CloseAsync();
            }
        }

        /// <summary>
        /// This method insert a new billing in the database based on the parameter which is the new item to add
        /// </summary>
        ///  /// <param name="billing"></param>
        public async Task InsertIntoDB(Billing billing)
        {
            try
            {
                await Connection.OpenAsync();
                Adapter.InsertCommand.Parameters[0].Value = billing.IdCustomer;
                Adapter.InsertCommand.Parameters[1].Value = billing.CustomerName;
                Adapter.InsertCommand.Parameters[2].Value = billing.OfferName;
                Adapter.InsertCommand.Parameters[3].Value = billing.UnitPrice;
                Adapter.InsertCommand.Parameters[4].Value = billing.Quantity;
                Adapter.InsertCommand.Parameters[5].Value = billing.SubTotal;
                Adapter.InsertCommand.Parameters[6].Value = billing.Currency;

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

        /// <summary>
        /// This method checks if a billing is already in the database to prevent duplication
        /// </summary>
        /// <param name="billing"></param>
        /// <returns>It returns the output of the verification (true if exists and false if not)</returns>
        public async Task<bool> IsBillingAlreadyInDB(Billing billing)
        {
            OleDbCommand command = new("SELECT * FROM BILLINGS WHERE IdCustomer=@IdCustomer", Connection);
            command.Parameters.Add("@IdCustomer", OleDbType.VarChar, 50).Value = billing.IdCustomer;
            bool exists = false;

            try
            {
                await Connection.OpenAsync();
                OleDbDataReader reader = (OleDbDataReader)await command.ExecuteReaderAsync();
                exists = reader.HasRows;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                await Connection.CloseAsync();
            }

            return exists;
        }
    }
}
