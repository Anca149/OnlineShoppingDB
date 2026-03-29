using System;
using System.Linq;
using OnlineShoppingDB.Application.Services;
using OnlineShoppingDB.Domain.Entities;

namespace OnlineShoppingDB.Presentation.Menus
{
    public class RegularMenu
    {
        private readonly IProductService _products;
        private readonly IOrderService _orders;
        private readonly IEnumerable<IShippingCalculator> _shippings;
        private readonly ShoppingCart _cart = new();

        public RegularMenu(IProductService products, IOrderService orders, IEnumerable<IShippingCalculator>? shippings = null)
        {
            _products = products;
            _orders = orders;
            _shippings = shippings ?? Enumerable.Empty<IShippingCalculator>();
        }

        public async Task RunAsync()
        {
            while (true)
            {
                Console.WriteLine("\n=== Meniu Client ===");
                Console.WriteLine("1. Afiseaza produse");
                Console.WriteLine("2. Cauta produse");
                Console.WriteLine("3. Adauga in cos");
                Console.WriteLine("4. Vezi cos");
                Console.WriteLine("5. Finalizeaza comanda");
                Console.WriteLine("0. inapoi");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        await ShowProductsAsync();
                        break;

                    case "2":
                        await SearchProductsAsync();
                        break;

                    case "3":
                        await AddToCartAsync();
                        break;

                    case "4":
                        await ShowCartAsync();
                        break;

                    case "5":
                        await CheckoutAsync();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Optiune invalida.");
                        break;
                }
            }
        }

        private async Task ShowProductsAsync()
        {
            var all = await _products.GetAllAsync();

            if (all.Count == 0)
            {
                Console.WriteLine("Nu exista produse in stoc.");
                return;
            }

            Console.WriteLine("\n--- Produse ---");
            all.ForEach(Console.WriteLine);
        }

        private async Task SearchProductsAsync()
        {
            Console.Write("Cauta: ");
            var term = Console.ReadLine()!;

            var results = await _products.SearchAsync(term);

            if (results.Count == 0)
            {
                Console.WriteLine("Nu s-au gasit produse.");
                return;
            }

            Console.WriteLine("\n--- Rezultate ---");
            results.ForEach(Console.WriteLine);
        }

        private async Task AddToCartAsync()
        {
            Console.Write("ID produs: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID invalid.");
                return;
            }

            var product = await _products.GetByIdAsync(id);
            if (product == null)
            {
                Console.WriteLine("Produsul nu exista.");
                return;
            }

            Console.Write("Cantitate: ");
            if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0)
            {
                Console.WriteLine("Cantitate invalida.");
                return;
            }

            _cart.AddItem(product, qty);
            Console.WriteLine("Produs adaugat in cos.");
        }

        private void ShowCart()
        {
            if (_cart.IsEmpty)
            {
                Console.WriteLine("Cosul este gol.");
                return;
            }

            Console.WriteLine("\n--- Cos ---");
            foreach (var item in _cart.Items)
                Console.WriteLine($"ID:{item.Product.Id} - {item.Product.Name} x {item.Quantity} = {item.LineTotal} RON");

            Console.WriteLine($"Total: {_cart.GetTotal()} RON");
        }

        private async Task ShowCartAsync()
        {
            ShowCart();

            if (_cart.IsEmpty) return;

            Console.WriteLine("Doriti sa stergeti produse din cos? (y/n)");
            var ans = Console.ReadLine();
            if (!string.Equals(ans, "y", StringComparison.OrdinalIgnoreCase))
                return;

            Console.Write("ID produs de sters: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("ID invalid.");
                return;
            }

            var item = _cart.Items.FirstOrDefault(i => i.Product.Id == id);
            if (item == null)
            {
                Console.WriteLine("Produsul nu a fost gasit in cos.");
                return;
            }

            Console.Write($"Cantitate de sters (max {item.Quantity}): ");
            if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0)
            {
                Console.WriteLine("Cantitate invalida.");
                return;
            }

            if (qty > item.Quantity)
            {
                Console.WriteLine("Ai introdus o cantitate mai mare decat exista in cos.");
                return;
            }

            var ok = _cart.RemoveQuantity(id, qty);
            Console.WriteLine(ok ? "Produs actualizat in cos." : "Eroare la stergerea produsului.");
        }

        private async Task CheckoutAsync()
        {
            if (_cart.IsEmpty)
            {
                Console.WriteLine("Cosul este gol.");
                return;
            }

            Console.WriteLine("\nAlege metoda de plata:");
            Console.WriteLine("1. Card");
            Console.WriteLine("2. Ramburs");
            Console.WriteLine("3. Transfer bancar");

            string payment = Console.ReadLine() switch
            {
                "1" => "Card",
                "2" => "Ramburs",
                "3" => "Transfer bancar",
                _ => "Card"
            };

            Console.WriteLine("\nAlege firma de livrare:");
            var options = _shippings.ToList();
            for (int i = 0; i < options.Count; i++)
            {
                var calc = options[i];
                var cost = calc.Calculate(_cart);
                Console.WriteLine($"{i+1}. {calc.Name} - cost estimat: {cost} RON");
            }

            var input = Console.ReadLine();
            int idx = 0;
            if (!int.TryParse(input, out idx) || idx <= 0 || idx > options.Count)
                idx = 1;

            string delivery = options[idx - 1].Name;

            try
            {
                var order = await _orders.CheckoutAsync(_cart, payment, delivery);
                Console.WriteLine($"\nComanda finalizata! Total: {order.TotalToPay} RON");
                Console.WriteLine($"Plata: {order.PaymentMethod}");
                Console.WriteLine($"Livrare: {order.DeliveryCompany}");
                _cart.Clear();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Eroare la finalizare: {ex.Message}");
            }
        }
    }
}