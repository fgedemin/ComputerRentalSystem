namespace CRS.Client.Forms
{
    partial class ComputerForm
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.ComputerView = new System.Windows.Forms.DataGridView();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.AddComputerButton = new System.Windows.Forms.Button();
            this.DeleteComputerButton = new System.Windows.Forms.Button();
            this.EditComputerButton = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)(this.ComputerView)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // ComputerView
            // 
            this.ComputerView.AllowUserToAddRows = false;
            this.ComputerView.AllowUserToDeleteRows = false;
            this.ComputerView.AllowUserToOrderColumns = true;
            this.ComputerView.AllowUserToResizeColumns = false;
            this.ComputerView.AllowUserToResizeRows = false;
            this.ComputerView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.ComputerView.BackgroundColor = System.Drawing.Color.White;
            this.ComputerView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ComputerView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.ComputerView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.ScrollBar;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.ScrollBar;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ComputerView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.ComputerView.ColumnHeadersHeight = 40;
            this.ComputerView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.ControlLight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.ComputerView.DefaultCellStyle = dataGridViewCellStyle2;
            this.ComputerView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ComputerView.EnableHeadersVisualStyles = false;
            this.ComputerView.GridColor = System.Drawing.Color.Silver;
            this.ComputerView.Location = new System.Drawing.Point(11, 64);
            this.ComputerView.Margin = new System.Windows.Forms.Padding(0);
            this.ComputerView.MultiSelect = false;
            this.ComputerView.Name = "ComputerView";
            this.ComputerView.ReadOnly = true;
            this.ComputerView.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.ActiveCaption;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ComputerView.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.ComputerView.RowHeadersVisible = false;
            this.ComputerView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.ComputerView.Size = new System.Drawing.Size(568, 285);
            this.ComputerView.TabIndex = 0;
            this.ComputerView.TabStop = false;
            // 
            // AddComputerButton
            // 
            this.AddComputerButton.BackColor = System.Drawing.Color.Transparent;
            this.AddComputerButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AddComputerButton.FlatAppearance.BorderSize = 0;
            this.AddComputerButton.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.ScrollBar;
            this.AddComputerButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AddComputerButton.Image = global::CRS.Client.Properties.Resources.computer_add32;
            this.AddComputerButton.Location = new System.Drawing.Point(427, 3);
            this.AddComputerButton.Name = "AddComputerButton";
            this.AddComputerButton.Size = new System.Drawing.Size(40, 40);
            this.AddComputerButton.TabIndex = 2;
            this.AddComputerButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolTip1.SetToolTip(this.AddComputerButton, "Add New Computer");
            this.AddComputerButton.UseVisualStyleBackColor = false;
            this.AddComputerButton.Click += new System.EventHandler(this.AddComputerOnClick);
            // 
            // DeleteComputerButton
            // 
            this.DeleteComputerButton.BackColor = System.Drawing.Color.Transparent;
            this.DeleteComputerButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DeleteComputerButton.FlatAppearance.BorderSize = 0;
            this.DeleteComputerButton.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.ScrollBar;
            this.DeleteComputerButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.DeleteComputerButton.Image = global::CRS.Client.Properties.Resources.computer_delete32;
            this.DeleteComputerButton.Location = new System.Drawing.Point(519, 3);
            this.DeleteComputerButton.Name = "DeleteComputerButton";
            this.DeleteComputerButton.Size = new System.Drawing.Size(40, 40);
            this.DeleteComputerButton.TabIndex = 4;
            this.DeleteComputerButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolTip1.SetToolTip(this.DeleteComputerButton, "Delete Computer");
            this.DeleteComputerButton.UseVisualStyleBackColor = false;
            this.DeleteComputerButton.Click += new System.EventHandler(this.DeleteOnClick);
            // 
            // EditComputerButton
            // 
            this.EditComputerButton.BackColor = System.Drawing.Color.Transparent;
            this.EditComputerButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.EditComputerButton.FlatAppearance.BorderSize = 0;
            this.EditComputerButton.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.ScrollBar;
            this.EditComputerButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.EditComputerButton.Image = global::CRS.Client.Properties.Resources.computer_edit32;
            this.EditComputerButton.Location = new System.Drawing.Point(473, 3);
            this.EditComputerButton.Name = "EditComputerButton";
            this.EditComputerButton.Size = new System.Drawing.Size(40, 40);
            this.EditComputerButton.TabIndex = 3;
            this.EditComputerButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolTip1.SetToolTip(this.EditComputerButton, "Edit Computer");
            this.EditComputerButton.UseVisualStyleBackColor = false;
            this.EditComputerButton.Click += new System.EventHandler(this.EditComputerOnClick);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.ComputerView, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(10);
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(590, 360);
            this.tableLayoutPanel1.TabIndex = 5;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.AutoSize = true;
            this.tableLayoutPanel2.ColumnCount = 4;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.Controls.Add(this.AddComputerButton, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.DeleteComputerButton, 3, 0);
            this.tableLayoutPanel2.Controls.Add(this.EditComputerButton, 2, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(14, 14);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(562, 46);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // ComputerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(590, 360);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ComputerForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Computers";
            ((System.ComponentModel.ISupportInitialize)(this.ComputerView)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView ComputerView;
        private System.Windows.Forms.Button AddComputerButton;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Button EditComputerButton;
        private System.Windows.Forms.Button DeleteComputerButton;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
    }
}