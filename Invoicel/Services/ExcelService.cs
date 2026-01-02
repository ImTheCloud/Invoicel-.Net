using ExcelDataReader;
using Invoicel.Models;
using OfficeOpenXml;
using System.Data;
using System.Globalization;

namespace Invoicel.Services
{
    public class ExcelService
    {
        public static CustomerDBService customerService = new();

        /// <summary>
        /// This method extract data from an Excel or CSV file and fill a 2D array of objects
        /// </summary>
        /// <param name="path">It takes the path of the file</param>
        /// <param name="categoriesNameToShow">To have a correct header columns label, we give wich categories we want to see (check GlobalUsings.cs)</param>
        /// <returns>It returns the 2D array filled</returns>
        public static object[,] GetExcelTableValues(string path, List<string> categoriesNameToShow)
        {
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
            using var stream = File.Open(path, FileMode.Open, FileAccess.Read);
            using var reader = ExcelReaderFactory.CreateCsvReader(stream);

            try
            {
                int columnCount = reader.FieldCount;
                int rowCount = 0;
                List<int> colIndexToTake = new();

                // GET NUMBER OF ROWS
                while (reader.Read()) { rowCount++; }

                object[,] values = new object[rowCount, categoriesNameToShow.Count];

                stream.Seek(0, SeekOrigin.Begin);
                reader.Reset();

                // GET INTERESTING COLUMNS INDEX
                while(reader.Read()) {
                    for (int col = 0; col < columnCount; col++)
                    {
                        string categorie = (string) reader.GetValue(col);
                        if(categoriesNameToShow.Contains(categorie)) colIndexToTake.Add(col);
                    }
                    break;
                }

                stream.Seek(0, SeekOrigin.Begin);
                reader.Reset();

                // GET VALUES AND PASS THE FIRST ROW CONTAINING HEADERS
                int currentRow = 0;
                int currentCol = 0;
                reader.Read();
                while (reader.Read())
                {
                    colIndexToTake.ForEach(col =>
                    {
                        object value = reader.GetValue(col);
                        values[currentRow, currentCol] = value;
                        currentCol++;
                    });

                    currentRow++;
                    currentCol = 0;
                }

                reader.Close();
                stream.Close();

                return values;
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
                return null;
            }
        }

        /// <summary>
        /// This method creates adn writes into an Excel file data given in parameters
        /// </summary>
        /// <param name="data">Data to write</param>
        /// <param name="workSheetName">The name of the Excel WorkSheet</param>
        /// <param name="fileName">The name of the file created</param>
        public static async void WriteExcelFile(List<Invoice> data, string workSheetName,string fileName)
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            DataTable dataTable = new();

            // Getting all customers to know their margin ect...
            await customerService.SelectAllCustomers();
            List<Customer> customersList = GlobalUsings.CustomerDataSet.Tables["Customers"]
                .AsEnumerable()
                .Select(c => new Customer()
                {
                    IdCustomer = c.Field<string>("IdCustomer"),
                    NameCustomer = c.Field<string>("NameCustomer"),
                    FocusCode = c.Field<string>("FocusCode"),
                    Margin = c.Field<decimal>("Margin")
                }).ToList();

            // Columns
            dataTable.Columns.Add("Customer", typeof(string));
            dataTable.Columns.Add("Focus", typeof(string));
            dataTable.Columns.Add("Purchase VAT", typeof(decimal));
            dataTable.Columns.Add("Rebilling VAT Excl.", typeof(string));
            dataTable.Columns.Add("Margin", typeof(string));

            foreach (Invoice invoice in data)
            {
                decimal purchaseTVA = invoice.UnitPrice * invoice.Quantity;
                Customer? customerConcerned = customersList.Find(c => c.IdCustomer == invoice.IdCustomer);

                // Inserting rows
                dataTable.Rows.Add
                (
                    invoice.CustomerName,
                    customerConcerned?.FocusCode,
                    purchaseTVA/100,
                    string.Format("{0:F2}€", purchaseTVA / ((100 - customerConcerned?.Margin) / 100) / 100), //((purchaseTVA * margin / 100) + purchaseTVA).ToString(),
                    customerConcerned?.Margin+"%"
                );
            }

            // The user choose the destination of the file
            FolderBrowserDialog browserDialog = new()
            {
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                ShowNewFolderButton = true,
                AutoUpgradeEnabled = true,
            };

            if(browserDialog.ShowDialog() == DialogResult.OK)
            {
                using(var package = new ExcelPackage(new FileInfo(Path.Combine(browserDialog.SelectedPath, $"{fileName}.xlsx"))))
                {
                    var worksheet = package.Workbook.Worksheets.Add(workSheetName);
                    worksheet.Cells["A1"].LoadFromDataTable(dataTable, true);
                    worksheet.Cells.AutoFitColumns();

                    // Customers yellow background
                    using(var customerRange = worksheet.Cells[$"A2:A{2 + dataTable.Rows.Count - 1}"])
                    {
                        var fill = customerRange.Style.Fill;
                        fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#ffff55"));
                    }

                    // header column background
                    using(var headerRange = worksheet.Cells[$"A1:{Convert.ToChar('A' + dataTable.Columns.Count - 1)}1"])
                    {
                        var fill = headerRange.Style.Fill;
                        fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#e2e8f7"));
                        headerRange.Style.Font.Bold = true;
                    }

                    // Purchase VAT background
                    using (var purchaseRange = worksheet.Cells[$"C2:C{2 + dataTable.Rows.Count - 1}"])
                    {
                        var fill = purchaseRange.Style.Fill;
                        fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        fill.BackgroundColor.SetColor(ColorTranslator.FromHtml("#404040"));
                        purchaseRange.Style.Font.Color.SetColor(Color.Red);
                    }

                    // Border table cells
                    for(int row = 1; row <= worksheet.Dimension.Rows; row++)
                    {
                        for(int col = 1; col <= worksheet.Dimension.Columns; col++)
                        {
                            using(var cell = worksheet.Cells[row,col])
                            {
                                var border = cell.Style.Border;
                                border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                border.Left.Color.SetColor(Color.Black);

                                border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                border.Right.Color.SetColor(Color.Black);

                                border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                border.Top.Color.SetColor(Color.Black);

                                border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                                border.Bottom.Color.SetColor(Color.Black);
                            }
                        }
                    }

                    package.Save();
                    MessageBox.Show($"File {fileName} created successfuly");
                }     
            }
        }
    }
}
    