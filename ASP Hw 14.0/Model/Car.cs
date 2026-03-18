namespace ASP_Hw_14._0.Model
{
    public class Car
    {
        public Guid Id { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public Guid OwnerId { get; set; } // Можно хранить владельца (UserId)
    }
}
