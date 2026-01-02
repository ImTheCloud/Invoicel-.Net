using Invoicel.Models;
using Invoicel.Services;

namespace Invoicel.Views.Popup
{
    public partial class CustomerUpdatePopUp : Form
    {
        public Customer customer;
        private CustomerDBService customerDBService = new();

        public CustomerUpdatePopUp(Customer customer)
        {
            InitializeComponent();
            this.customer = customer;
        }

        private void CustomerUpdatePopUp_Load(object sender, EventArgs e)
        {
            customerNameLabel.Text = customer.NameCustomer;
            focusCodeInput.Text = customer.FocusCode;

            focusCodeInput.TextChanged += (sender, args) =>
            {
                customer.FocusCode = focusCodeInput.Text;
            };

            marginInput.Minimum = 0;
            marginInput.Maximum = 100;
            marginInput.DecimalPlaces = 2;

            // Handle the modification of the margin input
            marginInput.ValueChanged += (sender, args) =>
            {
                customer.Margin = marginInput.Value;
            };

            marginInput.Value = customer.Margin;
        }

        private async void updateButton_Click(object sender, EventArgs e)
        {
            await customerDBService.UpdateIntoDB(customer);
            this.DialogResult = DialogResult.OK;
            Close();
        }
    }
}
