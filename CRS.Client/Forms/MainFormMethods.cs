using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRS.Client.Forms
{
    public partial class MainForm
    {
        private void ShowFormDialog<T>(T form) where T : Form, new()
        {
            form.ShowDialog();
            LoadDataGrid();

            form.Dispose();
        }

        private void LoadDataGrid()
        {
            dataGridView1.DataSource = dbContext.ComputerViews.ToList();

            dataGridView1.Columns[0].HeaderText = string.Empty;
            dataGridView1.Columns[0].Width = 60;

            dataGridView1.Columns[1].HeaderText = "Computer Name";
            dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;

            dataGridView1.Columns[2].HeaderText = "Is Available";
            dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        private void LoadDataSelectors()
        {
            RenterComboBox.DataSource = dbContext.GetRenters();
            RenterComboBox.DisplayMember = "RenterType";
            RenterComboBox.ValueMember = "RenterID";
        }

        private string ToTime(TimeSpan time)
        {
            var hour = Math.Round(time.TotalHours);
            var mins = time.Minutes;
            var secs = time.Seconds;

            return $"{(hour.ToString().Length == 1 ? "0" + hour : hour.ToString())}:{(mins.ToString().Length == 1 ? "0" + mins : mins.ToString())}:{(secs.ToString().Length == 1 ? "0" + secs : secs.ToString())}";
        }
    }
}
