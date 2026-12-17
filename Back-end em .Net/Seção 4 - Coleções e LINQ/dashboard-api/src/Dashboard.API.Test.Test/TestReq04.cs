using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Newtonsoft.Json;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;
using System.Diagnostics;
using System.Xml;
using System.IO;
using Moq;
using Dashboard.API.Repository;
using Dashboard.API.Models;

namespace Dashboard.API.Test.Test;

public class TestReq04 : IClassFixture<WebApplicationFactory<Program>>
{
    public HttpClient _clientTest;
    private Mock<IDataRepository> _repositoryMock;

    private List<Category> mockListCategories = new List<Category>
    {
        new Category { Id = 1, Name = "CategoriaA" },
        new Category { Id = 2, Name = "CategoriaB" }
    };

    private List<Product> mockListProducts = new List<Product>
    {
        new Product { Id = 1, Name = "ProdutoAA", Price = 100, CategoryId = 1 },
        new Product { Id = 2, Name = "ProdutoAB", Price = 200, CategoryId = 1 },
        new Product { Id = 3, Name = "ProdutoBA", Price = 300, CategoryId = 2 },
        new Product { Id = 4, Name = "ProdutoBB", Price = 400, CategoryId = 2 }
    };

    private List<Customer> mockListCustomers = new List<Customer>
    {
        new Customer { Id = 1, Name = "Maria" },
        new Customer { Id = 2, Name = "Joana" },
        new Customer { Id = 3, Name = "Isabela" },
        new Customer { Id = 4, Name = "Celia" },
        new Customer { Id = 5, Name = "Rebeca" }
    };

    private List<Invoice> mockListInvoices = new List<Invoice>
    {
        new Invoice { Id = 1, Date = new DateTime(2022, 1, 1), Customer = 1, Payment = "Debit" },
        new Invoice { Id = 2, Date = new DateTime(2022, 2, 1), Customer = 2, Payment = "Credit" },
        new Invoice { Id = 3, Date = new DateTime(2022, 3, 1), Customer = 3, Payment = "BankTransfer" },
        new Invoice { Id = 4, Date = new DateTime(2022, 4, 1), Customer = 4, Payment = "Debit" },
        new Invoice { Id = 5, Date = new DateTime(2022, 5, 1), Customer = 5, Payment = "Credit" },
        new Invoice { Id = 6, Date = new DateTime(2022, 6, 1), Customer = 1, Payment = "BankTransfer" },
        new Invoice { Id = 7, Date = new DateTime(2022, 7, 1), Customer = 2, Payment = "Debit" },
        new Invoice { Id = 8, Date = new DateTime(2022, 8, 1), Customer = 3, Payment = "Credit" },
        new Invoice { Id = 9, Date = new DateTime(2022, 9, 1), Customer = 4, Payment = "BankTransfer" },
        new Invoice { Id = 10, Date = new DateTime(2022, 10, 1), Customer = 5, Payment = "Debit" },
        new Invoice { Id = 11, Date = new DateTime(2022, 11, 1), Customer = 1, Payment = "Credit" },
        new Invoice { Id = 12, Date = new DateTime(2022, 12, 1), Customer = 2, Payment = "BankTransfer" }
    };

    private List<InvoiceItem> mockListInvoiceItems = new List<InvoiceItem>
    {
        new InvoiceItem { InvoiceId = 1, ProductId = 1, Quant = 1 },
        new InvoiceItem { InvoiceId = 1, ProductId = 2, Quant = 1 },
        new InvoiceItem { InvoiceId = 2, ProductId = 3, Quant = 1 },
        new InvoiceItem { InvoiceId = 2, ProductId = 4, Quant = 1 },
        new InvoiceItem { InvoiceId = 3, ProductId = 1, Quant = 1 },
        new InvoiceItem { InvoiceId = 3, ProductId = 2, Quant = 1 },
        new InvoiceItem { InvoiceId = 4, ProductId = 3, Quant = 1 },
        new InvoiceItem { InvoiceId = 4, ProductId = 4, Quant = 1 },
        new InvoiceItem { InvoiceId = 5, ProductId = 1, Quant = 1 },
        new InvoiceItem { InvoiceId = 5, ProductId = 2, Quant = 1 },
        new InvoiceItem { InvoiceId = 6, ProductId = 3, Quant = 1 },
        new InvoiceItem { InvoiceId = 6, ProductId = 4, Quant = 1 },
        new InvoiceItem { InvoiceId = 7, ProductId = 1, Quant = 1 },
        new InvoiceItem { InvoiceId = 7, ProductId = 2, Quant = 1 },
        new InvoiceItem { InvoiceId = 8, ProductId = 3, Quant = 1 },
        new InvoiceItem { InvoiceId = 8, ProductId = 4, Quant = 1 },
        new InvoiceItem { InvoiceId = 9, ProductId = 1, Quant = 1 },
        new InvoiceItem { InvoiceId = 9, ProductId = 2, Quant = 1 },
        new InvoiceItem { InvoiceId = 10, ProductId = 3, Quant = 1 },
        new InvoiceItem { InvoiceId = 10, ProductId = 4, Quant = 1 },
        new InvoiceItem { InvoiceId = 11, ProductId = 1, Quant = 1 },
        new InvoiceItem { InvoiceId = 11, ProductId = 2, Quant = 1 },
        new InvoiceItem { InvoiceId = 12, ProductId = 3, Quant = 1 },
        new InvoiceItem { InvoiceId = 12, ProductId = 4, Quant = 1 },
    };

    public TestReq04(WebApplicationFactory<Program> factory)
    {
        _repositoryMock = new Mock<IDataRepository>();

        _clientTest = factory.WithWebHostBuilder(builder => {
            builder.ConfigureServices(services => {
                var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IDataRepository));
                if (descriptor != null) 
                {
                    services.Remove(descriptor);
                }
                services.AddSingleton(_repositoryMock.Object);
            });
        }).CreateClient();
    }

    [Trait("Category", "4. Crie o relatório de vendas por mês")]
    [Theory(DisplayName = "Será validado que os dados do relatório estão corretos")]
    [InlineData("/dashboard/sales/month")]
    public async Task TestGet(string url)
    {
        _repositoryMock.Setup(r => r.GetCategories()).Returns(mockListCategories);
        _repositoryMock.Setup(r => r.GetProducts()).Returns(mockListProducts);
        _repositoryMock.Setup(r => r.GetCustomers()).Returns(mockListCustomers);
        _repositoryMock.Setup(r => r.GetInvoices()).Returns(mockListInvoices);
        _repositoryMock.Setup(r => r.GetInvoiceItems()).Returns(mockListInvoiceItems);

        var response = await _clientTest.GetAsync(url);
        var responseString = await response.Content.ReadAsStringAsync();
        List<ApiSalesMonth> jsonResponse = JsonConvert.DeserializeObject<List<ApiSalesMonth>>(responseString)!;

        Assert.Equal(System.Net.HttpStatusCode.OK, response?.StatusCode);
        Assert.Equal("2022-01", jsonResponse[0].month);
        Assert.Equal(300, jsonResponse[0].value);
        Assert.Equal("2022-02", jsonResponse[1].month);
        Assert.Equal(700, jsonResponse[1].value);
        Assert.Equal("2022-03", jsonResponse[2].month);
        Assert.Equal(300, jsonResponse[2].value);
        Assert.Equal("2022-04", jsonResponse[3].month);
        Assert.Equal(700, jsonResponse[3].value);
        Assert.Equal("2022-05", jsonResponse[4].month);
        Assert.Equal(300, jsonResponse[4].value);
        Assert.Equal("2022-06", jsonResponse[5].month);
        Assert.Equal(700, jsonResponse[5].value);
        Assert.Equal("2022-07", jsonResponse[6].month);
        Assert.Equal(300, jsonResponse[6].value);
        Assert.Equal("2022-08", jsonResponse[7].month);
        Assert.Equal(700, jsonResponse[7].value);
        Assert.Equal("2022-09", jsonResponse[8].month);
        Assert.Equal(300, jsonResponse[8].value);
        Assert.Equal("2022-10", jsonResponse[9].month);
        Assert.Equal(700, jsonResponse[9].value);
        Assert.Equal("2022-11", jsonResponse[10].month);
        Assert.Equal(300, jsonResponse[10].value);
        Assert.Equal("2022-12", jsonResponse[11].month);
        Assert.Equal(700, jsonResponse[11].value);
    }


}