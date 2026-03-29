namespace OnlineShoppingDB.Domain.Entities
{
    public interface IUser
    {
        string Name { get; }
        Task ShowMenuAsync();
    }
}