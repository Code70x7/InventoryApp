using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using InventoryApp.Models;

namespace InventoryApp
{
    public partial class MainForm : Form
    {
        private readonly BindingSource _partsSource = new BindingSource();
        private readonly BindingSource _productsSource = new BindingSource();

        public MainForm()
        {
            InitializeComponent();

            this.Text = "Main Screen";

            if (dgvParts != null) dgvParts.AutoGenerateColumns = true;
            if (dgvProducts != null) dgvProducts.AutoGenerateColumns = true;

            // Run after InitializeComponent so controls exist
            this.Load += MainForm_Load;

            // If the Designer also wires these, that's fine (duplicates are safe in WinForms)
            if (btnSearchParts != null) btnSearchParts.Click += btnSearchParts_Click;
            if (btnSearchProducts != null) btnSearchProducts.Click += btnSearchProducts_Click;

            if (btnAddPart != null) btnAddPart.Click += btnAddPart_Click;
            if (btnModifyPart != null) btnModifyPart.Click += btnModifyPart_Click;
            if (btnDeletePart != null) btnDeletePart.Click += btnDeletePart_Click;

            if (btnAddProduct != null) btnAddProduct.Click += btnAddProduct_Click;
            if (btnModifyProduct != null) btnModifyProduct.Click += btnModifyProduct_Click;
            if (btnDeleteProduct != null) btnDeleteProduct.Click += btnDeleteProduct_Click;

            if (btnExit != null) btnExit.Click += btnExit_Click;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Seed demo data (scooter) if empty
            Inventory.SeedScooterDataIfEmpty();

            // Bind
            _partsSource.DataSource = Inventory.AllParts;
            _productsSource.DataSource = Inventory.Products;

            dgvParts.DataSource = _partsSource;
            dgvProducts.DataSource = _productsSource;

            // Nice defaults
            dgvParts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvParts.MultiSelect = false;
            dgvProducts.MultiSelect = false;
            dgvParts.ReadOnly = true;
            dgvProducts.ReadOnly = true;
            dgvParts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvParts.AllowUserToAddRows = false;
            dgvParts.AllowUserToDeleteRows = false;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
        }

        // --- Search with row highlight ---
        private void btnSearchParts_Click(object sender, EventArgs e)
        {
            string term = txtSearchParts != null ? txtSearchParts.Text : "";
            HighlightMatches(dgvParts, term);
        }

        private void btnSearchProducts_Click(object sender, EventArgs e)
        {
            string term = txtSearchProducts != null ? txtSearchProducts.Text : "";
            HighlightMatches(dgvProducts, term);
        }

        private static void HighlightMatches(DataGridView grid, string term)
        {
            if (grid == null) return;

            grid.ClearSelection();
            if (string.IsNullOrWhiteSpace(term)) return;
            term = term.Trim().ToLower();

            int firstRow = -1;
            foreach (DataGridViewRow row in grid.Rows)
            {
                var obj = row.DataBoundItem;
                if (obj == null) continue;

                var t = obj.GetType();
                var nameProp = t.GetProperty("Name");
                var idProp = t.GetProperty(t.Name == "Product" ? "ProductID" : "PartID");

                string name = (nameProp?.GetValue(obj)?.ToString() ?? "").ToLower();
                string id = idProp?.GetValue(obj)?.ToString() ?? "";

                if (name.Contains(term) || id == term)
                {
                    row.Selected = true;
                    if (firstRow == -1) firstRow = row.Index;
                }
            }
            if (firstRow >= 0 && grid.Rows[firstRow].Cells.Count > 0)
                grid.CurrentCell = grid.Rows[firstRow].Cells[0];
        }

        // --- Parts ---
        private void btnAddPart_Click(object sender, EventArgs e)
        {
            using (var f = new Forms.AddPartForm())
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    _partsSource.ResetBindings(false);
            }
        }

        private void btnModifyPart_Click(object sender, EventArgs e)
        {
            if (dgvParts.CurrentRow != null && dgvParts.CurrentRow.DataBoundItem is Part part)
            {
                using (var f = new Forms.ModifyPartForm(part))
                {
                    if (f.ShowDialog(this) == DialogResult.OK)
                        _partsSource.ResetBindings(false);
                }
            }
            else
            {
                MessageBox.Show("Select a part first.");
            }
        }

        private void btnDeletePart_Click(object sender, EventArgs e)
        {
            if (dgvParts.CurrentRow != null && dgvParts.CurrentRow.DataBoundItem is Part part)
            {
                // Prevent deletion if associated with any product
                bool inUse = Inventory.Products.Any(prod => prod.AssociatedParts.Any(p => p.PartID == part.PartID));
                if (inUse)
                {
                    MessageBox.Show("Cannot delete a part associated with a product.");
                    return;
                }

                if (MessageBox.Show("Delete selected part?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    Inventory.deletePart(part);
                    _partsSource.ResetBindings(false);
                }
            }
        }

        // --- Products ---
        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            using (var f = new Forms.AddProductForm())
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    _productsSource.ResetBindings(false);
            }
        }

        private void btnModifyProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow != null && dgvProducts.CurrentRow.DataBoundItem is Product product)
            {
                using (var f = new Forms.ModifyProductForm(product))
                {
                    if (f.ShowDialog(this) == DialogResult.OK)
                        _productsSource.ResetBindings(false);
                }
            }
            else
            {
                MessageBox.Show("Select a product first.");
            }
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow != null && dgvProducts.CurrentRow.DataBoundItem is Product prod)
            {
                if (MessageBox.Show("Delete selected product?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    Inventory.removeProduct(prod.ProductID);
                    _productsSource.ResetBindings(false);
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
