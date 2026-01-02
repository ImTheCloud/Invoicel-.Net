using Invoicel.Models;
using Invoicel.Services;
using Invoicel.Views.Popup;
using System.Data;

namespace Invoicel.Views
{
    public partial class AnalyseScreen : Form
    {
        private static AnalyseScreen? _instance;
        private List<Customer> listOfCustomersInDatabase = new();
        private CustomerDBService customerService = new();

        public static AnalyseScreen Instance
        {
            get
            {
                if (_instance == null || _instance.IsDisposed)
                {
                    _instance = new AnalyseScreen();
                }
                return _instance;
            }
        }

        private AnalyseScreen()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        private async void AnalyseScreen_Load(object sender, EventArgs e)
        {
            // Setting the list of customers variable with data coming from the DB
            await customerService.SelectAllCustomers();
            listOfCustomersInDatabase = GlobalUsings.CustomerDataSet.Tables["Customers"]
                .AsEnumerable()
                .Select(customer => new Customer()
                {
                    IdCustomer = customer.Field<string>("IdCustomer"),
                    NameCustomer = customer.Field<string>("NameCustomer"),
                    FocusCode = customer.Field<string>("FocusCode"),
                    Margin = customer.Field<decimal>("Margin")
                }).ToList();

            customersGrid.AllowUserToAddRows = false; // Preventing from adding a new item from the UI and erase the interesting row in the end
            UpdateGridWithArray(customersGrid, listOfCustomersInDatabase);

            // Handeling the event on clicking on a Cell
            customersGrid.CellClick += async (sender, args) =>
            {
                int rowOfCellCLicked = args.RowIndex;
                if (rowOfCellCLicked >= 0) // -1 equals to categorie's name
                {
                    // Opening the popup to update customer
                    string idCustomerCell = (string) customersGrid.Rows[rowOfCellCLicked].Cells[0].Value;
                    Customer? customerSelected = listOfCustomersInDatabase.Find(c => c.IdCustomer == idCustomerCell);
                    CustomerUpdatePopUp updatePopUp = new(customerSelected);
                    DialogResult result = updatePopUp.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        await customerService.SelectAllCustomers();
                        Customer? updatedCustomer = GlobalUsings.CustomerDataSet.Tables["Customers"]
                            .AsEnumerable()
                            .Select(customer => new Customer()
                            {
                                IdCustomer = customer.Field<string>("IdCustomer"),
                                NameCustomer = customer.Field<string>("NameCustomer"),
                                FocusCode = customer.Field<string>("FocusCode"),
                                Margin = customer.Field<decimal>("Margin")
                            })
                            .FirstOrDefault(c => c.IdCustomer == customerSelected.IdCustomer);

                        if (updatedCustomer != null)
                        {
                            int index = listOfCustomersInDatabase.FindIndex(c => c.IdCustomer == updatedCustomer.IdCustomer);
                            listOfCustomersInDatabase[index] = updatedCustomer;
                            UpdateGridWithArray(customersGrid, listOfCustomersInDatabase);
                        }
                    }
                }
            };

            // Setting up the filter dropdown and filling it
            customersFilterDropdown.Items.Add("All");
            listOfCustomersInDatabase.ForEach(c => customersFilterDropdown.Items.Add(c.NameCustomer));
            
            // Handling event on choosing item in the dropdown
            customersFilterDropdown.SelectionChangeCommitted += (sender, args) =>
            {
                string customerSelected = ((ComboBox)sender).SelectedItem.ToString();
                if (customerSelected != "All")
                {
                    List<Customer> filteredCustomer = listOfCustomersInDatabase.FindAll(c => c.NameCustomer == customerSelected);
                    UpdateGridWithArray(customersGrid, filteredCustomer);
                }
                else
                {
                    UpdateGridWithArray(customersGrid, listOfCustomersInDatabase);
                }
            };
        }

        /// <summary>
        /// Creating the Grid
        /// </summary>
        /// <param name="list">The list of customer to know how much columns and rows we need to create and display</param>
        private void InitializeGridView(List<Customer> list)
        {
            DataTable dataTable = new();

            int rowCount = list.Count;
            int colCount = GlobalUsings.CustomerCategories.Count;

            for (int row = 0; row < rowCount; row++) dataTable.Rows.Add();
            for (int col = 0; col < colCount; col++) dataTable.Columns.Add();

            customersGrid.DataSource = dataTable;

            for (int col = 0; col < colCount; col++)
            {
                customersGrid.Columns[col].Width = (customersGrid.Width / colCount);
                customersGrid.Columns[col].HeaderText = GlobalUsings.CustomerCategories[col];
            }

            for (int row = 0; row < rowCount; row++) customersGrid.Rows[row].Height = 20;
            customersGrid.RowHeadersVisible = false;
        }

        /// <summary>
        /// Updating the grid with filtered and modified data regarding filtering or something like that
        /// </summary>
        /// <param name="grid">We give the reference of the grid to update</param>
        /// <param name="data">We give the information to display into cells</param>
        private void UpdateGridWithArray(DataGridView grid, List<Customer> data)
        {
            InitializeGridView(data);

            for (int row = 0; row < grid.RowCount; row++)
            {
                Customer customer = data[row];
                grid.Rows[row].Cells[0].Value = customer.IdCustomer;
                grid.Rows[row].Cells[1].Value = customer.NameCustomer;
                grid.Rows[row].Cells[2].Value = customer.FocusCode;
                grid.Rows[row].Cells[3].Value = customer.Margin;
            }
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
