namespace Web.Cooperation.Areas.AdminCoop.Contracts
{
    /// <summary>
    /// Internal transport contract matching API payload shape.
    /// </summary>
    public sealed class CoopDetailsResponseContract
    {
        public int IdCoop { get; set; }
        public string CoopName { get; set; } = string.Empty;
        public decimal Budget { get; set; }
    }
}
