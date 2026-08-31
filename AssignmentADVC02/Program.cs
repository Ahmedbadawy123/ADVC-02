namespace AssignmentADVC02
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Product> catalog = new()
            {
                new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
                new Product { Id = 2, Name = "Phone" , Category = "Electronics" , Price = 800 , Stock = 25 },
                new Product { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
                new Product { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
                new Product { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
                new Product { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80 },
                new Product { Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30 },
                new Product { Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60 },
                new Product { Id = 9, Name = "Headphones", Category = "Electronics", Price = 150, Stock = 40 },
                new Product { Id = 10, Name = "Jacket", Category = "Clothing", Price = 120, Stock = 15 }
            };



            Console.WriteLine("--- Electronics ---");
            var electronics = SearchProducts(catalog, p => p.Category == "Electronics");
            PrintProductList(electronics);

            Console.WriteLine("\n--- Under $50 ---");
            var under50 = SearchProducts(catalog, p => p.Price < 50);
            PrintProductList(under50);

            Console.WriteLine("\n--- In Stock ---");
            var inStock = SearchProducts(catalog, p => p.Stock > 0);
            PrintProductList(inStock.FindAll(p => p.Id <= 4));

            Console.WriteLine("\n--- Clothing Under $100 ---");
            var clothingUnder100 = SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100);
            PrintProductList(clothingUnder100);


            Console.WriteLine("\n--- Short Report ---");
            PrintReport(catalog.FindAll(p => p.Id <= 6), p => Console.WriteLine($"{p.Name} - ${p.Price}"));

            Console.WriteLine("\n--- Detailed Report ---");
            PrintReport(catalog.FindAll(p => p.Id <= 7), p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));


            Console.WriteLine("\n--- Summary List ---");
            var summaryList = TransformProducts(catalog.FindAll(p => p.Id <= 7), p => $"{p.Name} (${p.Price})");
            foreach (var item in summaryList)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("\n--- Price Labels ---");
            var priceLabels = TransformProducts(
                new List<Product> { catalog[0], catalog[1], catalog[2], catalog[7], catalog[8], catalog[9] },
                p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}"
            );
            foreach (var label in priceLabels)
            {
                Console.WriteLine(label);
            }

            Console.WriteLine("\n--- Low-Stock Alert ---");
            var lowStockItems = FilterProducts(catalog, p => p.Stock < 20);
            foreach (var item in lowStockItems)
            {
                Console.WriteLine($"[LOW STOCK] {item.Name}: only {item.Stock} left!");
            }
        }
        // Delegate Used Is Func<Product,bool>.
        // Because We Need To Pass a Condition Method That Takes a Product and Return Boolean => To Filter The List.
        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> result = new();
            foreach (var product in products)
            {
                if (filter(product))
                {
                    result.Add(product);
                }
            }
            return result;
        }

        // Delegate Used Is Action<Product>.
        // Because It Used For Opertaions That Take a Product and Perform An Action Without Returning Void [Formatting and Printing Action].
        public static void PrintReport(List<Product> products, Action<Product> action)
        {
            foreach (var product in products)
            {
                action(product);
            }
        }
        // Delegate Used Is Func<Product, TResult>. 
        // Because It Used To Transform Each Product Into a New Result Value
        public static List<TResult> TransformProducts<TResult>(List<Product> products, Func<Product, TResult> transform)
        {
            List<TResult> result = new();
            foreach (var product in products)
            {
                result.Add(transform(product));
            }
            return result;
        }

        // Delegate Used Is Predicate<Product>.
        // Because It Is Built-In Delegate That Specifically Intended to Test if an Object Matches a Condition (Returns Bool).
        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> predicate)
        {
            List<Product> result = new();
            foreach (var product in products)
            {
                if (predicate(product))
                {
                    result.Add(product);
                }
            }
            return result;
        }

        private static void PrintProductList(List<Product> products)
        {
            foreach (var product in products)
            {
                Console.WriteLine($"{product.Name} - ${product.Price} (Stock: {product.Stock})");
            }
        }
    }

    // I Haven't Fully Finished Studying All the Topics Yet, But I Tried To Understand and Complete The Assignment Using What I Learned From the Session, What I Studied , Research, and AI .
    // I Will Continue Studying The Rest To Have a Complete Understanding This Assignment.

}
