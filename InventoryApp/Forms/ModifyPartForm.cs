using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using InventoryApp.Models;

namespace InventoryApp.Forms
{
    public partial class ModifyPartForm : Form
    {
        private Part _part; // the working reference (may be replaced if type changes)

        public ModifyPartForm(Part existing)
        {
            InitializeComponent();
            _part = existing;

            // Wire events
            rdoInHouse.CheckedChanged += ToggleSource;
            rdoOutsourced.CheckedChanged += ToggleSource;
            btnSave.Click += btnSave_Click;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; Close(); };

            // Prefill common fields
            txtID.Text = existing.PartID.ToString();
            txtID.ReadOnly = true;
            txtName.Text = existing.Name;
            txtInventory.Text = existing.InStock.ToString();
            txtPrice.Text = existing.Price.ToString();
            txtMin.Text = existing.Min.ToString();
            txtMax.Text = existing.Max.ToString();

            // Set radio + source field
            if (existing is Inhouse ih)
            {
                rdoInHouse.Checked = true;
                lblSource.Text = "Machine ID";
                txtSource.Text = ih.MachineID.ToString();
            }
            else if (existing is Outsourced os)
            {
                rdoOutsourced.Checked = true;
                lblSource.Text = "Company Name";
                txtSource.Text = os.CompanyName;
            }
            else
            {
                // Fallback: treat as In-House
                rdoInHouse.Checked = true;
                lblSource.Text = "Machine ID";
                txtSource.Text = "1001";
            }
        }

        private void ToggleSource(object sender, EventArgs e)
        {
            // When toggling, auto-fill a default to match the requested type
            if (rdoInHouse.Checked)
            {
                lblSource.Text = "Machine ID";
                txtSource.Text = "1001"; // your default Machine ID
            }
            else
            {
                lblSource.Text = "Company Name";
                txtSource.Text = "Acme Co."; // your default company
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate common fields
            if (!int.TryParse(txtInventory.Text, out int inv)) { MessageBox.Show("Inventory must be an integer."); return; }
            if (!decimal.TryParse(txtPrice.Text, out decimal price)) { MessageBox.Show("Price must be numeric."); return; }
            if (!int.TryParse(txtMin.Text, out int min)) { MessageBox.Show("Min must be an integer."); return; }
            if (!int.TryParse(txtMax.Text, out int max)) { MessageBox.Show("Max must be an integer."); return; }
            if (min > max) { MessageBox.Show("Min cannot be greater than Max."); return; }
            if (inv < min || inv > max) { MessageBox.Show("Inventory must be between Min and Max."); return; }

            string name = (txtName.Text ?? "").Trim();
            if (string.IsNullOrWhiteSpace(name)) { MessageBox.Show("Name is required."); return; }

            // Apply common fields to current instance (we may replace type below)
            _part.Name = name;
            _part.InStock = inv;
            _part.Price = price;
            _part.Min = min;
            _part.Max = max;

            // Handle type-specific value and possible type change
            if (rdoInHouse.Checked)
            {
                // Expect MachineID (int)
                if (!int.TryParse(txtSource.Text, out int machineId))
                {
                    MessageBox.Show("Machine ID must be an integer.");
                    return;
                }

                if (_part is Inhouse ih)
                {
                    ih.MachineID = machineId;
                }
                else
                {
                    // Type changed: Outsourced -> Inhouse
                    var replacement = new Inhouse
                    {
                        PartID = _part.PartID,
                        Name = _part.Name,
                        InStock = _part.InStock,
                        Price = _part.Price,
                        Min = _part.Min,
                        Max = _part.Max,
                        MachineID = machineId
                    };
                    ReplacePartInInventory(_part, replacement);
                    _part = replacement;
                }
            }
            else
            {
                // Expect CompanyName (string)
                var company = (txtSource.Text ?? "").Trim();
                if (company.Length == 0)
                {
                    MessageBox.Show("Company Name is required.");
                    return;
                }

                if (_part is Outsourced os)
                {
                    os.CompanyName = company;
                }
                else
                {
                    // Type changed: Inhouse -> Outsourced
                    var replacement = new Outsourced
                    {
                        PartID = _part.PartID,
                        Name = _part.Name,
                        InStock = _part.InStock,
                        Price = _part.Price,
                        Min = _part.Min,
                        Max = _part.Max,
                        CompanyName = company
                    };
                    ReplacePartInInventory(_part, replacement);
                    _part = replacement;
                }
            }

            this.DialogResult = DialogResult.OK;
            Close();
        }

        /// <summary>
        /// Replaces an existing part instance in Inventory.AllParts with a new one (same PartID).
        /// This avoids depending on an Inventory.updatePart() helper.
        /// </summary>
        private static void ReplacePartInInventory(Part oldPart, Part newPart)
        {
            var list = Inventory.AllParts;
            int idx = -1;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].PartID == oldPart.PartID)
                {
                    idx = i;
                    break;
                }
            }
            if (idx >= 0)
            {
                list[idx] = newPart;
            }
            else
            {
                // Fallback: if not found, add (shouldn't happen if UI selected an existing part)
                list.Add(newPart);
            }
        }
    }
}
