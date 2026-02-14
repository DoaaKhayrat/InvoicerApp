using InvoicerApp.Data.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InvoicerApp
{
    public partial class Form1: Form
    {
        private readonly ItemRepository _itemRepository;
        private readonly CustomerRepository _customerRepository;
        private readonly InvoiceRepository _invoiceRepository;
        public Form1()
        {
            _itemRepository = new ItemRepository();
            _customerRepository = new CustomerRepository();
            _invoiceRepository = new InvoiceRepository();

            InitializeComponent();

            InvoiceNumber();
            GetCustomers();
            GetItems();
            AddNewItem(); // 

        }
        private void GetCustomers()
        {
            cmbCustomer.DataSource = _customerRepository.GetAllCustomers();
            cmbCustomer.DisplayMember = "Name";
            cmbCustomer.ValueMember = "Id";
        }
        private void GetItems()
        {
            dataGridViewComboBoxColumnItem.DataSource = _itemRepository.GetAllItems();
            dataGridViewComboBoxColumnItem.DisplayMember = "Name";
            dataGridViewComboBoxColumnItem.ValueMember = "Id";

        }
        private void AddNewItem()
        {
            int rowIndex = dgvItems.Rows.Add();
            dgvItems.CurrentCell = dgvItems.Rows[rowIndex].Cells[0];
            dgvItems.BeginEdit(true);
        }
        private void dgvItems_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                AddNewItem();
            }
        }

        private void InvoiceNumber()
        {
            string invoiceNumber = "INV-" + _invoiceRepository.GetNextInvoiceNumber();
            textBoxInvoiceNum.Text = invoiceNumber;
        }
        private void lblTaxText_Click(object sender, EventArgs e)
        {

        }

        private void lblTotalValue_Click(object sender, EventArgs e)
        {

        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {

        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            AddNewItem();

        }

        private void btnDeleteInvoice_Click(object sender, EventArgs e)
        {

        }
        private void dgvItems_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvItems.IsCurrentCellDirty)
                dgvItems.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }
        private void dgvItems_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvItems.Rows[e.RowIndex];

            if (dgvItems.Columns[e.ColumnIndex].Name == "Item")
            {
                if (row.Cells["Item"].Value != null)
                {
                    int itemId = Convert.ToInt32(row.Cells["Item"].Value);
                    decimal price = _itemRepository.GetPrice(itemId);

                    row.Cells["UnitPrice"].Value = price;
                    row.Cells["Quantity"].Value = 1;

                    CalculateRow(row);
                }
            }

            if (dgvItems.Columns[e.ColumnIndex].Name == "Quantity")
            {
                CalculateRow(row);
            }

            CalculateInvoiceTotal();
        }

        private void CalculateRow(DataGridViewRow row)
        {
            if (row.Cells["Quantity"].Value == null ||
                row.Cells["UnitPrice"].Value == null)
                return;

            decimal qty = Convert.ToDecimal(row.Cells["Quantity"].Value);
            decimal price = Convert.ToDecimal(row.Cells["UnitPrice"].Value);

            row.Cells["Subtotal"].Value = qty * price;
        }

        private void CalculateInvoiceTotal()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvItems.Rows)
            {
                if (row.Cells["Subtotal"].Value != null)
                    total += Convert.ToDecimal(row.Cells["Subtotal"].Value);
            }

            lblTotalValue.Text = (total).ToString("0.00");
        }

    }
}
