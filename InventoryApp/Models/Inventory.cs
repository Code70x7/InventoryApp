using System.ComponentModel;

namespace InventoryApp.Models
{
    public static class Inventory
    {
        // Public lists your forms bind to
        public static BindingList<Part> AllParts { get; } = new BindingList<Part>();
        public static BindingList<Product> Products { get; } = new BindingList<Product>();

        // --- ID generators ---
        private static int _nextPartId = 1;
        private static int _nextProductId = 1000;

        public static int GeneratePartId() => _nextPartId++;
        public static int GenerateProductId() => _nextProductId++;

        // --- Part ops ---
        public static void addPart(Part p)
        {
            if (p != null) AllParts.Add(p);
        }

        public static bool deletePart(Part p)
        {
            return p != null && AllParts.Remove(p);
        }

        public static bool updatePart(int partId, Part replacement)
        {
            if (replacement == null) return false;
            for (int i = 0; i < AllParts.Count; i++)
            {
                if (AllParts[i].PartID == partId)
                {
                    AllParts[i] = replacement;
                    return true;
                }
            }
            return false;
        }

        public static Part lookupPart(int partId)
        {
            foreach (var p in AllParts)
                if (p.PartID == partId) return p;
            return null;
        }

        // --- Product ops ---
        public static void addProduct(Product p)
        {
            if (p != null) Products.Add(p);
        }

        public static bool removeProduct(int productId)
        {
            for (int i = 0; i < Products.Count; i++)
            {
                if (Products[i].ProductID == productId)
                {
                    Products.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }

        public static Product lookupProduct(int productId)
        {
            foreach (var pr in Products)
                if (pr.ProductID == productId) return pr;
            return null;
        }

        // --- Seed some scooter data so your grids show content immediately ---
        public static void SeedScooterDataIfEmpty()
        {
            if (AllParts.Count > 0 || Products.Count > 0) return;

            // Parts for a scooter
            var deck = new Outsourced
            {
                PartID = GeneratePartId(),
                Name = "Aluminum Deck",
                InStock = 25,
                Price = 35.99m,
                Min = 1,
                Max = 100,
                CompanyName = "ScootCo"
            };
            var handlebar = new Inhouse
            {
                PartID = GeneratePartId(),
                Name = "Handlebar",
                InStock = 40,
                Price = 12.50m,
                Min = 1,
                Max = 100,
                MachineID = 2001
            };
            var frontWheel = new Outsourced
            {
                PartID = GeneratePartId(),
                Name = "Front Wheel 110mm",
                InStock = 30,
                Price = 9.99m,
                Min = 1,
                Max = 100,
                CompanyName = "WheelWorks"
            };
            var rearWheel = new Outsourced
            {
                PartID = GeneratePartId(),
                Name = "Rear Wheel 110mm",
                InStock = 30,
                Price = 9.99m,
                Min = 1,
                Max = 100,
                CompanyName = "WheelWorks"
            };
            var brake = new Inhouse
            {
                PartID = GeneratePartId(),
                Name = "Rear Brake",
                InStock = 20,
                Price = 6.75m,
                Min = 1,
                Max = 100,
                MachineID = 2002
            };

            addPart(deck);
            addPart(handlebar);
            addPart(frontWheel);
            addPart(rearWheel);
            addPart(brake);

            // A complete scooter product with associated parts
            var scooter = new Product
            {
                ProductID = GenerateProductId(),
                Name = "Blue Street Scooter",
                InStock = 12,
                Price = 99.99m,
                Min = 1,
                Max = 25
            };
            scooter.addAssociatedPart(deck);
            scooter.addAssociatedPart(handlebar);
            scooter.addAssociatedPart(frontWheel);
            scooter.addAssociatedPart(rearWheel);
            scooter.addAssociatedPart(brake);

            addProduct(scooter);
        }
    }
}
