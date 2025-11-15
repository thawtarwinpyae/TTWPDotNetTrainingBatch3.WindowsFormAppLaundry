namespace TTWPDotNetTrainingBatch3.WindowsFormAppLaundry
{
    partial class FrmOrder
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
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Text = "FrmOrder";

            dgvData = new DataGridView();
            label1 = new Label();
            label3 = new Label();
            txtCustomerId = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            label2 = new Label();
            txtWeight = new TextBox();
            label4 = new Label();
            cboService = new ComboBox();
            cboStatus = new ComboBox();
            colEdit = new DataGridViewButtonColumn();
            colDelete = new DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // dgvData
            // 
            dgvData.AllowUserToAddRows = false;
            dgvData.AllowUserToDeleteRows = false;
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Columns.AddRange(new DataGridViewColumn[] { colEdit, colDelete });
            dgvData.Dock = DockStyle.Bottom;
            dgvData.Location = new Point(0, 312);
            dgvData.Name = "dgvData";
            dgvData.ReadOnly = true;
            dgvData.RowHeadersWidth = 62;
            dgvData.Size = new Size(885, 225);
            dgvData.TabIndex = 0;
            dgvData.CellContentClick += dgvData_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(178, 47);
            label1.Name = "label1";
            label1.Size = new Size(112, 25);
            label1.TabIndex = 1;
            label1.Text = "Customer ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(178, 157);
            label3.Name = "label3";
            label3.Size = new Size(60, 25);
            label3.TabIndex = 3;
            label3.Text = "Status";
            // 
            // txtCustomerId
            // 
            txtCustomerId.Location = new Point(315, 44);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.Size = new Size(258, 31);
            txtCustomerId.TabIndex = 4;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(0, 192, 0);
            btnSave.Location = new Point(461, 217);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(112, 34);
            btnSave.TabIndex = 7;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = SystemColors.ButtonShadow;
            btnCancel.Location = new Point(343, 217);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(112, 34);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(178, 82);
            label2.Name = "label2";
            label2.Size = new Size(68, 25);
            label2.TabIndex = 9;
            label2.Text = "Weight";
            // 
            // txtWeight
            // 
            txtWeight.Location = new Point(315, 82);
            txtWeight.Name = "txtWeight";
            txtWeight.Size = new Size(258, 31);
            txtWeight.TabIndex = 10;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(178, 120);
            label4.Name = "label4";
            label4.Size = new Size(67, 25);
            label4.TabIndex = 11;
            label4.Text = "Service";
            // 
            // cboService
            // 
            cboService.FormattingEnabled = true;
            cboService.Location = new Point(315, 120);
            cboService.Name = "cboService";
            cboService.Size = new Size(258, 33);
            cboService.TabIndex = 12;
            // 
            // cboStatus
            // 
            cboStatus.FormattingEnabled = true;
            cboStatus.Location = new Point(315, 159);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(258, 33);
            cboStatus.TabIndex = 13;
            // 
            // colEdit
            // 
            colEdit.HeaderText = "Edit";
            colEdit.MinimumWidth = 8;
            colEdit.Name = "colEdit";
            colEdit.ReadOnly = true;
            colEdit.Text = "Edit";
            colEdit.UseColumnTextForButtonValue = true;
            colEdit.Width = 150;
            // 
            // colDelete
            // 
            colDelete.HeaderText = "Delete";
            colDelete.MinimumWidth = 8;
            colDelete.Name = "colDelete";
            colDelete.ReadOnly = true;
            colDelete.Text = "Delete";
            colDelete.UseColumnTextForButtonValue = true;
            colDelete.Width = 150;
            // 
            // FrmOrder
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(885, 537);
            Controls.Add(cboStatus);
            Controls.Add(cboService);
            Controls.Add(label4);
            Controls.Add(txtWeight);
            Controls.Add(label2);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(txtCustomerId);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(dgvData);
            Name = "FrmOrder";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Order";
            Load += FrmOrder_Load;
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvData;
        private Label label1;
        private Label label3;
        private TextBox txtCustomerId;
        private Button btnSave;
        private Button btnCancel;
        private Label label2;
        private TextBox txtWeight;
        private Label label4;
        private ComboBox cboService;
        private ComboBox cboStatus;
        private DataGridViewButtonColumn colEdit;
        private DataGridViewButtonColumn colDelete;
    }
}