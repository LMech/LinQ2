using LinQ_2.Data;
using static LinQ_2.ListGenerator;
namespace LinQ_2
{
    public class AnagramEqualityComparer : IEqualityComparer<string>
    {
        public bool Equals(string x, string y)
        {
            if (x == null || y == null) return false;
            return String.Concat(x.OrderBy(c => c)) == String.Concat(y.OrderBy(c => c));
        }

        public int GetHashCode(string obj)
        {
            return String.Concat(obj.OrderBy(c => c)).GetHashCode();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("LINQ Assignment 02 Solutions\n");

            // LINQ - Element Operators
            Console.WriteLine("=== LINQ - Element Operators ===");

            // 1. Get first Product out of Stock
            Console.WriteLine("1. First product out of stock:");
            var firstOutOfStock = ListGenerator.ProductList.FirstOrDefault(p => p.UnitsInStock == 0);
            Console.WriteLine($"   {firstOutOfStock?.ProductName ?? "None"}");

            // 2. Return the first product whose Price > 1000, unless there is no match, in which case null is returned
            Console.WriteLine("\n2. First product with price > 1000:");
            var expensiveProduct = ListGenerator.ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            Console.WriteLine($"   {expensiveProduct?.ProductName ?? "None found"}");

            // 3. Retrieve the second number greater than 5
            Console.WriteLine("\n3. Second number greater than 5:");
            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var secondGreaterThan5 = numbers.Where(n => n > 5).Skip(1).FirstOrDefault();
            Console.WriteLine($"   {secondGreaterThan5}");

            // LINQ - Aggregate Operators
            Console.WriteLine("\n=== LINQ - Aggregate Operators ===");

            // 1. Uses Count to get the number of odd numbers in the array
            Console.WriteLine("1. Count of odd numbers:");
            var oddCount = numbers.Count(n => n % 2 == 1);
            Console.WriteLine($"   {oddCount}");

            // 2. Return a list of customers and how many orders each has
            Console.WriteLine("\n2. Customers and their order counts (first 5):");
            var customerOrderCounts = from c in ListGenerator.CustomerList
                                      select new { CustomerName = c.CustomerName, OrderCount = c.Orders?.Length ?? 0 };
            foreach (var item in customerOrderCounts.Take(5))
                Console.WriteLine($"   {item.CustomerName}: {item.OrderCount} orders");

            // 3. Return a list of categories and how many products each has
            Console.WriteLine("\n3. Categories and product counts:");
            var categoryCounts = from p in ListGenerator.ProductList
                                 group p by p.Category into g
                                 select new { Category = g.Key, ProductCount = g.Count() };
            foreach (var item in categoryCounts)
                Console.WriteLine($"   {item.Category}: {item.ProductCount} products");

            // 4. Get the total of the numbers in an array
            Console.WriteLine("\n4. Total of numbers in array:");
            var total = numbers.Sum();
            Console.WriteLine($"   {total}");

            // 5-8. Dictionary operations (simulated since file not provided)
            Console.WriteLine("\n5-8. Dictionary operations (simulated with sample words):");
            string[] sampleWords = { "apple", "banana", "cherry", "date", "elderberry", "fig", "grape", "watermelon" };
            Console.WriteLine($"   Total characters: {sampleWords.Sum(w => w.Length)}");
            Console.WriteLine($"   Shortest word length: {sampleWords.Min(w => w.Length)}");
            Console.WriteLine($"   Longest word length: {sampleWords.Max(w => w.Length)}");
            Console.WriteLine($"   Average word length: {sampleWords.Average(w => w.Length):F2}");

            // 9. Get the total units in stock for each product category
            Console.WriteLine("\n9. Total units in stock by category:");
            var totalUnitsByCategory = from p in ListGenerator.ProductList
                                       group p by p.Category into g
                                       select new { Category = g.Key, TotalUnits = g.Sum(x => x.UnitsInStock) };
            foreach (var item in totalUnitsByCategory)
                Console.WriteLine($"   {item.Category}: {item.TotalUnits} units");

            // 10. Get the cheapest price among each category's products
            Console.WriteLine("\n10. Cheapest price by category:");
            var cheapestByCategory = from p in ListGenerator.ProductList
                                     group p by p.Category into g
                                     select new { Category = g.Key, CheapestPrice = g.Min(x => x.UnitPrice) };
            foreach (var item in cheapestByCategory)
                Console.WriteLine($"   {item.Category}: {item.CheapestPrice:C}");

            // 11. Get the products with the cheapest price in each category (Use Let)
            Console.WriteLine("\n11. Products with cheapest price in each category (using let):");
            var cheapestProductsByCategory = from p in ListGenerator.ProductList
                                             group p by p.Category into g
                                             let minPrice = g.Min(x => x.UnitPrice)
                                             select new
                                             {
                                                 Category = g.Key,
                                                 Products = g.Where(x => x.UnitPrice == minPrice)
                                             };
            foreach (var categoryGroup in cheapestProductsByCategory)
            {
                Console.WriteLine($"   {categoryGroup.Category}:");
                foreach (var product in categoryGroup.Products)
                    Console.WriteLine($"     {product.ProductName} - {product.UnitPrice:C}");
            }

            // 12. Get the most expensive price among each category's products
            Console.WriteLine("\n12. Most expensive price by category:");
            var mostExpensiveByCategory = from p in ListGenerator.ProductList
                                          group p by p.Category into g
                                          select new { Category = g.Key, MostExpensivePrice = g.Max(x => x.UnitPrice) };
            foreach (var item in mostExpensiveByCategory)
                Console.WriteLine($"   {item.Category}: {item.MostExpensivePrice:C}");

            // 13. Get the products with the most expensive price in each category
            Console.WriteLine("\n13. Products with most expensive price in each category:");
            var mostExpensiveProductsByCategory = from p in ListGenerator.ProductList
                                                  group p by p.Category into g
                                                  let maxPrice = g.Max(x => x.UnitPrice)
                                                  select new
                                                  {
                                                      Category = g.Key,
                                                      Products = g.Where(x => x.UnitPrice == maxPrice)
                                                  };
            foreach (var categoryGroup in mostExpensiveProductsByCategory)
            {
                Console.WriteLine($"   {categoryGroup.Category}:");
                foreach (var product in categoryGroup.Products)
                    Console.WriteLine($"     {product.ProductName} - {product.UnitPrice:C}");
            }

            // 14. Get the average price of each category's products
            Console.WriteLine("\n14. Average price by category:");
            var averagePriceByCategory = from p in ListGenerator.ProductList
                                         group p by p.Category into g
                                         select new { Category = g.Key, AveragePrice = g.Average(x => x.UnitPrice) };
            foreach (var item in averagePriceByCategory)
                Console.WriteLine($"   {item.Category}: {item.AveragePrice:C}");

            // LINQ - Set Operators
            Console.WriteLine("\n=== LINQ - Set Operators ===");

            // 1. Find the unique Category names from Product List
            Console.WriteLine("1. Unique category names:");
            var uniqueCategories = ListGenerator.ProductList.Select(p => p.Category).Distinct();
            foreach (var category in uniqueCategories)
                Console.WriteLine($"   {category}");

            // 2. Produce a Sequence containing the unique first letter from both product and customer names
            Console.WriteLine("\n2. Unique first letters from product and customer names:");
            var productFirstLetters = ListGenerator.ProductList.Select(p => p.ProductName[0]);
            var customerFirstLetters = ListGenerator.CustomerList.Select(c => c.CustomerName[0]);
            var uniqueFirstLetters = productFirstLetters.Union(customerFirstLetters).OrderBy(c => c);
            foreach (var letter in uniqueFirstLetters)
                Console.WriteLine($"   {letter}");

            // 3. Create one sequence that contains the common first letter from both product and customer names
            Console.WriteLine("\n3. Common first letters between products and customers:");
            var commonFirstLetters = productFirstLetters.Intersect(customerFirstLetters).OrderBy(c => c);
            foreach (var letter in commonFirstLetters)
                Console.WriteLine($"   {letter}");

            // 4. Create one sequence that contains the first letters of product names that are not also first letters of customer names
            Console.WriteLine("\n4. Product first letters not in customer names:");
            var productOnlyLetters = productFirstLetters.Except(customerFirstLetters).Distinct().OrderBy(c => c);
            foreach (var letter in productOnlyLetters)
                Console.WriteLine($"   {letter}");

            // 5. Create one sequence that contains the last Three Characters in each name of all customers and products, including any duplicates
            Console.WriteLine("\n5. Last three characters of all names (first 10):");
            var productLastThree = ListGenerator.ProductList.Select(p => p.ProductName.Length >= 3 ? p.ProductName.Substring(p.ProductName.Length - 3) : p.ProductName);
            var customerLastThree = ListGenerator.CustomerList.Select(c => c.CustomerName.Length >= 3 ? c.CustomerName.Substring(c.CustomerName.Length - 3) : c.CustomerName);
            var allLastThree = productLastThree.Concat(customerLastThree);
            foreach (var lastThree in allLastThree.Take(10))
                Console.WriteLine($"   {lastThree}");

            // LINQ - Partitioning Operators
            Console.WriteLine("\n=== LINQ - Partitioning Operators ===");

            // 1. Get the first 3 orders from customers in Washington
            Console.WriteLine("1. First 3 orders from Washington customers:");
            var washingtonOrders = from c in ListGenerator.CustomerList
                                   where c.Region == "WA"
                                   from o in c.Orders ?? new Order[0]
                                   orderby o.OrderDate
                                   select new { CustomerName = c.CustomerName, o.OrderID, o.OrderDate };
            foreach (var order in washingtonOrders.Take(3))
                Console.WriteLine($"   {order.CustomerName}: Order {order.OrderID} on {order.OrderDate.ToShortDateString()}");

            // 2. Get all but the first 2 orders from customers in Washington
            Console.WriteLine("\n2. All but first 2 orders from Washington customers:");
            foreach (var order in washingtonOrders.Skip(2).Take(5))
                Console.WriteLine($"   {order.CustomerName}: Order {order.OrderID} on {order.OrderDate.ToShortDateString()}");

            // 3. Return elements starting from the beginning of the array until a number is hit that is less than its position in the array
            Console.WriteLine("\n3. Elements until number < position:");
            var elementsUntilCondition = numbers.TakeWhile((n, index) => n >= index);
            Console.WriteLine($"   [{string.Join(", ", elementsUntilCondition)}]");

            // 4. Get the elements of the array starting from the first element divisible by 3
            Console.WriteLine("\n4. Elements starting from first divisible by 3:");
            var elementsFromDivisibleBy3 = numbers.SkipWhile(n => n % 3 != 0);
            Console.WriteLine($"   [{string.Join(", ", elementsFromDivisibleBy3)}]");

            // 5. Get the elements of the array starting from the first element less than its position
            Console.WriteLine("\n5. Elements starting from first element < position:");
            var elementsFromLessPosition = numbers.SkipWhile((n, index) => n >= index);
            Console.WriteLine($"   [{string.Join(", ", elementsFromLessPosition)}]");

            // LINQ - Quantifiers
            Console.WriteLine("\n=== LINQ - Quantifiers ===");

            // 1. Determine if any of the words contain the substring 'ei'
            Console.WriteLine("1. Any words contain 'ei' (simulated):");
            string[] testWords = { "receive", "believe", "science", "friend", "weird" };
            var containsEi = testWords.Any(w => w.Contains("ei"));
            Console.WriteLine($"   {containsEi}");

            // 2. Return a grouped list of products only for categories that have at least one product that is out of stock
            Console.WriteLine("\n2. Categories with at least one out-of-stock product:");
            var categoriesWithOutOfStock = from p in ListGenerator.ProductList
                                           group p by p.Category into g
                                           where g.Any(x => x.UnitsInStock == 0)
                                           select new { Category = g.Key, Products = g };
            foreach (var categoryGroup in categoriesWithOutOfStock)
            {
                Console.WriteLine($"   {categoryGroup.Category}:");
                foreach (var product in categoryGroup.Products.Where(p => p.UnitsInStock == 0))
                    Console.WriteLine($"     {product.ProductName} (Out of Stock)");
            }

            // 3. Return a grouped list of products only for categories that have all of their products in stock
            Console.WriteLine("\n3. Categories with all products in stock:");
            var categoriesAllInStock = from p in ListGenerator.ProductList
                                       group p by p.Category into g
                                       where g.All(x => x.UnitsInStock > 0)
                                       select new { Category = g.Key, ProductCount = g.Count() };
            foreach (var categoryGroup in categoriesAllInStock)
                Console.WriteLine($"   {categoryGroup.Category}: {categoryGroup.ProductCount} products");

            // LINQ - Grouping Operators
            Console.WriteLine("\n=== LINQ - Grouping Operators ===");

            // 1. Use group by to partition a list of numbers by their remainder when divided by 5
            Console.WriteLine("1. Numbers grouped by remainder when divided by 5:");
            List<int> numbersList = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            var groupedByRemainder = from n in numbersList
                                     group n by n % 5 into g
                                     select new { Remainder = g.Key, Numbers = g };
            foreach (var group in groupedByRemainder)
            {
                Console.WriteLine($"   Numbers with remainder {group.Remainder}: [{string.Join(", ", group.Numbers)}]");
            }

            // 2. Uses group by to partition a list of words by their first letter (simulated)
            Console.WriteLine("\n2. Words grouped by first letter (simulated):");
            string[] dictionaryWords = { "apple", "banana", "cherry", "apricot", "blueberry", "coconut", "avocado" };
            var groupedByFirstLetter = from w in dictionaryWords
                                       group w by w[0] into g
                                       orderby g.Key
                                       select new { FirstLetter = g.Key, Words = g };
            foreach (var group in groupedByFirstLetter)
            {
                Console.WriteLine($"   {group.FirstLetter}: [{string.Join(", ", group.Words)}]");
            }

            // 3. Group words that consist of the same characters (anagrams)
            Console.WriteLine("\n3. Words grouped by same characters (anagrams):");
            string[] anagramWords = { "from", "salt", "earn", "last", "near", "form" };
            var groupedByAnagram = anagramWords.GroupBy(w => w, new AnagramEqualityComparer());
            foreach (var group in groupedByAnagram)
            {
                if (group.Count() > 1)
                {
                    Console.WriteLine($"   Anagram group: [{string.Join(", ", group)}]");
                }
            }
        }
    }
}
