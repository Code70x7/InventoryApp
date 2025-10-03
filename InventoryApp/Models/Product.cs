using System.ComponentModel;

namespace InventoryApp.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public string Name { get; set; }
        public int InStock { get; set; }
        public decimal Price { get; set; }
        public int Min { get; set; }
        public int Max { get; set; }

        // Parts associated with this product
        public BindingList<Part> AssociatedParts { get; private set; } = new BindingList<Part>();

        public void addAssociatedPart(Part part)
        {
            if (part != null && !AssociatedPartsContains(part.PartID))
                AssociatedParts.Add(part);
        }

        public bool removeAssociatedPart(int partId)
        {
            for (int i = 0; i < AssociatedParts.Count; i++)
            {
                if (AssociatedParts[i].PartID == partId)
                {
                    AssociatedParts.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }

        public Part lookupAssociatedPart(int partId)
        {
            foreach (var p in AssociatedParts)
                if (p.PartID == partId) return p;
            return null;
        }

        private bool AssociatedPartsContains(int partId)
        {
            foreach (var p in AssociatedParts)
                if (p.PartID == partId) return true;
            return false;
        }
    }
}
