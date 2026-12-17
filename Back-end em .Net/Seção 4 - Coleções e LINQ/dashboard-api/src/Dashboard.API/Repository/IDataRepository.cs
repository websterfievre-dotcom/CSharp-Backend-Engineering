namespace Dashboard.API.Repository;
using Dashboard.API.Models;

public interface IDataRepository
{
    List<Category> GetCategories();
    List<Product> GetProducts();
    List<Customer> GetCustomers();
    List<Invoice> GetInvoices();
    List<InvoiceItem> GetInvoiceItems();

}