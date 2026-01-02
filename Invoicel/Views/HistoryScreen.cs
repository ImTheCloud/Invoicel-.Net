using Invoicel.Models;
using Invoicel.Services;
using System.Data;

namespace Invoicel.Views
{
    public partial class HistoryScreen : Form
    {
        private InvoiceDBService invoiceService = new();
        private BillingDBService BillingDBService = new();
        private CustomerDBService customerService = new();
        private static HistoryScreen? _instance;
        private string customerChoosed = "";
        private string dateChoosed = "";
        private bool allInvoices = true;
        private List<string> customers = new();
        private List<Customer> listOfCustomersInDatabase = new();
        private List<Invoice> listOfInvoicesInDatabase = new();
        private List<Billing> listOfBillingsInDatabase = new();
        private List<Invoice> filteredInvoices = new();
        private List<Invoice> invoiceExport = new();

        public static HistoryScreen Instance
        {
            get
            {
                if (_instance == null || _instance.IsDisposed)
                {
                    _instance = new HistoryScreen();
                }
                return _instance;
            }
        }

        private HistoryScreen()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        private async void HistoryScreen_Load(object sender, EventArgs e)
        {
            await invoiceService.SelectAllInvoices();
            listOfInvoicesInDatabase = GlobalUsings.InvoiceDataSet.Tables["Invoices"]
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
                    InvoiceDate = invoice.Field<string>("InvoiceDate"),
                }).ToList();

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

            await BillingDBService.SelectAllBillings();
            listOfBillingsInDatabase = GlobalUsings.BillingDataSet.Tables["Billings"]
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

            customers.Add("");
            listOfCustomersInDatabase.ForEach(c => customers.Add(c.NameCustomer));
            customerChoosed = customers[0];

            reportBtn.Enabled = true;
            reportBtn.BackColor = Color.FromArgb(255, 128, 0);

            UpdateGridWithArray(dataGrid, listOfInvoicesInDatabase);
            dataGrid.AllowUserToAddRows = false;

            invoiceExport.Clear();
            listOfInvoicesInDatabase.ForEach(invoice =>
            {
                Invoice? tmp = invoiceExport.Find(i => i.IdCustomer == invoice.IdCustomer);
                if (tmp == null) invoiceExport.Add(invoice);
            });

            customersDropDown.DataSource = customers;

            HashSet<string> dateFiltering = new() { "" };
            listOfInvoicesInDatabase.ForEach(billing => dateFiltering.Add(billing.InvoiceDate));

            dateFilterDropdown.Items.AddRange(dateFiltering.ToArray());

            dateChoosed = dateFiltering.ElementAt(0);

            //Making the width of the dropdown bigger to see all items based on the most long string in the list
            dateFilterDropdown.DropDownWidth += dateFiltering.OrderByDescending(s => s.Length).FirstOrDefault().Length;
            customersDropDown.DropDownWidth += customers.OrderByDescending(s => s.Length).FirstOrDefault().Length;

            dateFilterDropdown.SelectedItem = dateFilterDropdown.Items[0];
            customersDropDown.SelectedItem = customersDropDown.Items[0];


            // Calling the function OnDropDownChanged when event is triggerd on selecting item in dropdown
            dateFilterDropdown.SelectionChangeCommitted += (sender, e) => OnDropDownChanged();
            customersDropDown.SelectionChangeCommitted += (sender, e) => OnDropDownChanged();
        }

        private void OnDropDownChanged()
        {
            customerChoosed = customersDropDown.SelectedItem.ToString();
            dateChoosed = dateFilterDropdown.SelectedItem.ToString();

            if (!string.IsNullOrEmpty(customerChoosed) && !string.IsNullOrEmpty(dateChoosed))
            {
                // FILTERING BY CUSTOMER AND DATE
                allInvoices = false;
                invoiceExport.Clear();
                invoiceExport = listOfInvoicesInDatabase.FindAll(i => i.CustomerName.Equals(customerChoosed) && (i.InvoiceDate).Equals(dateChoosed));
                UpdateGridWithArray(dataGrid, invoiceExport);
            }
            else if (!string.IsNullOrEmpty(customerChoosed) && string.IsNullOrEmpty(dateChoosed))
            {
                // FILTERING BY CUSTOMER ONLY
                allInvoices = false;
                invoiceExport.Clear();
                invoiceExport = listOfInvoicesInDatabase.FindAll(i => i.CustomerName.Equals(customerChoosed));
                UpdateGridWithArray(dataGrid, invoiceExport);
            }
            else if (string.IsNullOrEmpty(customerChoosed) && !string.IsNullOrEmpty(dateChoosed))
            {
                // FILTERING BY DATE ONLY
                allInvoices = false;
                invoiceExport.Clear();
                invoiceExport = listOfInvoicesInDatabase.FindAll(i => (i.InvoiceDate).Equals(dateChoosed));
                UpdateGridWithArray(dataGrid, invoiceExport);
            }
            else
            {
                // NONE FILTERING
                allInvoices = true;
                invoiceExport.Clear();
                invoiceExport = listOfInvoicesInDatabase;
                UpdateGridWithArray(dataGrid, invoiceExport);
            }

            if (invoiceExport.Count > 0)
            {
                reportBtn.Enabled = true;
                reportBtn.BackColor = Color.Orange;
            }
            else
            {
                reportBtn.Enabled = false;
                reportBtn.BackColor = Color.Gray;
            }
        }

        private void backbtn_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void InitializeGridView(List<Invoice> list)
        {
            DataTable dataTable = new();

            int rowCount = list.Count;
            int colCount = GlobalUsings.InvoiceCategories.Count;

            for (int row = 0; row < rowCount; row++) dataTable.Rows.Add();
            for (int col = 0; col < colCount; col++) dataTable.Columns.Add();

            dataGrid.DataSource = dataTable;

            for (int col = 0; col < colCount; col++)
            {
                dataGrid.Columns[col].Width = (dataGrid.Width / colCount);
                dataGrid.Columns[col].HeaderText = GlobalUsings.InvoiceCategories[col];
            }

            for (int row = 0; row < rowCount; row++) dataGrid.Rows[row].Height = 20;
            dataGrid.RowHeadersVisible = false;
        }

        private void UpdateGridWithArray(DataGridView grid, List<Invoice> data)
        {
            InitializeGridView(data);

            for (int row = 0; row < grid.RowCount - 1; row++)
            {
                Invoice invoice = data[row];
                grid.Rows[row].Cells[0].Value = invoice.IdCustomer;
                grid.Rows[row].Cells[1].Value = invoice.CustomerName;
                grid.Rows[row].Cells[2].Value = invoice.InvoiceNumber;
                grid.Rows[row].Cells[3].Value = invoice.SkuName;
                grid.Rows[row].Cells[4].Value = (invoice.UnitPrice) / 100;
                grid.Rows[row].Cells[5].Value = invoice.Quantity;
                grid.Rows[row].Cells[6].Value = (invoice.SubTotal) / 100;
                grid.Rows[row].Cells[7].Value = invoice.Currency;
                grid.Rows[row].Cells[8].Value = invoice.InvoiceDate;
            }
            AdjustColumnWidths(grid);
        }

        private void AdjustColumnWidths(DataGridView grid)
        {
            for (int col = 0; col < grid.ColumnCount; col++)
            {
                grid.Columns[col].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                int preferredWidth = grid.Columns[col].GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCells, true);
                grid.Columns[col].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                grid.Columns[col].Width = preferredWidth;
            }
        }

        private void reportBtn_Click(object sender, EventArgs e)
        {
            if (allInvoices)
            {
                foreach (Invoice invoice in invoiceExport)
                {
                    // This code is gonna check if the user is already in the data which will be written to the excel to not have duplicate in the end
                    Invoice tmp = filteredInvoices.Find(i => i.IdCustomer == invoice.IdCustomer);
                    Billing btmp = listOfBillingsInDatabase.Find(b => b.IdCustomer == invoice.IdCustomer);
                    if (tmp is not null && btmp is not null)
                    {
                        tmp.Quantity += invoice.Quantity;
                        tmp.SubTotal += invoice.SubTotal;

                        tmp.Quantity += btmp.Quantity;
                        tmp.SubTotal += btmp.SubTotal;
                    }
                    else filteredInvoices.Add(invoice);
                }

                invoiceExport = filteredInvoices;
            }

            ExcelService.WriteExcelFile(invoiceExport, "Client Detail View", $"B&D-{(!string.IsNullOrEmpty(customerChoosed) ? customerChoosed : "All")}-Report-{DateTime.Now:ddMMyy}");
        }
    }
}
