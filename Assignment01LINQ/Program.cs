using System.Threading;
using static Assignment01LINQ.ListGenerator;
namespace Assignment01LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region LINQ - Aggregate Operators

            #region 1.Uses Count to get the number of odd numbers in the array
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            ////5 ,1 ,3 ,9 ,7
            //var oddCount = Arr.Count(n => n % 2 != 0);

            //Console.WriteLine(oddCount);
            #endregion

            #region 2. Return a list of customers and how many orders each has.
            //var customerOrders = CustomerList.Select(C => new { C.CustomerName, CustomerOrders = C.Orders.Count() });
            //foreach (var item in customerOrders)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 3.Return a list of categories and how many products each has
            ////var categoriesProducts = ProductList.Select(p => new {p.Category , productCount = p.})
            //var categoriesProducts = from p in ProductList
            //                         group p by p.Category into g
            //                         select new { Category = g.Key, productCount = g.Count() };

            //foreach (var item in categoriesProducts)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region 4.Get the total of the numbers in an array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var totalNumbers = Arr.Sum();

            //Console.WriteLine(totalNumbers);
            #endregion

            #region 5.Get the total number of characters of all words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //string name = "dictionary_english.txt";
            //string[] words = name.Select(c => c.ToString()).ToArray();
            ////foreach (var item in words)
            ////{
            ////    Console.WriteLine(item);
            ////}

            //var countOfChar = words.SelectMany(c => c).Count();

            //Console.WriteLine(countOfChar);
            #endregion

            #region 9.Get the total units in stock for each product category.
            //var totalStockPerCategory = from p in ProductList
            //                            group p by p.Category into g
            //                            select new {Category = g.Key, StockCount = g.Sum(p => p.UnitsInStock) };

            //foreach (var item in totalStockPerCategory)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 10.Get the cheapest price among each category's products
            //var cheapestPrice = ProductList.GroupBy(p => p.Category).
            //    Select(s => new { category = s.Key, MinPrice = s.Min(p => p.UnitPrice) });

            //foreach (var item in cheapestPrice)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 11.Get the products with the cheapest price in each category (Use Let)
            //var cheapestProducts = from p in ProductList
            //                       group p by p.Category into g
            //                       let minPrice = g.Min(x => x.UnitPrice)
            //                       from p in g
            //                       where p.UnitPrice == minPrice
            //                       select new { Category= g.Key, p.ProductName, p.UnitPrice };

            //foreach (var item in cheapestProducts)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 12.Get the most expensive price among each category's products.
            // var maxPrice = ProductList
            //.GroupBy(p => p.Category)
            //.Select(s => new { Category = s.Key, MaxPrice = s.Max(p => p.UnitPrice) });

            // foreach (var item in maxPrice)
            // {
            //     Console.WriteLine(item);
            // }
            #endregion

            #region 13.Get the products with the most expensive price in each category.
            //var expensiveProducts = from p in ProductList
            //                        group p by p.Category into g
            //                        let max = g.Max(x => x.UnitPrice)
            //                        from p in g
            //                        where p.UnitPrice == max
            //                        select new {Category = g.Key, p.ProductName, p.UnitPrice };

            //foreach (var item in expensiveProducts)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 14.Get the average price of each category's products.
            //var avgPrice = ProductList.GroupBy(p => p.Category)
            //                .Select(g => new { Category= g.Key, AvgPrice = g.Average(p => p.UnitPrice) });

            //foreach (var item in avgPrice)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion
            #endregion

            #region LINQ - Ordering Operators

            #region 1.Sort a list of products by name

            //var productSortByName = ProductList.OrderBy(p => p.ProductName);

            //foreach (var item in productSortByName)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region 2.Uses a custom comparer to do a case-insensitive sort of the words in an array.
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var sort = Arr.OrderBy(c => c, new StringComper());

            //foreach (var item in sort)
            //{
            //    Console.WriteLine(item);   
            //}
            #endregion

            #region 3. Sort a list of products by units in stock from highest to lowest.
            //var listSort = ProductList.OrderByDescending(p => p.UnitsInStock);

            //foreach (var item in listSort) 
            //      Console.WriteLine(item);
            #endregion

            #region 4.Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};

            //var sort = Arr.OrderBy(x => x.Length).ThenBy(x => x);

            //foreach (var item in sort)
            //    Console.WriteLine(item);
            #endregion

            #region 5.Sort first by-word length and then by a case-insensitive sort of the words in an array.
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var sort = Arr.OrderBy(p => p.Length).ThenBy(p => p, new StringComper());

            //foreach (var item in sort)
            //    Console.WriteLine(item);
            #endregion

            #region 6.Sort a list of products, first by category, and then by unit price, from highest to lowest.
            //var sort = ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);

            //foreach (var item in sort)
            //    Console.WriteLine(item);
            #endregion

            #region 7.Sort first by-word length and then by a case-insensitive descending sort of the words in an array.
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var sort = Arr.OrderBy(p => p.Length).ThenByDescending(p => p, new StringComper());

            //foreach (var item in sort)
            //    Console.WriteLine(item);
            #endregion

            #region 8.Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};

            //var secondIsI = Arr.Where(p => p[1] == 'i');

            //foreach (var item in secondIsI)
            //    Console.WriteLine(item);
            #endregion
            #endregion

            #region LINQ – Transformation Operators

            #region 1.Return a sequence of just the names of a list of products.
            //var productName = ProductList.Select(p => p.ProductName);

            //foreach (var item in productName)
            //    Console.WriteLine(item);
            #endregion

            #region 2.Produce a sequence of the uppercase and lowercase versions of each word in the original array (Anonymous Types).
            //String[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            //var upperLower = words.Select(x => new {Upper = x.ToUpper() , Lower = x.ToLower()});

            //foreach (var item in upperLower)
            //    Console.WriteLine(item);
            #endregion

            #region 3. Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.
            // var productsPrice = ProductList
            //.Select(p => new { p.ProductID, p.ProductName, p.UnitPrice });

            // foreach (var item in productsPrice)
            //     Console.WriteLine(item);
            #endregion

            #region 4. Determine if the value of int in an array matches their position in the array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var InPosition = Arr.Select((p, i) => new { p, Match = p == i });

            //foreach (var item in InPosition)
            //    Console.WriteLine(item);
            #endregion

            #region 5. Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };

            //var lessThan = from a in numbersA
            //               from b in numbersB
            //               where a < b
            //               select new { a ,b };

            //foreach (var item in lessThan)
            //    Console.WriteLine($"{item.a} Is Less Than {item.b}");
            #endregion

            #region 6.Select all orders where the order total is less than 500.00.
            //var lessThan500 = CustomerList.SelectMany(c => c.Orders).Where(t => t.Total < 500);

            //foreach (var item in lessThan500)
            //    Console.WriteLine(item);
            #endregion

            #region 7.Select all orders where the order was made in 1998 or later.

            //var orderIn1998OrLater = CustomerList.SelectMany(c => c.Orders).Where(o => o.OrderDate.Year >= 1998);

            //foreach (var item in orderIn1998OrLater)
            //    Console.WriteLine(item);
            #endregion
            #endregion
        }
    }
}
