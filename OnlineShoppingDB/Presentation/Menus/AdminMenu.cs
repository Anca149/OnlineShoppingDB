using System;
using OnlineShoppingDB.Application.Services;

namespace OnlineShoppingDB.Presentation.Menus
{
    public class AdminMenu
    {
        private readonly IProductService _products;

        public AdminMenu(IProductService products)
        {
            _products = products;
        }

        public async Task RunAsync()
        {
            while (true)
            {
                Console.WriteLine("\n=== Meniu Administrator ===");
                Console.WriteLine("1. Afiseaza produse");
                Console.WriteLine("2. Adauga produs");
                Console.WriteLine("3. Editeaza produs");
                Console.WriteLine("4. Sterge produs");
                Console.WriteLine("0. Inapoi");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        var all = await _products.GetAllAsync();
                        if (all.Count == 0)
                            Console.WriteLine("Nu exista produse.");
                        else
                            all.ForEach(Console.WriteLine);
                        break;

                    case "2":
                        Console.Write("Nume: ");
                        var name = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(name))
                        {
                            Console.WriteLine("Nume invalid.");
                            break;
                        }

                        Console.Write("Pret: ");
                        var priceInput = Console.ReadLine();
                        if (!decimal.TryParse(priceInput, out var price) || price < 0)
                        {
                            Console.WriteLine("Pret invalid.");
                            break;
                        }

                        await _products.AddProductAsync(name.Trim(), price);
                        Console.WriteLine("Produs adaugat.");
                        break;
                    case "3":
                        Console.Write("ID produs: ");
                        var idEditInput = Console.ReadLine();
                        if (!int.TryParse(idEditInput, out int idEdit) || idEdit <= 0)
                        {
                            Console.WriteLine("ID invalid.");
                            break;
                        }

                        var prodEdit = await _products.GetByIdAsync(idEdit);
                        if (prodEdit == null)
                        {
                            Console.WriteLine("Produsul nu exista.");
                            break;
                        }

                        Console.Write("Nume nou: ");
                        string? newName = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(newName))
                        {
                            Console.WriteLine("Nume invalid.");
                            break;
                        }

                        Console.Write("Pret nou: ");
                        var newPriceInput = Console.ReadLine();
                        if (!decimal.TryParse(newPriceInput, out decimal newPrice) || newPrice < 0)
                        {
                            Console.WriteLine("Pret invalid.");
                            break;
                        }

                        prodEdit.Update(newName.Trim(), newPrice);
                        await _products.SaveChangesAsync();

                        Console.WriteLine("Produs actualizat.");
                        break;

                    case "4":
                        Console.Write("ID produs: ");
                        var idDelInput = Console.ReadLine();
                        if (!int.TryParse(idDelInput, out int idDel) || idDel <= 0)
                        {
                            Console.WriteLine("ID invalid.");
                            break;
                        }

                        var prodDel = await _products.GetByIdAsync(idDel);
                        if (prodDel == null)
                        {
                            Console.WriteLine("Produsul nu exista.");
                            break;
                        }

                        await _products.DeleteAsync(prodDel);

                        Console.WriteLine("Produs sters.");
                        break;



                    case "0":
                        return;
                }
            }
        }
    }
}