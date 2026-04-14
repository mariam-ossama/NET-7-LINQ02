using static NET_7_LINQ01.Source;
using static NET_7_LINQ01.Helper;

namespace NET_7_LINQ02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            /*
             * 1. Get top 3 most expensive products
             */
            Header("Question 1");
            var top3 = ProductList
                .OrderByDescending(p => p.UnitPrice)
                .Take(3);
            foreach(var product in top3)
            {
                Console.WriteLine($"{product.ProductName} - {product.UnitPrice} EGP");
            }
            Separator();
            #endregion

            #region Question 2
            /*
             * 2. show page 2 of products, with page size = 5
             */
            Header("Question 2");
            int pageNumber = 2, pageSize = 5;
            var page2 = ProductList
                .Skip((pageNumber -1) * pageSize)
                .Take(pageSize);
            foreach (var product in page2)
            {
                Console.WriteLine($"{product.ProductName} - {product.UnitPrice} EGP");
            }
            Separator();
            #endregion

            #region Question 3
            /*
             * 3. Take products from the list as long as Their UnitPrice is
             * less than $25 (list is ordered by price).
             */
            Header("Question 3");
            var productsBelow25 = ProductList
                .OrderBy(p => p.UnitPrice)
                .TakeWhile(p => p.UnitPrice < 25);
            foreach (var product in productsBelow25)
            {
                Console.WriteLine($"{product.ProductName} - {product.UnitPrice} EGP");
            }
            Separator();
            #endregion

            #region Question 4
            /*
             * 4. Check if ALL products in the "Seafood" category are in stock
             */
            Header("Question 4");
            bool inStockSeafood = ProductList
                .Where(p => p.Category == "Seafood")
                .All(g => g.UnitsInStock > 0);
            Console.WriteLine($"All seafood products in stock? {inStockSeafood}");
            Separator();
            #endregion

            #region Question 5
            /*
             * 5. Check if the ID list contains 9
             *    int[] ids = { 3, 9, 13, 18 };
             */
            Header("Question 5");
            int[] ids = { 3, 9, 13, 18 };
            bool conatins9 = ids.Contains(9);
            Console.WriteLine($"IDs contains 9? {conatins9}");
            Separator();
            #endregion

            #region Question 6
            /*
             * 6. Group all products by Category and print each group with its product count.
             */
            Header("Question 6");
            var categories = ProductList
                .GroupBy(p => p.Category);
            foreach (var category in categories)
            {
                Console.WriteLine($"Category: {category.Key}, Product Count: {category.Count()}");
            }
            Separator();
            #endregion

            #region Question 7
            /*
             * 7. Group products by Category and project only product names per group
             */
            Header("Question 7");
            var categoryProducts = ProductList
                .GroupBy(p => p.Category)
                .Select(category => new
                {
                    CategoryName = category.Key,
                    ProductNames = category.Select(p => p.ProductName)
                });
            foreach (var category in categoryProducts)
            {
                Console.WriteLine($"Category: {category.CategoryName}");
                int i = 1;
                foreach(var product in category.ProductNames)
                {
                    Console.WriteLine($"{i++}. {product}");
                }
                Console.ForegroundColor = ConsoleColor.Cyan;
                var line = string.Concat(Enumerable.Repeat("-", 30));
                Console.WriteLine(line);
                Console.ResetColor();
            }
            Separator();
            #endregion

            #region Question 8
            /*
             * 8. Find all categories that have MORE THAN 3 products
             */
            Header("Question 8");
            var largeCategories = ProductList
                .GroupBy(p => p.Category)
                .Where(g => g.Count() > 3)
                .Select(g => g.Key);
            foreach (var category in largeCategories)
            {
                Console.WriteLine(category);
            }
            Separator();
            #endregion

            #region Question 9
            /*
              * 9. Using QUERY SYNTAX, group customers by Country, and for each group 
              *    select { Country, Count, TotalOrderValue }.
              */
            Header("Question 9");
            var customerGroups = from c in CustomerList
                                 group c by c.Country
                                 into countryGroup
                                 select new
                                 {
                                     Country = countryGroup.Key,
                                     Count = countryGroup.Count(),
                                     TotalOrderValue = countryGroup
                                     .Sum(c => c.Orders.Sum(o => o.Total))
                                 };
            foreach (var group in customerGroups)
            { 
                Console.WriteLine($"Country: {group.Country}, Count: {group.Count}, Total Order Value: {group.TotalOrderValue} EGP");
            }
            Separator();
            #endregion

            #region Question 10
            /*
              * 10. Calculate the total number of units in stock across all products
             */
            Header("Question 10");
            //int totalUnitsInStock = ProductList
            //    .Where(p => p.UnitsInStock > 0)
            //    .Count();
            int totalUnitsInStock = ProductList
                .Sum(p => p.UnitsInStock);
            Console.WriteLine($"Total units in stock: {totalUnitsInStock} units");
            Separator();
            #endregion

            #region Question 11
            /*
             * 11. Find the CHEAPEST and MOST EXPENSIVE product prices
             */
            Header("Question 11");
            //var cheapestProduct = ProductList
            //    .OrderBy(p => p.UnitPrice)
            //    .FirstOrDefault();
            var cheapestProduct = ProductList
                .MinBy(p => p.UnitPrice);
            //var mostExpensiveProduct = ProductList
            //    .OrderByDescending(p => p.UnitPrice)
            //    .FirstOrDefault();
            var mostExpensiveProduct = ProductList
                .MaxBy(p => p.UnitPrice);
            Console.WriteLine($"Cheapest product: {cheapestProduct?.ProductName} - {cheapestProduct?.UnitPrice} EGP");
            Console.WriteLine($"Most expensive product: {mostExpensiveProduct?.ProductName} - {mostExpensiveProduct?.UnitPrice} EGP");
            Separator();
            #endregion

            #region Question 12
            /*
             * 12. Get a distinct list of all product categories
             */
            Header("Question 12");
            var categoriesList = ProductList
                .Select(p => p.Category)
                .Distinct();
            foreach (var category in categoriesList)
            {
                Console.WriteLine(category);
            }
            Separator();
            #endregion

            #region Question 13
            /*
               * 13. find product IDs that are in setA but NOT in setB
               *     int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
               *     int[] setB = { 3, 6, 9, 12, 15, 13 };
               */
            Header("Question 13");
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };

            var aOnly = setA.Except(setB);
            Console.WriteLine("IDs in setA but not in setB:");
            foreach (var id in aOnly)
            {
                Console.Write($"{id} ");
            }
            Separator();
            #endregion

            #region Question 14
            /*
             * 14. Find countries that appear in list1 but NOT in list2 (case-insensitive).
             *     string[] list1 = { "Germany", "France", "UK", "Spain" };
             *     string[] list2 = { "france", "SPAIN", "Italy" };
             */
            Header("Question 14");
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };
            var list1Not2 = list1.Except(list2, StringComparer.OrdinalIgnoreCase);
            Console.WriteLine("Countries in list1 but not in list2:");
            foreach (var country in list1Not2)
            {
                Console.WriteLine(country);
            }
            Separator();
            #endregion

            #region Question 15
            /*
             * 15. Build a Dictionary<int, Product> keyed by ProductID. 
             *     Then retrieve and print the product with ID = 18.
             */
            Header("Question 15");
            var productDictionary = ProductList
                .ToDictionary(p => p.ProductID);
            productDictionary.TryGetValue(18, out var productWithId18);
            if (productWithId18 != null)
            {
                Console.WriteLine($"Product with ID 18: {productWithId18.ProductName} - {productWithId18.UnitPrice} EGP");
            }
            else
            {
                Console.WriteLine("Product with ID 18 not found.");
            }
            Separator();
            #endregion

            #region Question 16
            /*
             * 16. Get the first product whose price is greater than 50.
             */
            Header("Question 16");
            // I am sure there is a product above 50, so I will use First()
            var firstProductAbove50 = ProductList
                .First(p => p.UnitPrice > 50);
            Console.WriteLine($"Result: {firstProductAbove50}");
            Separator();
            #endregion

            #region Question 17
            /*
             * 17. Try to get the first product with a price > 500. 
             *     It returns null instead of throwing.
             */
            Header("Question 17");
            var firstProductAbove50Safe = ProductList
                .FirstOrDefault(p => p.UnitPrice > 500);
            Console.WriteLine($"Result: {firstProductAbove50Safe}");
            Separator();
            #endregion

            #region Question 18
            /*
             * 18. Generate a multiplication table row for 7
             */
            Header("Question 18");
            var multiplication = Enumerable.Range(1, 9)
                .Select(r => $"{r} * 7 = {r * 7}");
            foreach (var item in multiplication)
            {
                Console.WriteLine(item);
            }
            Separator();
            #endregion

            #region Question 19
            /*
             * 19. Generate even numbers between 1 and 30.
             */
            Header("Question 19");
            var evenNumbers = Enumerable.Range(1, 30)
                .Where(n => n % 2 == 0);
            foreach (var number in evenNumbers)
            {
                Console.Write($"{ number} ");
            }
            Console.WriteLine();
            Separator();
            #endregion

            #region Question 20
            /*
             * 20. Concatenate the first 3 product names with the first 3
             *     customer company names into a single sequence.
             */

            Header("Question 20");
            var first3Products = ProductList
                .Take(3)
                .Select(p => p.ProductName);
            var first3Customers = CustomerList
                .Take(3)
                .Select(c => c.CompanyName);
            var result = first3Products.Concat(first3Customers);
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine();
            Separator();
            #endregion

            #region Question 21
            /*
             * 21. Pair each product with a customer (by position) and produce
             *     a string "ProductName sold to CompanyName".
             */
            Header("Question 21");
            var zipped = ProductList
                .Zip(CustomerList, (p, c) => $"{p.ProductName} sold to {c.CompanyName}");
            foreach (var item in zipped)
            {
                Console.WriteLine(item);
            }
            #endregion
        }
    }
}
