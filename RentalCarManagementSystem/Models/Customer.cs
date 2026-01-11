using System.ComponentModel.DataAnnotations;

public class Customer
{
    [Key] // This tells EF Core that this is the primary key
    public int CustomerID { get; set; }

    public string FullName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Address { get; set; }
}