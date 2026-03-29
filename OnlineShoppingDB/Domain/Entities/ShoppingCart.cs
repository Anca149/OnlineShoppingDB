namespace OnlineShoppingDB.Domain.Entities
{
    public class ShoppingCart
    {
        private readonly List<CartItem> _items = new();
        public IReadOnlyCollection<CartItem> Items => _items.AsReadOnly();

        public void AddItem(Product product, int quantity)
        {
            var existing = _items.FirstOrDefault(i => i.Product.Id == product.Id);

            if (existing != null)
            {
                _items.Remove(existing);
                _items.Add(new CartItem(product, existing.Quantity + quantity));
            }
            else
            {
                _items.Add(new CartItem(product, quantity));
            }
        }

        public bool RemoveItem(int productId)
        {
            var item = _items.FirstOrDefault(i => i.Product.Id == productId);
            if (item == null) return false;

            _items.Remove(item);
            return true;
        }

        public bool RemoveQuantity(int productId, int quantity)
        {
            if (quantity <= 0) return false;

            var existing = _items.FirstOrDefault(i => i.Product.Id == productId);
            if (existing == null) return false;

            if (quantity >= existing.Quantity)
            {
                _items.Remove(existing);
                return true;
            }

            _items.Remove(existing);
            _items.Add(new CartItem(existing.Product, existing.Quantity - quantity));
            return true;
        }

        public decimal GetTotal() => _items.Sum(i => i.LineTotal);

        public bool IsEmpty => !_items.Any();

        public void Clear() => _items.Clear();
    }
}