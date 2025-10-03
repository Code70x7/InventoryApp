using System;
using System.Windows.Forms;
using InventoryApp.Models;

namespace InventoryApp.Forms
{
    public partial class AddPartForm : Form
    {
        public AddPartForm()
        {
            InitializeComponent();

            // Wire events
            rdoInHouse.CheckedChanged += ToggleSource;
            rdoOutsourced.CheckedChanged += ToggleSource;
            btnSave.Click += btnSave_Click;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; Close(); };

            // Read-only ID text
            if (txtID != null) { txtID.Text = "(auto)"; txtID.ReadOnly = true; }

            // Default selection & label/value
            rdoInHouse.Checked = true; // choose which you prefer as default
            ToggleSource(null, EventArgs.Empty);
        }

        private void ToggleSource(object sender, EventArgs e)
        {
            if (rdoInHouse.Checked)
            {
                lblSource.Text = "Machine ID";
                // Set a default Machine ID (integer). Change "1001" to whatever you like.
                txtSource.Text = "1001";
            }
            else
            {
                lblSource.Text = "Company Name";
                // Set a default company name. Change as desired.
                txtSource.Text = "Acme Co.";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate numeric inputs
            if (!int.TryParse(txtInventory.Text, out int inv)) { MessageBox.Show("Inventory must be an integer."); return; }
            if (!decimal.TryParse(txtPrice.Text, out decimal price)) { MessageBox.Show("Price must be numeric."); return; }
            if (!int.TryParse(txtMin.Text, out int min)) { MessageBox.Show("Min must be an integer."); return; }
            if (!int.TryParse(txtMax.Text, out int max)) { MessageBox.Show("Max must be an integer."); return; }
            if (min > max) { MessageBox.Show("Min cannot be greater than Max."); return; }
            if (inv < min || inv > max) { MessageBox.Show("Inventory must be between Min and Max."); return; }

            var name = (txtName.Text ?? "").Trim();
            if (name.Length == 0) { MessageBox.Show("Name is required."); return; }

            Part part;
            if (rdoInHouse.Checked)
            {
                if (!int.TryParse(txtSource.Text, out int machineId))
                {
                    MessageBox.Show("Machine ID must be an integer.");
                    return;
                }
                part = new Inhouse { MachineID = machineId };
            }
            else
            {
                var company = (txtSource.Text ?? "").Trim();
                if (company.Length == 0)
                {
                    MessageBox.Show("Company Name is required.");
                    return;
                }
                part = new Outsourced { CompanyName = company };
            }

            // Common fields
            part.PartID = Inventory.GeneratePartId();
            part.Name = name;
            part.InStock = inv;
            part.Price = price;
            part.Min = min;
            part.Max = max;

            Inventory.addPart(part);
            this.DialogResult = DialogResult.OK;
            Close();
        }
    }
}
