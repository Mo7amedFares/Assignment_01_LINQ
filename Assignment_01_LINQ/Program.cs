using System.Collections;
using System.Numerics;
using System.Runtime.ConstrainedExecution;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using System.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment_01_LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<clsProducts> products = new List<clsProducts>()
            {
                new clsProducts() { Name = "Laptop", Category = "Electronics", Price = 1000, UnitsInStock = 5 },
                new clsProducts { Name = "Mouse", Category = "Electronics", Price = 50, UnitsInStock = 0 },
                new clsProducts { Name = "Shirt", Category = "Clothes", Price = 200, UnitsInStock = 20 },
                new clsProducts { Name = "Pants", Category = "Clothes", Price = 300, UnitsInStock = 15 },
                new clsProducts { Name = "Bread", Category = "Food", Price = 10, UnitsInStock = 50 }
            };

            //1.Find all products that are out of stock.

            var outOfStockProducts = products.Where(p => p.UnitsInStock == 0);
            foreach (var product in outOfStockProducts)
            {
                Console.WriteLine($"Out of Stock: {product.Name}");
            }
            Console.WriteLine("--------------------------------------------------------");




            //2.Find all products that are in stock and cost more than 3.00 per unit.

            var StockAndCost = products.Where(p => p.UnitsInStock > 0 && p.Price > 3.0m);
            foreach (var product in StockAndCost)
            {
                Console.WriteLine($"In Stock and Costly: {product.Name} , {product.UnitsInStock} , {product.Price}");
            }
            Console.WriteLine("--------------------------------------------------------");


            //3.Returns digits whose name is shorter than their value.


            System.String[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var SizeNameShorterThanSizeDigit = Arr.Where((word, index) => word.Length < index);

            foreach (var word in SizeNameShorterThanSizeDigit)
            {
                Console.WriteLine($"Word with length shorter to its index: {word}");
            }
            Console.WriteLine("--------------------------------------------------------");


            //1.Get first Product out of Stock

            try
            {
                var FirstProductOutOfSock = products.First(p => p.UnitsInStock == 0);
                Console.WriteLine($"First Product Out Of Sock is: {FirstProductOutOfSock.Name}");
            }
            catch (Exception)
            {

                Console.WriteLine("Not Found Product Out of Sock");
            }
            Console.WriteLine("--------------------------------------------------------");


            //2.Return the first product whose Price > 1000, unless there is no match, in which case null is returned.

            clsProducts FirstProductsPriceEqule100OrNull = products.FirstOrDefault(p => p.Price > 1000);

            Console.WriteLine($"first product whose Price > 1000, unless there is no match, in which case null is returned is: {FirstProductsPriceEqule100OrNull}");

            Console.WriteLine("--------------------------------------------------------");

            //3.Retrieve the second number greater than 5
            int[] Arr2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            int SecondNumberGreaterThan5 = Arr2.Where(n => n > 5).Skip(1).FirstOrDefault();
            Console.WriteLine($"Retrieve the second number greater than 5 is: {SecondNumberGreaterThan5}");
            Console.WriteLine("--------------------------------------------------------");

            //LINQ - Aggregate Operators
            //1.Uses Count to get the number of odd numbers in the array

            int countOddNumbers = Arr2.Count(n => (n & 1) == 1);
            Console.WriteLine($"Count Odd Numbers is: {countOddNumbers}");
            Console.WriteLine("--------------------------------------------------------");



            var customers = new List<Customer>
            {
                new Customer
                {
                    Name = "Ali",
                    Orders = new List<Order>
                    {
                        new Order { OrderID = 1, Total = 200 },
                        new Order { OrderID = 2, Total = 500 }
                    }
                },
                new Customer
                {
                    Name = "Ahmed",
                    Orders = new List<Order>
                    {
                        new Order { OrderID = 3, Total = 1000 }
                    }
                },
                new Customer
                {
                    Name = "Sara",
                    Orders = new List<Order>()
                }
            };

            //2.Return a list of customers and how many orders each has.
            var CostumersAndCountOfOrders = customers.Select(customers => new
            {
                CustomerName = customers.Name,
                CountOfOrders = customers.Orders.Count
            });

            foreach (var item in CostumersAndCountOfOrders)
            {
                Console.WriteLine($"Customer Name: {item.CustomerName} , Count Of Orders: {item.CountOfOrders}");
            }
            Console.WriteLine("--------------------------------------------------------");

            //3.Return a list of categories and how many products each has

            var CategoryGroupAndCountOfProducts = products.GroupBy(p => p.Category).Select(g => new
            {
                Category = g.Key,
                ProductCount = g.Count()
            });

            foreach (var item in CategoryGroupAndCountOfProducts)
            {
                Console.WriteLine($"Catogory: {item.Category} , ProductCount: {item.ProductCount}");
            }

            Console.WriteLine("--------------------------------------------------------");

            //4.Get the total of the numbers in an array.
            int[] Arr3 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            Console.WriteLine($"Total of The Numbers in an Array is: {Arr3.Sum()}");
            Console.WriteLine("--------------------------------------------------------");

            string[] words = {
                "apple",
                "banana",
                "cat",
                "elephant",
                "dog",
                "computer",
                "hi",
                "programming"
            };


            //5.Get the total number of characters of all words

            int TotalCharactersInWords = words.Sum(word => word.Length);
            Console.WriteLine($"Total Characters In Words is: {TotalCharactersInWords}");
            Console.WriteLine("--------------------------------------------------------");
            //6. Get the length of the shortest word 
            int LengthOfShortestWord = words.Min(word => word.Length);
            Console.WriteLine($"Length Of Shortest Word is: {LengthOfShortestWord}");
            Console.WriteLine("--------------------------------------------------------");

            //7. Get the length of the longest word
            int lengthOfLongestWord = words.Max(word => word.Length);
            Console.WriteLine($"Length Of Longest Word is: {lengthOfLongestWord}");
            Console.WriteLine("--------------------------------------------------------");
            //8. Get the average length of the words
            double AverageLengthOfWords = words.Average(word => word.Length);
            Console.WriteLine($"Average Length Of Words is: {AverageLengthOfWords}");
            Console.WriteLine("--------------------------------------------------------");

            //LINQ - Ordering Operators
            //1. Sort a list of products by name
            var SortedProductsByName = products.OrderBy(p => p.Name);
            foreach (var product in SortedProductsByName)
            {
                Console.WriteLine($"Sorted Product By Name: {product.Name}");
            }
            Console.WriteLine("--------------------------------------------------------");

            System.String[] Words2 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //2. Uses a custom comparer to do a case-insensitive sort of the words in an array.

            var SortedWords2CaseInsensitive = Words2.OrderBy(word => word, StringComparer.OrdinalIgnoreCase);

            foreach (var word in SortedWords2CaseInsensitive)
            {
                Console.WriteLine($"Sorted Words Case Insensitive: {word}");
            }
            Console.WriteLine("--------------------------------------------------------");


            //3. Sort a list of products by units in stock from highest to lowest.

            var SortedProductsByStockDescending = products.OrderByDescending(p => p.UnitsInStock);
            foreach (var product in SortedProductsByStockDescending)
            {
                Console.WriteLine($"Sorted Product By Stock Descending: {product.Name} , {product.UnitsInStock}");
            }
            Console.WriteLine("--------------------------------------------------------");

            //4.Sort a list of digits, first by length of their name, and then alphabetically by the name itself.

            var SortedDigitsByLengthThenAlphabetically = Arr.OrderBy(word => word.Length).ThenBy(word => word);
            foreach (var word in SortedDigitsByLengthThenAlphabetically)
            {
                Console.WriteLine($"Sorted Digits By Length Then Alphabetically: {word}");
            }
            Console.WriteLine("--------------------------------------------------------");

            //5. Sort first by-word length and then by a case-insensitive sort of the words in an array.

            var SortedWords2ByLengthThenCaseInsensitive = Words2.OrderBy(word => word.Length).ThenBy(word => word, StringComparer.OrdinalIgnoreCase);
            foreach (var word in SortedWords2ByLengthThenCaseInsensitive)
            {
                Console.WriteLine($"Sorted Words2 By Length Then Case Insensitive: {word}");
            }
            Console.WriteLine("--------------------------------------------------------");

            //6.Sort a list of products, first by category, and then by unit price, from highest to lowest.

            var SortedProductsByCategoryThenPriceDescending = products.OrderBy(p=> p.Category).ThenByDescending(p => p.Price);
            foreach (var product in SortedProductsByCategoryThenPriceDescending)
            {
                Console.WriteLine($"Sorted Products By Category Then Price Descending: {product.Name} , {product.Category} , {product.Price}");
            }
            Console.WriteLine("--------------------------------------------------------");

            //7. Sort first by-word length and then by a case-insensitive descending sort of the words in an array.

            var SortedWords2ByLengthThenCaseInsensitiveDescending = Words2.OrderBy(word => word.Length).ThenByDescending(word => word, StringComparer.OrdinalIgnoreCase);
            foreach (var word in SortedWords2ByLengthThenCaseInsensitiveDescending)
            {
                Console.WriteLine($"Sorted Words2 By Length Then Case Insensitive Descending: {word}");
            }
            Console.WriteLine("--------------------------------------------------------");

            //8. Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
            
            var DigitsWithSecondLetterIReversed = Arr.Where(word => word.Length > 1 && word[1] == 'i').Reverse();
            foreach (var word in DigitsWithSecondLetterIReversed)
            {
                Console.WriteLine($"Digits With Second Letter 'i' Reversed: {word}");
            }
            Console.WriteLine("--------------------------------------------------------");
            //LINQ – Transformation Operators
            //1.Return a sequence of just the names of a list of products.

            var ProductNames = products.Select(p => p.Name);
            foreach (var name in ProductNames)
            {
                Console.WriteLine($"Product Name: {name}");
            }
            Console.WriteLine("--------------------------------------------------------");

            //2.Produce a sequence of the uppercase and lowercase versions of each word in the original array(Anonymous Types).
            //String[] words = { "aPPLE", "BlUeBeRrY", "cHeRry"};

            var UpperAndLowerCaseWords = Words2.Select(word => new
            {
                Original = word,
                UpperCase = word.ToUpper(),
                LowerCase = word.ToLower()
            });

            foreach (var item in UpperAndLowerCaseWords)
            {
                Console.WriteLine($"Original: {item.Original} , UpperCase: {item.UpperCase} , LowerCase: {item.LowerCase}");
            }
            Console.WriteLine("--------------------------------------------------------");


            //3.Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.
            var ProductPropertiesWithRenamedPrice = products.Select(p => new
            {
                p.Name,
                p.Category,
                Price = p.Price
            });

            foreach (var item in ProductPropertiesWithRenamedPrice)
            {
                Console.WriteLine($"Name: {item.Name} , Category: {item.Category} , Price: {item.Price}");
            }

            Console.WriteLine("--------------------------------------------------------");

            //4.Determine if the value of int in an array matches their position in the array.
              int[] Arr4 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            var ValueMatchesPosition = Arr4.Select((value, index) => new
            {
                Value = value,
                Index = index,
                Matches = value == index
            });
            foreach (var item in ValueMatchesPosition)
            {
                Console.WriteLine($"Value: {item.Value} , Index: {item.Index} , Matches: {item.Matches}");
            }   
            Console.WriteLine("--------------------------------------------------------");

            //5.Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.
            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
                        
            int[] numbersB = { 1, 3, 5, 7, 8 };

            var PairsOfNumbers = numbersA.SelectMany(a => numbersB.Where(b => a < b), (a, b) => new
            {
                NumberA = a,
                NumberB = b
            });

            foreach (var pair in PairsOfNumbers)
            {
                Console.WriteLine($"NumberA: {pair.NumberA} , NumberB: {pair.NumberB}");
            }
            Console.WriteLine("--------------------------------------------------------");



            }
    }
}
