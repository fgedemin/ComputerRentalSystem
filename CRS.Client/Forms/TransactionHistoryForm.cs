using CRS.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRS.Client.Forms
{
    public partial class TransactionHistoryForm : Form
    {
        public readonly ComputerRentalSystemEntities dbContext;

        public TransactionHistoryForm()
        {
            InitializeComponent();
        }

        public TransactionHistoryForm(ComputerRentalSystemEntities dbContext) : this()
        {
            this.dbContext = dbContext;
            DataViewComboBox.SelectedIndex = 0;
        }

        private void OnIndexChanged(object sender, EventArgs e)
        {
            LoadDataGrid();
        }

        private void FilterOnClick(object sender, EventArgs e)
        {
            LoadDataGrid(DatePicker.Value);
            ClearFilterButton.Enabled = true;
        }

        private void LoadDataGrid(DateTime? dateTime = null)
        {
            if (DataViewComboBox.SelectedIndex == 0)
            {
                dataGridView1.DataSource = dbContext.FilterTransaction(dateTime).ToList();

                dataGridView1.Columns[0].HeaderText = "Renter Type";
                dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;

                dataGridView1.Columns[1].HeaderText = "Computer Name";
                dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;

                dataGridView1.Columns[2].HeaderText = "Start Time";
                dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;

                dataGridView1.Columns[3].HeaderText = "End Time";
                dataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;

                dataGridView1.Columns[4].HeaderText = "Elapsed Time";
                dataGridView1.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
                dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                dataGridView1.Columns[5].HeaderText = "Total Cost";
                dataGridView1.Columns[5].SortMode = DataGridViewColumnSortMode.NotSortable;
                dataGridView1.Columns[5].DefaultCellStyle.Format = "C2";
                dataGridView1.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                dataGridView1.Columns[6].Visible = false;
            }

            if (DataViewComboBox.SelectedIndex == 1)
            {
                dataGridView1.DataSource = dbContext.FilterService(dateTime).ToList();

                dataGridView1.Columns[0].HeaderText = "Service Date";
                dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;

                dataGridView1.Columns[1].HeaderText = "Renter Type";
                dataGridView1.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;

                dataGridView1.Columns[2].HeaderText = "Page Count";
                dataGridView1.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;

                dataGridView1.Columns[3].HeaderText = "Cost per Page";
                dataGridView1.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
                dataGridView1.Columns[3].DefaultCellStyle.Format = "C2";
                dataGridView1.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                dataGridView1.Columns[4].HeaderText = "Total Cost";
                dataGridView1.Columns[4].SortMode = DataGridViewColumnSortMode.NotSortable;
                dataGridView1.Columns[4].DefaultCellStyle.Format = "C2";
                dataGridView1.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void ClearOnClick(object sender, EventArgs e)
        {
            LoadDataGrid();
            DatePicker.Value = DateTime.Now;
            ClearFilterButton.Enabled = false;
        }
    }
}
