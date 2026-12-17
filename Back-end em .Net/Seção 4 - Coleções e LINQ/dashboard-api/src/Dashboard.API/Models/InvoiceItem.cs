namespace Dashboard.API.Models;

public class InvoiceItem
{
    public int InvoiceId { get; set; }
    public int ProductId { get; set; }
    public int Quant { get; set;}
}