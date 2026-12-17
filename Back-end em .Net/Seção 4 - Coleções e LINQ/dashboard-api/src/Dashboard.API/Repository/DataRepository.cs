namespace Dashboard.API.Repository;
using Dashboard.API.Models;
using Newtonsoft.Json;

public class DataRepository : IDataRepository
{
    private List<Category> _categories = new List<Category>();
    private List<Product> _products = new List<Product>();
    private List<Customer> _customers = new List<Customer>();
    private List<Invoice> _invoices = new List<Invoice>();
    private List<InvoiceItem> _invoiceItems = new List<InvoiceItem>();

    public DataRepository()
    {
        LoadData();
    }

    public List<Category> GetCategories()
    {
        return _categories;
    }
    public List<Product> GetProducts()
    {
        return _products;
    }
    public List<Customer> GetCustomers()
    {
        return _customers;
    }
    public List<Invoice> GetInvoices()
    {
        return _invoices;
    }
    public List<InvoiceItem> GetInvoiceItems()
    {
        return _invoiceItems;
    }

    private void LoadData()
    {
        using (StreamReader r = new StreamReader("data/categories.json"))
        {
            string json = r.ReadToEnd();
            _categories = JsonConvert.DeserializeObject<List<Category>>(json)!;
        }

        using (StreamReader r = new StreamReader("data/products.json"))
        {
            string json = r.ReadToEnd();
            _products = JsonConvert.DeserializeObject<List<Product>>(json)!;
        }

        using (StreamReader r = new StreamReader("data/customers.json"))
        {
            string json = r.ReadToEnd();
            _customers = JsonConvert.DeserializeObject<List<Customer>>(json)!;
        }

        using (StreamReader r = new StreamReader("data/invoices.json"))
        {
            string json = r.ReadToEnd();
            _invoices = JsonConvert.DeserializeObject<List<Invoice>>(json)!;
        }

        using (StreamReader r = new StreamReader("data/invoices_item.json"))
        {
            string json = r.ReadToEnd();
            _invoiceItems = JsonConvert.DeserializeObject<List<InvoiceItem>>(json)!;
        }
    }
}