using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cart cart = new Cart();
            Product product1 = new Product("Кузя", 10);
            Product product2 = new Product("Груша", 1999990);
            Product product3 = new Product("Ноут", 0);

            cart.AddProduct(product1);
            cart.AddProduct(product2);
            cart.AddProduct(product3);
            cart.ShowProducts();
            cart.GetTotal();
        }
    }
    public class Product
    {
        public string Name { get; set; }
        public int Price { get; set; }

        public Product(string name, int price)
        {
            Name = name;
            Price = price;
        }
    }
    public class Cart
    {
        private List<Product> products = new List<Product>();
        
        public void AddProduct(Product product)
        {
            products.Add(product);
            Console.WriteLine($"Товар {product.Name} добавлен");
        }
        public void GetTotal()
        {
            int total = products.Sum(p => p.Price);
            Console.WriteLine($"Сумма товаров = {total}");
        }
        public void ShowProducts()
        {           
            foreach (var product in products)
            {
                Console.WriteLine($"Товары в корзине: {product.Name}. Цена: {product.Price}");
            }
        }
    }
}
