using Assignment02LINQ.Data;
using System.Reflection.Metadata;
using static Assignment02LINQ.Data.ListGenerator;
namespace Assignment02LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region LINQ - Aggregate Operators

            #region 1.Get the total units in stock for each product category.
            //var result = ProductsList.GroupBy(p => p.Category).Select(p => new {Category = p.Key ,UnitsInStock = p.Sum( p => p.UnitsInStock)});

            //result = from p in ProductsList
            //         group p by p.Category 
            //         into g
            //         select new { Category = g.Key, UnitsInStock = g.Sum(p => p.UnitsInStock) };

            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region  2.Get the cheapest price among each category's products
            //var result = ProductsList.GroupBy(p => p.Category).Select(p => new { Category = p.Key, CheapestPrice = p.Min(p => p.UnitPrice) });

            //result = from p in ProductsList
            //         group p by p.Category
            //         into c
            //         select new { Category = g.Key, CheapestPrice = g.Min(p => p.UnitPrice) };

            //foreach (var item in result)
            //    Console.WriteLine(item);


            #endregion

            #region 3.Get the products with the cheapest price in each category(Use Let)
            //var result = from p in ProductsList 
            //let g = 

            #endregion

            #region 4.Get the most expensive price among each category's products.
            //var result = from p in ProductsList
            //             group p by p.Category
            //             into g
            //             select new { Category = g.Key, ExpensivePrice = g.Max(p => p.UnitPrice) };

            //result = ProductsList.GroupBy(p => p.Category, (k, p) => new { Category = k, ExpensivePrice = p.Max(p => p.UnitPrice) });

            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region   5.Get the products with the most expensive price in each category.
            //var result = ProductsList.GroupBy(p => p.Category , (k , p) => new { Category = k  , product = p.MaxBy(p => p.UnitPrice)});

            //result = from p in ProductsList
            //         group p by p.Category
            //         into c
            //         select new { Category = c.Key, product = c.MaxBy(p => p.UnitPrice) };

            //foreach (var item in result)
            //    Console.WriteLine($"{item.Category} \n{item.product}\n");

            #endregion

            #region  6.Get the average price of each category's products.
            //var result = ProductsList.GroupBy(p => p.Category , (k , p) => new { Category  = k , AvgPrice = p.Average(p => p.UnitPrice)}  );


            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion



            #endregion

            #region LINQ - Set Operators

            #region 1.Find the unique Category names from Product List
            //var result = ProductsList.Select(p => p.Category).Distinct();

            //foreach (var item in result) 
            //    Console.WriteLine(item);

            #endregion

            #region  2.Produce a Sequence containing the unique first letter from both product and customer names.
            ////var result = ProductsList.Concat(CustomersList);
            //var result = ProductsList.Select(p => p.ProductName[0]).Concat(CustomersList.Select(p => p.CustomerName[0])).Distinct();
            ////var result = ProductsList.Select(p => p.ProductName[0]).Concat(CustomersList.Select(p => p.CustomerName[0]));


            //Console.WriteLine(result.Count());
            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region 3.Create one sequence that contains the common first letter from both product and customer names.
            //var result = ProductsList.Select(p => p.ProductName[0]).Intersect(CustomersList.Select(c => c.CustomerName[0]));

            //foreach (var item in result)
            //    Console.WriteLine(item);

            #endregion

            #region 4.Create one sequence that contains the first letters of product names that are not also first letters of customer names.

            //var result = ProductsList.Select(p => p.ProductName[0]).Except(CustomersList.Select(c => c.CustomerName[0]));

            //foreach (var item in result)
            //    Console.WriteLine(item);
            #endregion

            #region 5.Create one sequence that contains the last Three Characters in each name of all customers and products, including any duplicates
            //var result = ProductsList.Select(p => p.ProductName.TakeLast(3)).Concat(CustomersList.Select(c => c.CustomerName.TakeLast(3)));

            ////var test = ProductsList.Select(p => p.ProductName.TakeLast(3));

            ////int i = 0;
            ////foreach (var item in test)
            ////{
            ////    Console.WriteLine(ProductsList[i].ProductName);
            ////    foreach (var item1 in item)
            ////    {
            ////        Console.WriteLine(item1);
            ////    }
            ////    i++;
            ////    Console.WriteLine();
            ////}

            //foreach (var item in result)
            //{
            //    foreach (var item1 in item)
            //    {
            //        Console.WriteLine(item1);
            //    }
            //}

            #endregion

            #endregion

            #region LINQ - Partitioning Operators

            #region 1.Get the first 3 orders from customers in Washington

            //var result = CustomersList.Where(c => c.Region == "WA").SelectMany(c => c.Orders).Take(3);


            //foreach (var item in result)
            //    Console.WriteLine(item);


            #endregion

            #region 2.Get all but the first 2 orders from customers in Washington.

            //var result = CustomersList.Where(c => c.Region == "WA").SelectMany(c => c.Orders).Skip(2);


            //foreach (var item in result)
            //    Console.WriteLine(item);

            #endregion

            #region 3.Return elements starting from the beginning of the array until a number is hit that is less than its position in the array.
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = numbers.TakeWhile((n, index) => n >= index); 

            //foreach (var item in result)
            //    Console.WriteLine(item);


            #endregion

            #region  4.Get the elements of the array starting from the first element divisible by 3.
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = numbers.SkipWhile(n => n % 3 != 0);

            //foreach (var item in result)
            //    Console.WriteLine(item);


            #endregion

            #region 5.Get the elements of the array starting from the first element less than its position.

            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = numbers.SkipWhile((n, index) => n > index);

            //foreach (var item in result)
            //    Console.WriteLine(item);


            #endregion

            #endregion

            #region LINQ - Quantifiers

            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //foreach (var item in words)
            //    Console.WriteLine(item);


            #region 1.Determine if any of the words in dictionary_english.txt(Read dictionary_english.txt into Array of String First) contain the substring 'ei'.

            //bool result = words.Any(w => w.Contains("ei"));

            //Console.WriteLine(result);

            #endregion

            #region 2.Return a grouped a list of products only for categories that have at least one product that is out of stock.

            ////var result = ProductsList.GroupBy(p => p.Category).Where(p => p.Any(p => p.UnitsInStock == 0)).Select((k , p) => new { Category = k.Key, Product = p });


            //var result = from p in ProductsList
            //             group p by p.Category
            //             into g
            //             where g.Any(g => g.UnitsInStock == 0)
            //             select new { Category = g.Key, Products = g };

            // result = ProductsList.GroupBy(p => p.Category)
            //            .Where(g => g.Any(x => x.UnitsInStock == 0))
            //            .Select(g => new { Category = g.Key, Products = g });
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.Category);
            //    foreach (var item1 in item.Products)
            //    {
            //        Console.WriteLine(item1);
            //    }
            //    Console.WriteLine();

            //}


            #endregion

            #region 3.Return a grouped a list of products only for categories that have all of their products in stock.
            //var result = ProductsList.GroupBy(p => p.Category).Where(p => p.All(p => p.UnitsInStock > 0));

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.Key);
            //    foreach (var item1 in item)
            //    {
            //        Console.WriteLine(item1);
            //    }
            //    Console.WriteLine();

            //}

            #endregion

            #endregion

            #region LINQ – Grouping Operators

            #region 1.Use group by to partition a list of numbers by their remainder when divided by 5
            //List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };

            //var result = from n in numbers
            //             group n by n % 5
            //             into g
            //             select new { g.Key, Numbers = g };

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"Numbers With a Remainder {item.Key} When Divided by 5 :");
            //    foreach (var item1 in item.Numbers)
            //    {
            //        Console.WriteLine(item1);
            //    }
            //    Console.WriteLine();

            //}


            #endregion

            #region 2.Uses group by to partition a list of words by their first letter.Use dictionary_english.txt for Input
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //var result = words.GroupBy(w => w[0] , ( k , w) => new {k , Words = w});

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"The Char : {item.k} ");
            //    foreach (var item1 in item.Words)
            //    {
            //        Console.WriteLine(item1);
            //    }
            //    Console.WriteLine();

            //}



            #endregion

            #region 3.Consider this Array as an Input
            //Use Group By with a custom comparer that matches words that are consists of the same Characters Together
            //string[] Arr = { "from", "salt", "earn", " last", "near", "form" };

            //var result = Arr.GroupBy( p => p ,EqualityComparer<string>.
            //    Create( (x,y)  => x?.ToCharArray().Order().Equals(y?.ToCharArray().Order()) ?? false ,  (obj) => obj.Order().GetHashCode() ) );


            //string word1 = "dcsba";
            //string word2 = "dasbc";


          

            //var word1Char = word1.ToCharArray().OrderBy(c => c).ToArray();
            //var word2Char = word2.ToCharArray().OrderBy(c => c).ToArray();

            //bool result1 = word1Char.Equals(word2Char);
            //Console.WriteLine(result1);

            //foreach (var item in word1Char)
            //    Console.WriteLine(item);
            //Console.WriteLine();
            //foreach (var item in word2Char)
            //    Console.WriteLine(item);


            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.Key);
            //    foreach (var item1 in item)
            //    {
            //        Console.WriteLine(item1);
            //    }
            //    Console.WriteLine();

            //}


            #endregion

            #endregion

        }
    }
}
