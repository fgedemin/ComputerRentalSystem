using CRS.Core;
using System;
using System.Windows.Forms;

namespace CRS.Client.Forms
{
    public partial class AddEditComputerForm : Form
    {
        private readonly ComputerRentalSystemEntities dbContext;
        private readonly ComputerView computer;

        public AddEditComputerForm()
        {
            InitializeComponent();
        }

        public AddEditComputerForm(ComputerRentalSystemEntities dbContext) : this()
        {
            this.dbContext = dbContext;
        }

        public AddEditComputerForm(ComputerRentalSystemEntities dbContext, ComputerView computer) : this(dbContext)
        {
            if(computer == null)
            {
                Text = "Add Computer";
                IsAvailableCheckBox.Visible = false;
                ComputerNameTextBox.Clear();
                RemarksTextBox.Clear();
            }
            else
            {
                this.computer = computer;

                Text = "Edit Computer";
                IsAvailableCheckBox.Visible = true;
                IsAvailableCheckBox.Checked = computer.IsAvailable;
                ComputerNameTextBox.Text = computer.ComputerName;
                RemarksTextBox.Text = computer.Remarks;
            }
            
        }

        private void OnClick(object sender, EventArgs e)
        {
            try
            {
                if(string.IsNullOrWhiteSpace(ComputerNameTextBox.Text))
                {
                    throw new Exception("Computer Name is Empty!");
                }

                if(computer == null)
                {
                    dbContext.AddComputer(ComputerNameTextBox.Text, true, RemarksTextBox.Text);
                    MessageBox.Show("Computer is now Added to the database.");
                }
                else
                {
                    dbContext.EditComputer(computer.ComputerID, ComputerNameTextBox.Text, IsAvailableCheckBox.Checked, RemarksTextBox.Text);
                    MessageBox.Show("Computer is now Updated to the database.");
                }

                dbContext.SaveChanges();
                DialogResult = DialogResult.OK;
            }
            catch(Exception ex)
            {
                MessageBox.Show("An Error Occured!\r\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
