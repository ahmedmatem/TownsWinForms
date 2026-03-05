using TownsWinForms.Data;
using TownsWinForms.Data.Models;

namespace TownsWinForms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ReloadTowns();
        }

        private List<Town> LoadTownsFromDb()
        {
            using (var context = new TownsDbContext())
            {
                return context.Towns.ToList();
            }
        }

        private void ReloadTowns()
        {
            var towns = LoadTownsFromDb();
            townBindingSource.DataSource = towns;
        }
    }
}
