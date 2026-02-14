using InvoicerApp.Data;
using System.Drawing;
using System.Windows.Forms;

namespace InvoicerApp
{
    partial class Form1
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
            this.lblInvoiceNo = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.dataGridViewComboBoxColumnItem = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewTextBoxColumnQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumnPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnRemoveItem = new System.Windows.Forms.Button();
            this.summaryPanel = new System.Windows.Forms.Panel();
            this.lblTotalText = new System.Windows.Forms.Label();
            this.lblTotalValue = new System.Windows.Forms.Label();
            this.btnSaveInvoice = new System.Windows.Forms.Button();
            this.btnDeleteInvoice = new System.Windows.Forms.Button();
            this.textBoxInvoiceNum = new System.Windows.Forms.TextBox();
            this.btnAddItem = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            this.summaryPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblInvoiceNo
            // 
            this.lblInvoiceNo.AutoSize = true;
            this.lblInvoiceNo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblInvoiceNo.Location = new System.Drawing.Point(20, 20);
            this.lblInvoiceNo.Name = "lblInvoiceNo";
            this.lblInvoiceNo.Size = new System.Drawing.Size(175, 28);
            this.lblInvoiceNo.TabIndex = 0;
            this.lblInvoiceNo.Text = "Invoice Number: ";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDate.Location = new System.Drawing.Point(651, 14);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(109, 23);
            this.lblDate.TabIndex = 1;
            this.lblDate.Text = "Invoice Date:";
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(760, 14);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(200, 24);
            this.dtpDate.TabIndex = 2;
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCustomer.Location = new System.Drawing.Point(20, 70);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(88, 23);
            this.lblCustomer.TabIndex = 3;
            this.lblCustomer.Text = "Customer:";
            // 
            // cmbCustomer
            // 
            this.cmbCustomer.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbCustomer.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbCustomer.Location = new System.Drawing.Point(108, 72);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Size = new System.Drawing.Size(250, 24);
            this.cmbCustomer.TabIndex = 4;
            // 
            // dgvItems
            // 
            this.dgvItems.AllowUserToAddRows = false;
            this.dgvItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItems.ColumnHeadersHeight = 29;
            this.dgvItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewComboBoxColumnItem,
            this.dataGridViewTextBoxColumnQty,
            this.dataGridViewTextBoxColumnPrice,
            this.dataGridViewTextBoxColumn4});
            this.dgvItems.Location = new System.Drawing.Point(20, 110);
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.RowHeadersVisible = false;
            this.dgvItems.RowHeadersWidth = 51;
            this.dgvItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvItems.Size = new System.Drawing.Size(940, 350);
            this.dgvItems.TabIndex = 5;
            this.dgvItems.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvItems_KeyDown);
            dgvItems.CurrentCellDirtyStateChanged += dgvItems_CurrentCellDirtyStateChanged;
            dgvItems.CellValueChanged += dgvItems_CellValueChanged;
            // 
            // dataGridViewComboBoxColumnItem
            // 
            this.dataGridViewComboBoxColumnItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.dataGridViewComboBoxColumnItem.HeaderText = "Item";
            this.dataGridViewComboBoxColumnItem.MinimumWidth = 6;
            this.dataGridViewComboBoxColumnItem.Name = "Item";
            // 
            // dataGridViewTextBoxColumnQty
            // 
            this.dataGridViewTextBoxColumnQty.HeaderText = "Quantity";
            this.dataGridViewTextBoxColumnQty.MinimumWidth = 6;
            this.dataGridViewTextBoxColumnQty.Name = "Quantity";
            // 
            // dataGridViewTextBoxColumnPrice
            // 
            this.dataGridViewTextBoxColumnPrice.HeaderText = "Unit Price";
            this.dataGridViewTextBoxColumnPrice.MinimumWidth = 6;
            this.dataGridViewTextBoxColumnPrice.Name = "UnitPrice";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.HeaderText = "Subtotal";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn4.Name = "Subtotal";
            // 
            // btnRemoveItem
            // 
            this.btnRemoveItem.Location = new System.Drawing.Point(146, 466);
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.Size = new System.Drawing.Size(120, 40);
            this.btnRemoveItem.TabIndex = 7;
            this.btnRemoveItem.Text = "Remove Item";
            this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);
            // 
            // summaryPanel
            // 
            this.summaryPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.summaryPanel.Controls.Add(this.lblTotalText);
            this.summaryPanel.Controls.Add(this.lblTotalValue);
            this.summaryPanel.Location = new System.Drawing.Point(738, 466);
            this.summaryPanel.Name = "summaryPanel";
            this.summaryPanel.Size = new System.Drawing.Size(222, 70);
            this.summaryPanel.TabIndex = 8;
            // 
            // lblTotalText
            // 
            this.lblTotalText.AutoSize = true;
            this.lblTotalText.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalText.Location = new System.Drawing.Point(3, 23);
            this.lblTotalText.Name = "lblTotalText";
            this.lblTotalText.Size = new System.Drawing.Size(60, 25);
            this.lblTotalText.TabIndex = 4;
            this.lblTotalText.Text = "Total:";
            // 
            // lblTotalValue
            // 
            this.lblTotalValue.AutoSize = true;
            this.lblTotalValue.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalValue.Location = new System.Drawing.Point(58, 19);
            this.lblTotalValue.Name = "lblTotalValue";
            this.lblTotalValue.Size = new System.Drawing.Size(91, 32);
            this.lblTotalValue.TabIndex = 5;
            this.lblTotalValue.Text = "945.00";
            this.lblTotalValue.Click += new System.EventHandler(this.lblTotalValue_Click);
            // 
            // btnSaveInvoice
            // 
            this.btnSaveInvoice.BackColor = System.Drawing.Color.ForestGreen;
            this.btnSaveInvoice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveInvoice.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.btnSaveInvoice.ForeColor = System.Drawing.Color.White;
            this.btnSaveInvoice.Location = new System.Drawing.Point(830, 560);
            this.btnSaveInvoice.Name = "btnSaveInvoice";
            this.btnSaveInvoice.Size = new System.Drawing.Size(130, 45);
            this.btnSaveInvoice.TabIndex = 10;
            this.btnSaveInvoice.Text = "Save ";
            this.btnSaveInvoice.UseVisualStyleBackColor = false;
            // 
            // btnDeleteInvoice
            // 
            this.btnDeleteInvoice.BackColor = System.Drawing.Color.Firebrick;
            this.btnDeleteInvoice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteInvoice.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.btnDeleteInvoice.ForeColor = System.Drawing.Color.White;
            this.btnDeleteInvoice.Location = new System.Drawing.Point(694, 560);
            this.btnDeleteInvoice.Name = "btnDeleteInvoice";
            this.btnDeleteInvoice.Size = new System.Drawing.Size(130, 45);
            this.btnDeleteInvoice.TabIndex = 12;
            this.btnDeleteInvoice.Text = "Cancel";
            this.btnDeleteInvoice.UseVisualStyleBackColor = false;
            this.btnDeleteInvoice.Click += new System.EventHandler(this.btnDeleteInvoice_Click);
            // 
            // textBoxInvoiceNum
            // 
            this.textBoxInvoiceNum.Font = new System.Drawing.Font("Tahoma", 10F);
            this.textBoxInvoiceNum.Location = new System.Drawing.Point(184, 23);
            this.textBoxInvoiceNum.Multiline = true;
            this.textBoxInvoiceNum.Name = "textBoxInvoiceNum";
            this.textBoxInvoiceNum.ReadOnly = true;
            this.textBoxInvoiceNum.Size = new System.Drawing.Size(174, 32);
            this.textBoxInvoiceNum.TabIndex = 13;
            this.textBoxInvoiceNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnAddItem
            // 
            this.btnAddItem.Location = new System.Drawing.Point(20, 466);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(120, 40);
            this.btnAddItem.TabIndex = 14;
            this.btnAddItem.Text = "Add Item";
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1007, 642);
            this.Controls.Add(this.btnAddItem);
            this.Controls.Add(this.textBoxInvoiceNum);
            this.Controls.Add(this.lblInvoiceNo);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.lblCustomer);
            this.Controls.Add(this.cmbCustomer);
            this.Controls.Add(this.dgvItems);
            this.Controls.Add(this.btnRemoveItem);
            this.Controls.Add(this.summaryPanel);
            this.Controls.Add(this.btnSaveInvoice);
            this.Controls.Add(this.btnDeleteInvoice);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            this.summaryPanel.ResumeLayout(false);
            this.summaryPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label lblInvoiceNo;
        private Label lblDate;
        private Label lblCustomer;

        private ComboBox cmbCustomer;
        private DateTimePicker dtpDate;

        private DataGridView dgvItems;

        private Button btnRemoveItem;

        private Label lblTotalText;

        private Label lblTotalValue;
        private Button btnSaveInvoice;
        private Button btnDeleteInvoice; 
        
        
        private DataGridViewComboBoxColumn dataGridViewComboBoxColumnItem;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumnQty;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumnPrice;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private Panel summaryPanel;
        private TextBox textBoxInvoiceNum;
        private Button btnAddItem;
    }
}

