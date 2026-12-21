namespace CRS.Client.Forms
{
    partial class AddEditComputerForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.ComputerNameTextBox = new System.Windows.Forms.TextBox();
            this.IsAvailableCheckBox = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.RemarksTextBox = new System.Windows.Forms.TextBox();
            this.AddEditButton = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(13, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(194, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Computer Name";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.ComputerNameTextBox, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.IsAvailableCheckBox, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.RemarksTextBox, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.AddEditButton, 0, 5);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(10);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(10);
            this.tableLayoutPanel1.RowCount = 6;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(220, 233);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // ComputerNameTextBox
            // 
            this.ComputerNameTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ComputerNameTextBox.Location = new System.Drawing.Point(13, 30);
            this.ComputerNameTextBox.Name = "ComputerNameTextBox";
            this.ComputerNameTextBox.Size = new System.Drawing.Size(194, 25);
            this.ComputerNameTextBox.TabIndex = 1;
            // 
            // IsAvailableCheckBox
            // 
            this.IsAvailableCheckBox.AutoSize = true;
            this.IsAvailableCheckBox.Checked = true;
            this.IsAvailableCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.IsAvailableCheckBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.IsAvailableCheckBox.Location = new System.Drawing.Point(13, 61);
            this.IsAvailableCheckBox.Name = "IsAvailableCheckBox";
            this.IsAvailableCheckBox.Size = new System.Drawing.Size(194, 21);
            this.IsAvailableCheckBox.TabIndex = 2;
            this.IsAvailableCheckBox.Text = "Is Available";
            this.IsAvailableCheckBox.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Location = new System.Drawing.Point(13, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(194, 17);
            this.label2.TabIndex = 3;
            this.label2.Text = "Remarks";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // RemarksTextBox
            // 
            this.RemarksTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RemarksTextBox.Location = new System.Drawing.Point(13, 105);
            this.RemarksTextBox.Multiline = true;
            this.RemarksTextBox.Name = "RemarksTextBox";
            this.RemarksTextBox.Size = new System.Drawing.Size(194, 60);
            this.RemarksTextBox.TabIndex = 3;
            // 
            // AddEditButton
            // 
            this.AddEditButton.BackColor = System.Drawing.SystemColors.Control;
            this.AddEditButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AddEditButton.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.AddEditButton.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.ScrollBar;
            this.AddEditButton.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.ControlLight;
            this.AddEditButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddEditButton.Location = new System.Drawing.Point(13, 178);
            this.AddEditButton.Margin = new System.Windows.Forms.Padding(3, 10, 3, 3);
            this.AddEditButton.Name = "AddEditButton";
            this.AddEditButton.Size = new System.Drawing.Size(194, 42);
            this.AddEditButton.TabIndex = 4;
            this.AddEditButton.Text = "Save";
            this.AddEditButton.UseVisualStyleBackColor = false;
            this.AddEditButton.Click += new System.EventHandler(this.OnClick);
            // 
            // AddEditComputerForm
            // 
            this.AcceptButton = this.AddEditButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(220, 233);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddEditComputerForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add New Computer";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TextBox ComputerNameTextBox;
        private System.Windows.Forms.CheckBox IsAvailableCheckBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox RemarksTextBox;
        private System.Windows.Forms.Button AddEditButton;
    }
}