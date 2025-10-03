using InventoryApp.Models;
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace InventoryApp.Forms
{
    public partial class ModifyProductForm : Form
    {
        private readonly Product _original;
        private readonly BindingSource _allPartsSource = new BindingSource();
        private readonly BindingSource _assocPartsSource = new BindingSource();
        private readonly BindingList<Part> _workingAssociated = new BindingList<Part>();

        // Use this constructor from MainForm: new ModifyProductForm(product)
        public ModifyProductForm(Product existing)
        {
            InitializeComponent();
            _original = existing;

            // Wire events
            this.Load += ModifyProductForm_Load;
            if (btnSearchParts != null) btnSearchParts.Click += btnSearchParts_Click;
            if (btnAddPart != null) btnAddPart.Click += btnAddPart_Click;
            if (btnRemovePart != null) btnRemovePart.Click += btnRemovePart_Click;
            if (btnSave != null) btnSave.Click += btnSave_Click;
            if (btnCancel != null) btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; Close(); };

            // Grids setup
            if (dgvAllParts != null)
            {
                dgvAllParts.AutoGenerateColumns = true;
                dgvAllParts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvAllParts.MultiSelect = false;
                dgvAllParts.ReadOnly = true;
                dgvAllParts.AllowUserToAddRows = false;
                dgvAllParts.AllowUserToDeleteRows = false;
                dgvAllParts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            if (dgvAssociatedParts != null)
            {
                dgvAssociatedParts.AutoGenerateColumns = true;
                dgvAssociatedParts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvAssociatedParts.MultiSelect = false;
                dgvAssociatedParts.ReadOnly = true;
                dgvAssociatedParts.AllowUserToAddRows = false;
                dgvAssociatedParts.AllowUserToDeleteRows = false;
                dgvAssociatedParts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }

            // Prefill fields from existing product
            if (txtID != null) { txtID.Text = existing.ProductID.ToString(); txtID.ReadOnly = true; }
            if (txtName != null) txtName.Text = existing.Name;
            if (txtInventory != null) txtInventory.Text = existing.InStock.ToString();
            if (txtPrice != null) txtPrice.Text = existing.Price.ToString();
            if (txtMin != null) txtMin.Text = existing.Min.ToString();
            if (txtMax != null) txtMax.Text = existing.Max.ToString();

            // Copy associated parts into working list (so cancel doesn't mutate original)
            foreach (var p in existing.AssociatedParts) _workingAssociated.Add(p);
        }

        private void ModifyProductForm_Load(object sender, EventArgs e)
        {
            _allPartsSource.DataSource = Inventory.AllParts;
            _assocPartsSource.DataSource = _workingAssociated;

            if (dgvAllParts != null) dgvAllParts.DataSource = _allPartsSource;
            if (dgvAssociatedParts != null) dgvAssociatedParts.DataSource = _assocPartsSource;
        }

        // ---------- Search with row highlight ----------
        private void btnSearchParts_Click(object sender, EventArgs e)
        {
            var term = txtSearchParts != null ? txtSearchParts.Text : "";
            if (dgvAllParts != null) HighlightMatches(dgvAllParts, term);
        }

        private static void HighlightMatches(DataGridView grid, string term)
        {
            grid.ClearSelection();
            if (string.IsNullOrWhiteSpace(term)) return;
            term = term.Trim().ToLower();

            int first = -1;
            foreach (DataGridViewRow row in grid.Rows)
            {
                var obj = row.DataBoundItem;
                if (obj == null) continue;

                string name = "";
                int id = -1;

                var t = obj.GetType();
                var nameProp = t.GetProperty("Name");
                var idProp = t.GetProperty("PartID");

                if (nameProp != null)
                {
                    var nv = nameProp.GetValue(obj);
                    name = nv != null ? nv.ToString().ToLower() : "";
                }
                if (idProp != null)
                {
                    var iv = idProp.GetValue(obj);
                    if (iv != null) int.TryParse(iv.ToString(), out id);
                }

                if (name.Contains(term) || id.ToString() == term)
                {
                    row.Selected = true;
                    if (first == -1) first = row.Index;
                }
            }
            if (first >= 0 && grid.Rows[first].Cells.Count > 0)
                grid.CurrentCell = grid.Rows[first].Cells[0];
        }

        // ---------- Associate / Remove parts ----------
        private void btnAddPart_Click(object sender, EventArgs e)
        {
            if (dgvAllParts == null || dgvAllParts.CurrentRow == null)
            {
                MessageBox.Show("Select a part to add.");
                return;
            }

            var part = dgvAllParts.CurrentRow.DataBoundItem as Part;
            if (part == null) return;

            bool already = _workingAssociated.Any(p => p.PartID == part.PartID);
            if (already)
            {
                MessageBox.Show("That part is already associated.");
                return;
            }

            _workingAssociated.Add(part);
            _assocPartsSource.ResetBindings(false);
        }

        private void btnRemovePart_Click(object sender, EventArgs e)
        {
            if (dgvAssociatedParts == null || dgvAssociatedParts.CurrentRow == null)
            {
                MessageBox.Show("Select a part to remove.");
                return;
            }

            var part = dgvAssociatedParts.CurrentRow.DataBoundItem as Part;
            if (part == null) return;

            if (MessageBox.Show("Remove selected associated part?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _workingAssociated.Remove(part);
                _assocPartsSource.ResetBindings(false);
            }
        }

        // ---------- Save / Cancel ----------
        private void btnSave_Click(object sender, EventArgs e)
        {
            int inv, min, max;
            decimal price;

            if (!TryGetInt(txtInventory, "Inventory", out inv)) return;
            if (!TryGetDecimal(txtPrice, "Price", out price)) return;
            if (!TryGetInt(txtMin, "Min", out min)) return;
            if (!TryGetInt(txtMax, "Max", out max)) return;

            if (min > max) { MessageBox.Show("Min cannot be greater than Max."); return; }
            if (inv < min || inv > max) { MessageBox.Show("Inventory must be between Min and Max."); return; }

            string name = txtName != null ? (txtName.Text ?? "").Trim() : "";
            if (string.IsNullOrWhiteSpace(name)) { MessageBox.Show("Name is required."); return; }

            // Apply changes to the original product
            _original.Name = name;
            _original.InStock = inv;
            _original.Price = price;
            _original.Min = min;
            _original.Max = max;

            // Replace associated parts on the original
            _original.AssociatedParts.Clear();
            foreach (var p in _workingAssociated) _original.addAssociatedPart(p);

            this.DialogResult = DialogResult.OK;
            Close();
        }

        // ---------- Helpers ----------
        private static bool TryGetInt(TextBox box, string label, out int value)
        {
            value = 0;
            if (box == null)
            {
                MessageBox.Show($"{label} textbox is missing on the form.");
                return false;
            }
            if (!int.TryParse(box.Text, out value))
            {
                MessageBox.Show($"{label} must be an integer.");
                return false;
            }
            return true;
        }

        private static bool TryGetDecimal(TextBox box, string label, out decimal value)
        {
            value = 0m;
            if (box == null)
            {
                MessageBox.Show($"{label} textbox is missing on the form.");
                return false;
            }
            if (!decimal.TryParse(box.Text, out value))
            {
                MessageBox.Show($"{label} must be numeric.");
                return false;
            }
            return true;
        }
    }
}
