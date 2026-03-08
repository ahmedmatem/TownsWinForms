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

        private void buttonStartAddTown_Click(object sender, EventArgs e)
        {
            var addTownForm = new FormAddTown();
            if (addTownForm.ShowDialog() == DialogResult.OK)
            {
                var townName = addTownForm.TownName;
                // Add the new town to the database
                AddTownInDb(townName);
                // Reload the towns to reflect the new addition
                ReloadTowns();
            }
        }

        private void AddTownInDb(string townName)
        {
            using (var context = new TownsDbContext())
            {
                Town newTown = new Town()
                {
                    Name = townName
                };
                context.Towns.Add(newTown);
                context.SaveChanges();
            }
        }

        private void buttonStartEditTown_Click(object sender, EventArgs e)
        {
            var selectedTown = (Town)townBindingSource.Current;
            var editTownForm = new FormEditTown(selectedTown.Name);
            if(editTownForm.ShowDialog() == DialogResult.OK)
            {
                var editTownName = editTownForm.Name;
                // Update the town in the database
            }
        }

        private void EditTown(Town town)
        {
            using (var context = new TownsDbContext())
            {

            }
        }
    }
}
