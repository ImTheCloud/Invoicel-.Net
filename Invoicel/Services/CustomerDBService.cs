using Invoicel.Models;
using System.Data;
using System.Data.OleDb;

namespace Invoicel.Services
{
    public class CustomerDBService
    {
        private OleDbConnection Connection = new();
        private OleDbDataAdapter Adapter = new();
        private DataTable CustomerTable = new();
        private string AccessFilePath = Path.Combine(Application.StartupPath, "Invoicel.accdb");

        public CustomerDBService()
        {
            Connection.ConnectionString = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={AccessFilePath};Persist Security Info=False;";

            string DeleteCommandText = "DELETE FROM CUSTOMERS WHERE IdCustomer=@IdCustomer;";
            string InsertCommandText = "INSERT INTO CUSTOMERS VALUES(@IdCustomer,@NameCustomer,@FocusCode,@Margin);";
            string SelectCommandText = "SELECT * FROM CUSTOMERS;";
            string UpdateCommandText = "UPDATE CUSTOMERS SET FocusCode=@FocusCode,Margin=@Margin WHERE IdCustomer=@IdCustomer;";

            OleDbCommand DeleteCommand = new(DeleteCommandText, Connection);
            OleDbCommand InsertCommand = new(InsertCommandText, Connection);
            OleDbCommand SelectCommand = new(SelectCommandText, Connection);
            OleDbCommand UpdateCommand = new(UpdateCommandText, Connection);

            Adapter.DeleteCommand = DeleteCommand;
            Adapter.InsertCommand = InsertCommand;
            Adapter.SelectCommand = SelectCommand;
            Adapter.UpdateCommand = UpdateCommand;

            Adapter.DeleteCommand.Parameters.Add("@IdCustomer", OleDbType.VarChar, 100, "IdCustomer");

            Adapter.InsertCommand.Parameters.Add("@IdCustomer", OleDbType.VarChar, 100, "IdCustomer");
            Adapter.InsertCommand.Parameters.Add("@NameCustomer", OleDbType.VarChar, 100, "NameCustomer");
            Adapter.InsertCommand.Parameters.Add("@FocusCode", OleDbType.VarChar, 100, "FocusCode");
            Adapter.InsertCommand.Parameters.Add("@Margin", OleDbType.Currency, 100, "Margin");

            Adapter.UpdateCommand.Parameters.Add("@FocusCode", OleDbType.VarChar, 100, "FocusCode");
            Adapter.UpdateCommand.Parameters.Add("@Margin", OleDbType.Currency, 100, "Margin");
            Adapter.UpdateCommand.Parameters.Add("@IdCustomer", OleDbType.VarChar, 100, "IdCustomer");

            DataColumn IdCustomer = new("IdCustomer", Type.GetType("System.String"));
            DataColumn NameCustomer = new("NameCustomer", Type.GetType("System.String"));
            DataColumn FocusCode = new("FocusCode", Type.GetType("System.String"));
            DataColumn Margin = new("Margin", Type.GetType("System.Decimal"));

            CustomerTable.TableName = "Customers";

            CustomerTable.Columns.Add(IdCustomer);
            CustomerTable.Columns.Add(NameCustomer);
            CustomerTable.Columns.Add(FocusCode);
            CustomerTable.Columns.Add(Margin);

            GlobalUsings.CustomerDataSet.Tables.Clear();
            GlobalUsings.CustomerDataSet.Tables.Add(CustomerTable);
        }


        /// <summary>
        /// This method get all customers from the database and fill the Customer DataSet with those data
        /// </summary>
        public async Task SelectAllCustomers()
        {
            GlobalUsings.CustomerDataSet.Tables["Customers"].Clear();

            try
            {
                await Connection.OpenAsync();
                Adapter.Fill(GlobalUsings.CustomerDataSet.Tables["Customers"]);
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
        /// This method returns a specific Customer by his ID given in parameter
        /// </summary>
        /// <param name="idCustomer"></param>
        /// <returns>The customer found or null</returns>
        public async Task<Customer> GetCustomerById(string idCustomer)
        {
            Customer? customer = null;
            OleDbCommand command = new("SELECT * FROM CUSTOMERS WHERE IdCustomer=@IdCustomer", Connection);
            command.Parameters.Add("@IdCustomer", OleDbType.VarChar, 100).Value = idCustomer;

            try
            {
                await Connection.OpenAsync();
                OleDbDataReader reader = (OleDbDataReader)await command.ExecuteReaderAsync();
                if (reader.HasRows)
                {
                    while (await reader.ReadAsync())
                    {
                        customer = new(reader[0].ToString(), reader[1].ToString(), reader[2].ToString(), decimal.Parse(reader[3].ToString()));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                await Connection.CloseAsync();
            }

            return customer;
        }


        /// <summary>
        /// This method insert in the database a new Customer based on the parameter
        /// </summary>
        /// <param name="customer"></param>
        /// <returns></returns>
        public async Task InsertIntoDB(Customer customer)
        {
            try
            {
                await Connection.OpenAsync();
                Adapter.InsertCommand.Parameters[0].Value = customer.IdCustomer;
                Adapter.InsertCommand.Parameters[1].Value = customer.NameCustomer;
                Adapter.InsertCommand.Parameters[2].Value = customer.FocusCode;
                Adapter.InsertCommand.Parameters[3].Value = customer.Margin;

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
        /// This method allows us to update a customer into the database base on the new version of the customer to update
        /// </summary>
        /// <param name="customerToUpdate"></param>
        public async Task UpdateIntoDB(Customer customerToUpdate)
        {
            try
            {
                await Connection.OpenAsync();
                Adapter.UpdateCommand.Parameters[0].Value = customerToUpdate.FocusCode;
                Adapter.UpdateCommand.Parameters[1].Value = customerToUpdate.Margin;
                Adapter.UpdateCommand.Parameters[2].Value = customerToUpdate.IdCustomer;

                int line = await Adapter.UpdateCommand.ExecuteNonQueryAsync();
                if (line == 1) MessageBox.Show("The customer has been updated successfully");
                else MessageBox.Show("An error occured while updating the customer");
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
    }
}
