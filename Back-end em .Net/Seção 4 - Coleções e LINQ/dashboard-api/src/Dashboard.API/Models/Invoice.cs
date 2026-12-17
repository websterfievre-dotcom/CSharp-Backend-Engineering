namespace Dashboard.API.Models;
using Dashboard.API.Types;
public class Invoice
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public int Customer { get; set; }
    public string? Payment { get; set; }
}