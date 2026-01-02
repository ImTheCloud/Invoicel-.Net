namespace Invoicel.Views
{
    public partial class DataScreen : Form
    {
        private const string FILE_FILTER = "Excel CSV Files|*.xls;*.xlsx;*.xlsm;*.csv"; // Filtering wich file to be able to select
        private const int FILES_SELECTION = 2;
        private string dateChoosed = "";
        private string[] pathFilesChoosed = new string[FILES_SELECTION];
        private string[] filesNameChoosed = new string[FILES_SELECTION];
        private static DataScreen? _instance;

        public static DataScreen Instance
        {
            get
            {
                if (_instance == null || _instance.IsDisposed)
                {
                    _instance = new DataScreen();
                }
                return _instance;
            }
        }


        private DataScreen()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }


        private void DataScreen_Load_1(object sender, EventArgs e)
        {
            analyseBtn.Enabled = false;
            analyseBtn.BackColor = Color.Gray;

            fileNameOne.Text = "No File Imported";
            fileNameTwo.Text = "No File Imported";

            pathFilesChoosed = new string[FILES_SELECTION];
            filesNameChoosed = new string[FILES_SELECTION];

            datePicker.CustomFormat = "MM/yyyy";
            datePicker.Format = DateTimePickerFormat.Custom;
            datePicker.ShowUpDown = true;

            dateChoosed = datePicker.Value.Month + "-" + datePicker.Value.Year;

            datePicker.ValueChanged += (sender, e) =>
            {
                dateChoosed = datePicker.Value.Month + "-" + datePicker.Value.Year;
            };
        }


        /// <summary>
        /// This method open the explorer of file and user can be able to choose Excel or CSV files
        /// </summary>
        /// <param name="indexFile">To know if it is left or right to make labels of file'name accorded</param>
        private void openExplorer(int indexFile)
        {
            OpenFileDialog openFileDialog = new()
            {
                Multiselect = false,
                Title = "Browse Excel File",
                Filter = FILE_FILTER,
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                filesNameChoosed[indexFile] = openFileDialog.SafeFileName;
                pathFilesChoosed[indexFile] = openFileDialog.FileName;

                if (indexFile == 0) fileNameOne.Text = filesNameChoosed[indexFile];
                else fileNameTwo.Text = filesNameChoosed[indexFile];

                if (!string.IsNullOrEmpty(pathFilesChoosed[0]) && !string.IsNullOrEmpty(pathFilesChoosed[1]))
                {
                    analyseBtn.Enabled = true;
                    analyseBtn.BackColor = Color.FromArgb(255, 128, 0);
                }
                else
                {
                    analyseBtn.Enabled = false;
                    analyseBtn.BackColor = Color.Gray;
                }
            }
        }

        /// <summary>
        /// Handeling event on analyse button when clicked
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void analyseBtn_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(pathFilesChoosed[0]) && !string.IsNullOrEmpty(pathFilesChoosed[1]) && !string.IsNullOrEmpty(dateChoosed))
            {
                ComputingScreen cs = new(pathFilesChoosed, dateChoosed);
                cs.ShowDialog();
            }
            else
            {
                MessageBox.Show("First click on the 'Upload' button and select files.");
            }
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void uploadFirstButton_Click(object sender, EventArgs e)
        {
            openExplorer(0);
        }

        private void uploadSecondBtn_Click(object sender, EventArgs e)
        {
            openExplorer(1);
        }
    }
}
