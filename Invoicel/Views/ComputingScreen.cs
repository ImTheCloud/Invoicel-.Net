using Invoicel.Models;
using Invoicel.Services;
using System.Data;

namespace Invoicel.Views
{
    public partial class ComputingScreen : Form
    {
        private string date;
        private string[] excelFilesPath;
        private object[,]? excelValuesInvoice;
        private object[,]? excelValuesBilling;

        private List<string> categoriesInvoice = new();
        private List<string> categoriesBilling = new();

        private List<Customer> customerList = new();
        private List<Billing> billingList = new();
        private List<Invoice> invoiceList = new();

        private InvoiceDBService invoiceService = new();
        private BillingDBService billingService = new();
        private CustomerDBService customerService = new();


        public ComputingScreen(string[] excelFiles, string date)
        {
            InitializeComponent();
            this.excelFilesPath = excelFiles;
            this.date = date;
            this.WindowState = FormWindowState.Maximized;
            OnFormLoad();
        }

        private void OnFormLoad()
        {
            progressBarSaving.Visible = false;

            categoriesInvoice = GlobalUsings.InvoiceCategories;
            excelValuesInvoice = ExcelService.GetExcelTableValues(excelFilesPath[0], categoriesInvoice); // Filling the invoice 2D array for the grid

            categoriesBilling = GlobalUsings.BillingCategories;
            excelValuesBilling = ExcelService.GetExcelTableValues(excelFilesPath[1], categoriesBilling); // Filling the billing 2D array for the grid

            InitializeDataGridView();

            try
            {
                UpdateGridWithArray(dataGridInvoice, excelValuesInvoice);
                UpdateGridWithArray(dataGridBilling, excelValuesBilling);

                ExtractCustomersFromMatrice(excelValuesInvoice);
                ExtractCustomersFromMatrice(excelValuesBilling);

                SetListsFromMatrice();

                saveBtn.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " " + ex.StackTrace);
                saveBtn.Enabled = false;
                saveBtn.BackColor = Color.Gray;
            }
        }

        /// <summary>
        /// This method extracts and add to the customer list regarding data to insert into the customers table into the DB
        /// </summary>
        /// <param name="data">2D array object where we can found customers (basicaly the left and right grid displayed)</param>
        private void ExtractCustomersFromMatrice(object[,] data)
        {
            for (int row = 0; row < data.GetLength(0) - 1; row++)
            {
                string id = data.GetValue(row, 0).ToString();
                string name = data.GetValue(row, 1).ToString();
                if (customerList.Find(c => c.IdCustomer == id) == null) customerList.Add(new Customer(id, name, $"BE-{name}-FOCUS", 25.19m));
            }
        }

        /// <summary>
        /// This method fills up the list of invoices and billings to make easier to insert them into their tables in the DB
        /// because their method to insert into the DB takes in the parameter an object according to the element to add
        /// </summary>
        private void SetListsFromMatrice()
        {
            for (int row = 0; row < excelValuesInvoice.GetLength(0) - 1; row++)
            {
                if (decimal.TryParse((string)excelValuesInvoice.GetValue(row, 4), out decimal unitPrice) &&
                    int.TryParse((string)excelValuesInvoice.GetValue(row, 5), out int quantity) &&
                    decimal.TryParse((string)excelValuesInvoice.GetValue(row, 6), out decimal subTotal))
                {
                    invoiceList.Add(new Invoice(
                        (string)excelValuesInvoice.GetValue(row, 0),
                        (string)excelValuesInvoice.GetValue(row, 1),
                        (string)excelValuesInvoice.GetValue(row, 2),
                        (string)excelValuesInvoice.GetValue(row, 3),
                        unitPrice,
                        quantity,
                        subTotal,
                        (string)excelValuesInvoice.GetValue(row, 7),
                        date
                    ));
                }
            }

            for (int row = 0; row < excelValuesBilling.GetLength(0) - 1; row++)
            {
                if (decimal.TryParse((string)excelValuesBilling.GetValue(row, 3), out decimal someDecimalValue) &&
                    int.TryParse((string)excelValuesBilling.GetValue(row, 4), out int someIntValue) &&
                    decimal.TryParse((string)excelValuesBilling.GetValue(row, 5), out decimal anotherDecimalValue))
                {
                    billingList.Add(new Billing(
                        (string)excelValuesBilling.GetValue(row, 0),
                        (string)excelValuesBilling.GetValue(row, 1),
                        (string)excelValuesBilling.GetValue(row, 2),
                        someDecimalValue,
                        someIntValue,
                        anotherDecimalValue,
                        (string)excelValuesBilling.GetValue(row, 6)
                    ));
                }
            }
        }


        /// <summary>
        /// This method creates the 2 grids
        /// </summary>
        private void InitializeDataGridView()
        {
            DataTable dataTableInvoice = new();
            DataTable dataTableBilling = new();

            //Invoice
            int rowCount = excelValuesInvoice.GetLength(0) - 1;
            int colCount = categoriesInvoice.Count;

            for (int col = 0; col < colCount; col++) dataTableInvoice.Columns.Add();
            for (int row = 0; row < rowCount; row++) dataTableInvoice.Rows.Add();

            dataGridInvoice.DataSource = dataTableInvoice;

            for (int col = 0; col < colCount; col++)
            {
                dataGridInvoice.Columns[col].Width = (dataGridInvoice.Width / categoriesInvoice.Count);
                dataGridInvoice.Columns[col].HeaderText = categoriesInvoice[col];
            }

            for (int row = 0; row < rowCount; row++)
            {
                dataGridInvoice.Rows[row].Height = 20;
            }
            dataGridInvoice.RowHeadersVisible = false;

            //Billing
            int rCount = excelValuesBilling.GetLength(0) - 1;
            int cCount = categoriesBilling.Count;

            for (int col = 0; col < cCount; col++) dataTableBilling.Columns.Add();
            for (int row = 0; row < rCount; row++) dataTableBilling.Rows.Add();

            dataGridBilling.DataSource = dataTableBilling;

            for (int col = 0; col < cCount; col++)
            {
                dataGridBilling.Columns[col].Width = (dataGridBilling.Width / categoriesBilling.Count);
                dataGridBilling.Columns[col].HeaderText = categoriesBilling[col];
            }

            for (int row = 0; row < rCount; row++)
            {
                dataGridBilling.Rows[row].Height = 20;
            }
            dataGridBilling.RowHeadersVisible = false;

        }


        /// <summary>
        /// Updating the grid with filtered and modified data regarding filtering or something like that
        /// </summary>
        /// <param name="grid">We give the reference of the grid to update</param>
        /// <param name="data">We give the information to display into cells</param>
        private void UpdateGridWithArray(DataGridView grid, object[,] data)
        {
            for (int row = 0; row < grid.RowCount; row++)
            {
                for (int col = 0; col < grid.ColumnCount; col++)
                {
                    if (col == grid.ColumnCount - 1)
                    {
                        grid.Rows[row].Cells[col].Value = date;
                    }
                    else grid.Rows[row].Cells[col].Value = data[row, col];
                }
            }
        }

        /// <summary>
        /// Refactoring to make easier to call into the Load function called on the opening of this window
        /// </summary>
        private async Task<List<Invoice>> InvoicesAsync()
        {
            await invoiceService.SelectAllInvoices();
            return GlobalUsings.InvoiceDataSet.Tables["Invoices"]
               .AsEnumerable()
               .Select(invoice => new Invoice()
               {
                   IdCustomer = invoice.Field<string>("IdCustomer"),
                   CustomerName = invoice.Field<string>("CustomerName"),
                   InvoiceNumber = invoice.Field<string>("InvoiceNumber"),
                   SkuName = invoice.Field<string>("SkuName"),
                   UnitPrice = invoice.Field<decimal>("UnitPrice"),
                   Quantity = invoice.Field<Int16>("Quantity"),
                   SubTotal = invoice.Field<decimal>("SubTotal"),
                   Currency = invoice.Field<string>("Currency"),
                   InvoiceDate = invoice.Field<string>("InvoiceDate")
               }).ToList();
        }


        /// <summary>
        /// Refactoring to make easier to call into the Load function called on the opening of this window
        /// </summary>
        private async Task<List<Billing>> BillingsAsync()
        {
            await billingService.SelectAllBillings();
            return GlobalUsings.BillingDataSet.Tables["Billings"]
                .AsEnumerable()
                .Select(billing => new Billing()
                {
                    IdCustomer = billing.Field<string>("IdCustomer"),
                    CustomerName = billing.Field<string>("CustomerName"),
                    OfferName = billing.Field<string>("OfferName"),
                    UnitPrice = billing.Field<decimal>("UnitPrice"),
                    Quantity = billing.Field<Int16>("Quantity"),
                    SubTotal = billing.Field<decimal>("SubTotal"),
                    Currency = billing.Field<string>("Currency")
                }).ToList();
        }


        /// <summary> Handeling the event of the save button when clicked </summary>
        private async void saveBtn_Click(object sender, EventArgs e)
        {
            progressBarSaving.Visible = true;
            progressBarSaving.BringToFront();
            progressBarSaving.Style = ProgressBarStyle.Continuous;
            progressBarSaving.Minimum = 0;
            progressBarSaving.Maximum = invoiceList.Count + billingList.Count + customerList.Count;

            List<Invoice> invoices = await InvoicesAsync();
            List<Billing> billings = await BillingsAsync();

            foreach (Invoice invoice in invoiceList)
            {
                progressBarSaving.Value += 1;
                Invoice? i = invoices.Find(x => x.IsEqualsTo(invoice));
                if (i == null) await invoiceService.InsertIntoDB(invoice);

                invoices = await InvoicesAsync();
            }

            foreach (Billing billing in billingList)
            {
                progressBarSaving.Value += 1;
                Billing? b = billings.Find(x => x.IsEqualsTo(billing));
                if (b == null) await billingService.InsertIntoDB(billing);

                billings = await BillingsAsync();
            }

            foreach (Customer customer in customerList)
            {
                progressBarSaving.Value += 1;
                Customer c = await customerService.GetCustomerById(customer.IdCustomer);
                if (c == null) await customerService.InsertIntoDB(customer);
            }

            progressBarSaving.Visible = false;
            MessageBox.Show($"Saved successfully");
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
