using CRS.Core;
using System;
using System.Linq;
using System.Windows.Forms;

namespace CRS.Client.Forms
{
    public partial class MainForm : Form
    {
        private readonly ComputerRentalSystemEntities dbContext;
        
        public MainForm()
        {
            InitializeComponent();
        }

        public MainForm(ComputerRentalSystemEntities dbContext) : this()
        {
            this.dbContext = dbContext;
            
            LoadDataSelectors();
            LoadDataGrid();
        }

        private void ViewComputersOnClick(object sender, EventArgs e)
        {
            ShowFormDialog(new ComputerForm(dbContext));
        }

        private void ViewServicesOnClick(object sender, EventArgs e)
        {
            ShowFormDialog(new ServiceForm(dbContext));
        }

        private void ViewTransactionHistoryOnClick(object sender, EventArgs e)
        {
            ShowFormDialog(new TransactionHistoryForm(dbContext));
        }

        private void NewTransactionOnClick(object sender, EventArgs e)
        {
            tableLayoutPanel2.Enabled = true;


            if (!(dataGridView1.CurrentRow?.DataBoundItem is ComputerView result))
            {
                return;
            }

            ComputerTextBox.Text = result.ComputerName;
            ComputerTextBox.Tag = result.ComputerID;

            tableLayoutPanel2.Enabled = true;
            RenterComboBox.SelectedIndex = 0;
            NewTransactionButton.Enabled = false;
        }

        private void ViewCurrentTransactionOnClick(object sender, EventArgs e)
        {
            var computer = (sender as DataGridView).CurrentRow?.DataBoundItem as ComputerView;

            var result = dbContext.LoadCurrentTransaction(computer.ComputerID).FirstOrDefault();

            if (result == null)
            {
                tableLayoutPanel2.Enabled = false;
                ComputerTextBox.Text = string.Empty;
                StartTimeLabel.Text = string.Empty;
                ElapsedTimeLabel.Text = string.Empty;
                TimeInButton.Enabled = true;
                TimeOutButton.Enabled = false;
                RenterComboBox.Enabled = true;
                NewTransactionButton.Enabled = computer.IsAvailable;
            }
            else
            {
                ComputerTextBox.Text = computer.ComputerName;
                ComputerTextBox.Tag = computer.ComputerID;

                tableLayoutPanel2.Enabled = true;
                RenterComboBox.SelectedIndex = result.RenterID - 1;

                TimeInButton.Enabled = false;
                TimeOutButton.Enabled = true;
                StartTimeLabel.Text = result.StartTime.ToString();
                RenterComboBox.Enabled = false;
                NewTransactionButton.Enabled = false;
            }


        }

        

        private void OnTick(object sender, EventArgs e)
        {
            try
            {
                var computer = dataGridView1.CurrentRow.DataBoundItem as ComputerView;

                var result = dbContext.LoadCurrentTransaction(computer.ComputerID).FirstOrDefault();

                if (result != null)
                {
                    ElapsedTimeLabel.Text = ToTime(DateTime.Now - result.StartTime);
                }
            }
            catch
            {
                ElapsedTimeLabel.Text = string.Empty;
            }
        }

        private void TimeInOnClick(object sender, EventArgs e)
        {
            try
            {
                TimeInButton.Enabled = false;
                TimeOutButton.Enabled = true;

                dbContext.AddTransaction(RenterComboBox.SelectedValue as int?, ComputerTextBox.Tag as int?, DateTime.Now, null);
                dbContext.DisableComputer(ComputerTextBox.Tag as int?);
                dbContext.SaveChanges();

                LoadDataGrid();
                TimeInButton.Enabled = false;
                TimeOutButton.Enabled = true;
                RenterComboBox.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void TimeOutOnClick(object sender, EventArgs e)
        {
            try
            {
                TimeInButton.Enabled = true;
                TimeOutButton.Enabled = false;

                var computer = dataGridView1.CurrentRow.DataBoundItem as ComputerView;

                var result = dbContext.LoadCurrentTransaction(computer.ComputerID).FirstOrDefault();

                dbContext.EditTransaction(result.TransactionID, DateTime.Now, null);
                dbContext.EnableComputer(result.ComputerID);
                dbContext.SaveChanges();

                ShowFormDialog(new ViewTransactionDetails(dbContext, result.TransactionID));
                LoadDataGrid();
                TimeInButton.Enabled = true;
                TimeOutButton.Enabled = false;
                RenterComboBox.Enabled = true;
                tableLayoutPanel2.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
