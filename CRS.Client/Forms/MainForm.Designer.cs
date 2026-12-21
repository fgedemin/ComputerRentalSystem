namespace CRS.Client.Forms
{
    partial class MainForm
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.RenterComboBox = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.ElapsedTimeLabel = new System.Windows.Forms.Label();
            this.TimeOutButton = new System.Windows.Forms.Button();
            this.TimeInButton = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.ComputerTextBox = new System.Windows.Forms.Label();
            this.StartTimeLabel = new System.Windows.Forms.Label();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.NewTransactionButton = new System.Windows.Forms.Button();
            this.ServiceButton = new System.Windows.Forms.Button();
            this.ComputerButton = new System.Windows.Forms.Button();
            this.TransactionHistoryButton = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeColumns = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridView1.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dataGridView1.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.ScrollBar;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.ScrollBar;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeight = 40;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.ControlLight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.GridColor = System.Drawing.Color.DimGray;
            this.dataGridView1.Location = new System.Drawing.Point(11, 11);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(0);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.tableLayoutPanel1.SetRowSpan(this.dataGridView1, 2);
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(457, 539);
            this.dataGridView1.TabIndex = 2;
            this.dataGridView1.TabStop = false;
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.ViewCurrentTransactionOnClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.tableLayoutPanel2.SetColumnSpan(this.label1, 2);
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(292, 17);
            this.label1.TabIndex = 11;
            this.label1.Text = "Computer";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.tableLayoutPanel2.SetColumnSpan(this.label2, 2);
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Location = new System.Drawing.Point(3, 48);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(292, 17);
            this.label2.TabIndex = 12;
            this.label2.Text = "Renter";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // RenterComboBox
            // 
            this.RenterComboBox.BackColor = System.Drawing.SystemColors.Menu;
            this.tableLayoutPanel2.SetColumnSpan(this.RenterComboBox, 2);
            this.RenterComboBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RenterComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.RenterComboBox.FormattingEnabled = true;
            this.RenterComboBox.Location = new System.Drawing.Point(3, 68);
            this.RenterComboBox.Name = "RenterComboBox";
            this.RenterComboBox.Size = new System.Drawing.Size(292, 25);
            this.RenterComboBox.TabIndex = 13;
            this.RenterComboBox.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Location = new System.Drawing.Point(3, 92);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(143, 31);
            this.label3.TabIndex = 14;
            this.label3.Text = "Start Time";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 304F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.dataGridView1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel3, 1, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(10);
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 244F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(784, 561);
            this.tableLayoutPanel1.TabIndex = 10;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.ElapsedTimeLabel, 1, 5);
            this.tableLayoutPanel2.Controls.Add(this.TimeOutButton, 1, 8);
            this.tableLayoutPanel2.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.TimeInButton, 0, 8);
            this.tableLayoutPanel2.Controls.Add(this.label2, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.RenterComboBox, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.label3, 0, 4);
            this.tableLayoutPanel2.Controls.Add(this.label5, 0, 5);
            this.tableLayoutPanel2.Controls.Add(this.ComputerTextBox, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.StartTimeLabel, 1, 4);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Enabled = false;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(472, 14);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 9;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(298, 288);
            this.tableLayoutPanel2.TabIndex = 11;
            // 
            // ElapsedTimeLabel
            // 
            this.ElapsedTimeLabel.AutoSize = true;
            this.ElapsedTimeLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ElapsedTimeLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ElapsedTimeLabel.Location = new System.Drawing.Point(152, 126);
            this.ElapsedTimeLabel.Margin = new System.Windows.Forms.Padding(3);
            this.ElapsedTimeLabel.Name = "ElapsedTimeLabel";
            this.ElapsedTimeLabel.Padding = new System.Windows.Forms.Padding(3);
            this.ElapsedTimeLabel.Size = new System.Drawing.Size(143, 25);
            this.ElapsedTimeLabel.TabIndex = 24;
            this.ElapsedTimeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // TimeOutButton
            // 
            this.TimeOutButton.BackColor = System.Drawing.Color.Transparent;
            this.TimeOutButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TimeOutButton.FlatAppearance.BorderSize = 0;
            this.TimeOutButton.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.ScrollBar;
            this.TimeOutButton.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.ControlLight;
            this.TimeOutButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TimeOutButton.Image = global::CRS.Client.Properties.Resources.time_delete32;
            this.TimeOutButton.Location = new System.Drawing.Point(152, 167);
            this.TimeOutButton.Name = "TimeOutButton";
            this.TimeOutButton.Size = new System.Drawing.Size(143, 118);
            this.TimeOutButton.TabIndex = 21;
            this.TimeOutButton.TabStop = false;
            this.TimeOutButton.Text = "Time Out";
            this.TimeOutButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.TimeOutButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.TimeOutButton.UseVisualStyleBackColor = false;
            this.TimeOutButton.Click += new System.EventHandler(this.TimeOutOnClick);
            // 
            // TimeInButton
            // 
            this.TimeInButton.BackColor = System.Drawing.Color.Transparent;
            this.TimeInButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TimeInButton.FlatAppearance.BorderSize = 0;
            this.TimeInButton.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.ScrollBar;
            this.TimeInButton.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.ControlLight;
            this.TimeInButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TimeInButton.Image = global::CRS.Client.Properties.Resources.time_add32;
            this.TimeInButton.Location = new System.Drawing.Point(3, 167);
            this.TimeInButton.Name = "TimeInButton";
            this.TimeInButton.Size = new System.Drawing.Size(143, 118);
            this.TimeInButton.TabIndex = 20;
            this.TimeInButton.TabStop = false;
            this.TimeInButton.Text = "Time In";
            this.TimeInButton.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.TimeInButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.TimeInButton.UseVisualStyleBackColor = false;
            this.TimeInButton.Click += new System.EventHandler(this.TimeInOnClick);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Location = new System.Drawing.Point(3, 123);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(143, 31);
            this.label5.TabIndex = 19;
            this.label5.Text = "Elapsed Time";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ComputerTextBox
            // 
            this.ComputerTextBox.AutoSize = true;
            this.ComputerTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tableLayoutPanel2.SetColumnSpan(this.ComputerTextBox, 2);
            this.ComputerTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ComputerTextBox.Location = new System.Drawing.Point(3, 20);
            this.ComputerTextBox.Margin = new System.Windows.Forms.Padding(3);
            this.ComputerTextBox.Name = "ComputerTextBox";
            this.ComputerTextBox.Padding = new System.Windows.Forms.Padding(3);
            this.ComputerTextBox.Size = new System.Drawing.Size(292, 25);
            this.ComputerTextBox.TabIndex = 22;
            // 
            // StartTimeLabel
            // 
            this.StartTimeLabel.AutoSize = true;
            this.StartTimeLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.StartTimeLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.StartTimeLabel.Location = new System.Drawing.Point(152, 95);
            this.StartTimeLabel.Margin = new System.Windows.Forms.Padding(3);
            this.StartTimeLabel.Name = "StartTimeLabel";
            this.StartTimeLabel.Padding = new System.Windows.Forms.Padding(3);
            this.StartTimeLabel.Size = new System.Drawing.Size(143, 25);
            this.StartTimeLabel.TabIndex = 23;
            this.StartTimeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.NewTransactionButton, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.ServiceButton, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.ComputerButton, 0, 4);
            this.tableLayoutPanel3.Controls.Add(this.TransactionHistoryButton, 1, 4);
            this.tableLayoutPanel3.Controls.Add(this.label4, 0, 1);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(472, 309);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 5;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 2F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(298, 238);
            this.tableLayoutPanel3.TabIndex = 12;
            // 
            // NewTransactionButton
            // 
            this.tableLayoutPanel3.SetColumnSpan(this.NewTransactionButton, 2);
            this.NewTransactionButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NewTransactionButton.FlatAppearance.BorderSize = 0;
            this.NewTransactionButton.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.ScrollBar;
            this.NewTransactionButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.NewTransactionButton.Image = global::CRS.Client.Properties.Resources.report_add32;
            this.NewTransactionButton.Location = new System.Drawing.Point(3, 4);
            this.NewTransactionButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.NewTransactionButton.Name = "NewTransactionButton";
            this.NewTransactionButton.Size = new System.Drawing.Size(292, 40);
            this.NewTransactionButton.TabIndex = 10;
            this.NewTransactionButton.TabStop = false;
            this.NewTransactionButton.Text = "New Transaction";
            this.NewTransactionButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.NewTransactionButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.NewTransactionButton.UseVisualStyleBackColor = true;
            this.NewTransactionButton.Click += new System.EventHandler(this.NewTransactionOnClick);
            // 
            // ServiceButton
            // 
            this.tableLayoutPanel3.SetColumnSpan(this.ServiceButton, 2);
            this.ServiceButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ServiceButton.FlatAppearance.BorderSize = 0;
            this.ServiceButton.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.ScrollBar;
            this.ServiceButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ServiceButton.Image = global::CRS.Client.Properties.Resources.printer_add32;
            this.ServiceButton.Location = new System.Drawing.Point(3, 54);
            this.ServiceButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ServiceButton.Name = "ServiceButton";
            this.ServiceButton.Size = new System.Drawing.Size(292, 40);
            this.ServiceButton.TabIndex = 11;
            this.ServiceButton.TabStop = false;
            this.ServiceButton.Text = "Printing Services";
            this.ServiceButton.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ServiceButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ServiceButton.UseVisualStyleBackColor = true;
            this.ServiceButton.Click += new System.EventHandler(this.ViewServicesOnClick);
            // 
            // ComputerButton
            // 
            this.ComputerButton.BackColor = System.Drawing.Color.Transparent;
            this.ComputerButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ComputerButton.FlatAppearance.BorderSize = 0;
            this.ComputerButton.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.ScrollBar;
            this.ComputerButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ComputerButton.Image = global::CRS.Client.Properties.Resources.computer32;
            this.ComputerButton.Location = new System.Drawing.Point(3, 164);
            this.ComputerButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ComputerButton.Name = "ComputerButton";
            this.ComputerButton.Size = new System.Drawing.Size(143, 70);
            this.ComputerButton.TabIndex = 3;
            this.ComputerButton.TabStop = false;
            this.ComputerButton.Text = "Computers";
            this.ComputerButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.ComputerButton.UseVisualStyleBackColor = false;
            this.ComputerButton.Click += new System.EventHandler(this.ViewComputersOnClick);
            // 
            // TransactionHistoryButton
            // 
            this.TransactionHistoryButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TransactionHistoryButton.FlatAppearance.BorderSize = 0;
            this.TransactionHistoryButton.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.ScrollBar;
            this.TransactionHistoryButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.TransactionHistoryButton.Image = global::CRS.Client.Properties.Resources.report_stack32;
            this.TransactionHistoryButton.Location = new System.Drawing.Point(152, 164);
            this.TransactionHistoryButton.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.TransactionHistoryButton.Name = "TransactionHistoryButton";
            this.TransactionHistoryButton.Size = new System.Drawing.Size(143, 70);
            this.TransactionHistoryButton.TabIndex = 6;
            this.TransactionHistoryButton.TabStop = false;
            this.TransactionHistoryButton.Text = "Transactions";
            this.TransactionHistoryButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.TransactionHistoryButton.UseVisualStyleBackColor = true;
            this.TransactionHistoryButton.Click += new System.EventHandler(this.ViewTransactionHistoryOnClick);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.ControlLight;
            this.tableLayoutPanel3.SetColumnSpan(this.label4, 2);
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Location = new System.Drawing.Point(12, 48);
            this.label4.Margin = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(274, 2);
            this.label4.TabIndex = 12;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Tick += new System.EventHandler(this.OnTick);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Computer Rental System";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button ComputerButton;
        private System.Windows.Forms.Button TransactionHistoryButton;
        private System.Windows.Forms.Button TimeOutButton;
        private System.Windows.Forms.Button TimeInButton;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox RenterComboBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label ComputerTextBox;
        private System.Windows.Forms.Label ElapsedTimeLabel;
        private System.Windows.Forms.Label StartTimeLabel;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Button ServiceButton;
        private System.Windows.Forms.Button NewTransactionButton;
        private System.Windows.Forms.Label label4;
    }
}

