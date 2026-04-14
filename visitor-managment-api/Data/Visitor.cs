namespace visitor_managment_api.Data;

public class Visitor
{
    public int Id { get; set; }
    public required string FullName { get; set; }
    public required string PhoneNumber { get; set; }
    public required string PhotoPath { get; set; }
    public required VisitorType VisitorType { get; set; } = VisitorType.Customer;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
