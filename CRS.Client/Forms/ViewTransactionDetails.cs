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
    public partial class ViewTransactionDetails : Form
    {
        private readonly ComputerRentalSystemEntities dbContext;

        public ViewTransactionDetails()
        {
            InitializeComponent();
        }

        public ViewTransactionDetails(ComputerRentalSystemEntities dbContext, int transactionID) : this()
        {
            this.dbContext = dbContext;

            var result = dbContext.ViewTransactionDetails(transactionID).First();

            ComputerNameTextBox.Text = result.Computer_Name;
            RenterTextBox.Text = result.Renter_Type;
            TimeStartedTextBox.Text = result.Start_Time.ToString();
            TimeEndedTextBox.Text = result.End_Time.ToString();
            ElapsedTimeTextBox.Text = ToTime(result.Elapsed_Time.Value);
            TotalCostTextBox.Text = result.Total_Cost?.ToString("C2");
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
