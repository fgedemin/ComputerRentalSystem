using CRS.Core;
using System;
using System.Windows.Forms;

namespace CRS.Client.Forms
{
    public partial class ServiceForm : Form
    {
        private readonly ComputerRentalSystemEntities dbContext;

        public ServiceForm()
        {
            InitializeComponent();
        }

        public ServiceForm(ComputerRentalSystemEntities dbContext) : this()
        {
            this.dbContext = dbContext;

            ServiceTypeComboBox.DataSource = dbContext.GetServiceTypes();
            ServiceTypeComboBox.DisplayMember = "Description";
            ServiceTypeComboBox.ValueMember = "ServiceTypeID";
        }

        private void PayOnClick(object sender, EventArgs e)
        {
            try
            {
                int pageCount = 0;
                decimal costPerPage = 0;

                if (int.TryParse(PageCountTextBox.Text, out int pc))
                {
                    pageCount = pc;
                }
                else
                {
                    throw new Exception("Page Count is not an Integer!");
                }

                if (decimal.TryParse(CostPerPageTextBox.Text, out decimal cpp))
                {
                    costPerPage = cpp;
                }
                else
                {
                    throw new Exception("Cost per Page is not a decimal!");
                }

                dbContext.AddService((int)ServiceTypeComboBox.SelectedValue, pageCount, costPerPage);
                dbContext.SaveChanges();

                MessageBox.Show("Transaction Successful.");
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occured!\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateTextOnClick(object sender, EventArgs e)
        {
            try
            {
                int pageCount = int.Parse(PageCountTextBox.Text);
                decimal costPerPage = decimal.Parse(CostPerPageTextBox.Text);
                TotalCostLabel.Text = (pageCount * costPerPage).ToString("C2");
            }
            catch
            {
                TotalCostLabel.Text = "Enter a Valid Number on the Fields!";
            }
        }
    }
}
