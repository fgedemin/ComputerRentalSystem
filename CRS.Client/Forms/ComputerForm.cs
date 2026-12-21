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
    public partial class ComputerForm : Form
    {
        private readonly ComputerRentalSystemEntities dbContext;

        public ComputerForm()
        {
            InitializeComponent();
        }

        public ComputerForm(ComputerRentalSystemEntities dbContext) : this()
        {
            this.dbContext = dbContext;

            LoadComputers();
        }

        private void LoadComputers()
        {
            ComputerView.DataSource = dbContext.ComputerViews.AsNoTracking().ToList();
            
            ComputerView.Columns[0].Visible = false;

            ComputerView.Columns[1].HeaderText = "Computer Name";
            ComputerView.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;

            ComputerView.Columns[2].Visible = false;

            ComputerView.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        private void AddComputerOnClick(object sender, EventArgs e)
        {
            using(var frm = new AddEditComputerForm(dbContext, null))
            {
                if(frm.ShowDialog() == DialogResult.OK)
                {
                    LoadComputers();
                }
            }    
        }

        private void EditComputerOnClick(object sender, EventArgs e)
        {
            try
            {
                if (ComputerView.SelectedRows.Count <= 0)
                {
                    throw new Exception("No Computers were selected!");
                }

                var computer = ComputerView.CurrentRow.DataBoundItem as ComputerView;

                using (var frm = new AddEditComputerForm(dbContext, computer))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        LoadComputers();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An Error Occured!\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteOnClick(object sender, EventArgs e)
        {
            try
            {
                if (ComputerView.SelectedRows.Count <= 0)
                {
                    throw new Exception("No Computers were selected!");
                }

                if (MessageBox.Show("Are you sure you want to delete the selected Computer?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    var computerID = (ComputerView.CurrentRow.DataBoundItem as ComputerView).ComputerID;

                    dbContext.DeleteComputer(computerID);
                    dbContext.SaveChanges();

                    LoadComputers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An Error Occured!\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
