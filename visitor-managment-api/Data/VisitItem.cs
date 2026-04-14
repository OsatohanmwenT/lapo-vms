namespace visitor_managment_api.Data;

public class VisitItem
{
    public int Id { get; set; }
    public string? SerialNumber { get; set; }
    public string? LaptopModel { get; set; }
    public Visit Visit { get; set; } = default!;
}
