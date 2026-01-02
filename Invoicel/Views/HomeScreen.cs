using Invoicel.Services;
using Invoicel.Views;

namespace Invoicel
{
    public partial class Invoicel : Form
    {
        DataScreen dataScreen;
        HistoryScreen historyScreen;
        AnalyseScreen analyseScreen;


        public Invoicel()
        {
            //chargement de la page
            InitializeComponent();

            //agrandissement de la page ne full screen
            WindowState = FormWindowState.Maximized;

            //instance des pages pour naviguer
            dataScreen = DataScreen.Instance;
            historyScreen = HistoryScreen.Instance;
            analyseScreen = AnalyseScreen.Instance;

        }

        private void Invoicel_Load(object sender, EventArgs e)
        {

        }

        private void importBtn_Click(object sender, EventArgs e)
        {
            //affichage de la page dataScreen
            dataScreen.ShowDialog();
        }

        private void historyBtn_Click(object sender, EventArgs e)
        {
            //affichage de la page historyScreen
            historyScreen.ShowDialog();
        }

        private void analyseBtn_Click(object sender, EventArgs e)
        {
            //affichage de la page analyseScreen
            analyseScreen.ShowDialog();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
