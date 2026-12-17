namespace CustomerCrud.Test.Test;
using CustomerCrud.Core;
using CustomerCrud.Repositories;
using CustomerCrud.Requests;


public class TestReq01 : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private readonly Mock<ICustomerRepository> _repositoryMock;

    public TestReq01(WebApplicationFactory<Program> factory)
    {
        _repositoryMock = new Mock<ICustomerRepository>();

        _client = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                services.AddScoped<ICustomerRepository>(st => _repositoryMock.Object);
            });
        }).CreateClient();
    }

    [Trait("Category", "1. Crie o método `GetAll`")]
    [Fact(DisplayName = "1. Crie o método `GetAll`")]
    public async Task TestGetAllTest()
    {
        var customers = AutoFaker.Generate<Customer>(3);
        _repositoryMock.Setup(r => r.GetAll()).Returns(customers);

        var response = await _client.GetAsync("/customers");
        var content = await response.Content.ReadFromJsonAsync<IEnumerable<Customer>>();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        content.Should().BeEquivalentTo(customers);

        _repositoryMock.Verify(r => r.GetAll(), Times.Once);
    }
}
public class TestReq02 : IClassFixture<WebApplicationFactory<Program>>
{
   
    private readonly HttpClient _client;
    private readonly Mock<ICustomerRepository> _repositoryMock;

    public TestReq02(WebApplicationFactory<Program> factory)
    {
        _repositoryMock = new Mock<ICustomerRepository>();

        _client = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                services.AddScoped<ICustomerRepository>(st => _repositoryMock.Object);
            });
        }).CreateClient();
    }

    [Trait("Category", "2. Crie o método `GetById`")]
    [Fact(DisplayName = "2. Crie o método `GetById`")]
    public async Task TestGetByIdTest()
    {
        var customer = AutoFaker.Generate<Customer>();
        customer.Id = 1;

        _repositoryMock.Setup(r => r.GetById(1)).Returns(customer);

        var response = await _client.GetAsync("/customers/1");
        var content = await response.Content.ReadFromJsonAsync<Customer>();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        content.Should().BeEquivalentTo(customer);

        _repositoryMock.Verify(r => r.GetById(1), Times.Once);
    }
}
public class TestReq03 : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private readonly Mock<ICustomerRepository> _repositoryMock;

    public TestReq03(WebApplicationFactory<Program> factory)
    {
        _repositoryMock = new Mock<ICustomerRepository>();

        _client = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                services.AddScoped<ICustomerRepository>(st => _repositoryMock.Object);
            });
        }).CreateClient();
    }
    [Trait("Category", "3. Crie o método `Create`")]
    [Fact(DisplayName = "3. Crie o método `Create`")]
    public async Task TestCreateTest()
    {
     var request = AutoFaker.Generate<CustomerRequest>();

        _repositoryMock.Setup(r => r.GetNextIdValue()).Returns(1);
        _repositoryMock.Setup(r => r.Create(It.Is<Customer>(r => r.Id == 1))).Returns(true);

        var response = await _client.PostAsJsonAsync("/customers", request);
        var content = await response.Content.ReadFromJsonAsync<Customer>();

        response.StatusCode.Should().Be(HttpStatusCode.Created);

        content!.Id.Should().Be(1);
        content.Name.Should().Be(request.Name);
        content.CPF.Should().Be(request.CPF);
        content.Transactions.Should().BeEquivalentTo(request.Transactions);

        content.CreatedAt.Should()
            .BeCloseTo(content.UpdatedAt, TimeSpan.FromMilliseconds(100));

        _repositoryMock.Verify(r => r.GetNextIdValue(), Times.Once);

        _repositoryMock.Verify(r => r.Create(It.Is<Customer>(r => r.Id == 1)), Times.Once);
    }
}
public class TestReq04 : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private readonly Mock<ICustomerRepository> _repositoryMock;

    public TestReq04(WebApplicationFactory<Program> factory)
    {
        _repositoryMock = new Mock<ICustomerRepository>();

        _client = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                services.AddScoped<ICustomerRepository>(st => _repositoryMock.Object);
            });
        }).CreateClient();
    }
    [Trait("Category", "4. Crie o método `Update`")]
    [Fact(DisplayName = "4. Crie o método `Update`")]
    public async Task TestUpdateTest()
    {
        var request = AutoFaker.Generate<CustomerRequest>();

        _repositoryMock.Setup(r => r.Update(It.Is<int>(id => id == 1),
            It.IsAny<object>())).Returns(true);

        var response = await _client.PutAsJsonAsync("/customers/1", request);
        var content = await response.Content.ReadAsStringAsync();

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        content.Should().Be("Customer 1 updated");

        _repositoryMock.Verify(r => r.Update(It.Is<int>(id => id == 1),
            It.IsAny<object>()), Times.Once);
    }
}
public class TestReq05 : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private readonly Mock<ICustomerRepository> _repositoryMock;

    public TestReq05(WebApplicationFactory<Program> factory)
    {
        _repositoryMock = new Mock<ICustomerRepository>();

        _client = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                services.AddScoped<ICustomerRepository>(st => _repositoryMock.Object);
            });
        }).CreateClient();
    }
    [Trait("Category", "5. Crie o método `Delete`")]
    [Fact(DisplayName = "5. Crie o método `Delete`")]
    public async Task TestDeleteTest()
    {
        _repositoryMock.Setup(r => r.Delete(It.Is<int>(id => id == 1))).Returns(true);

        var response = await _client.DeleteAsync("/customers/1");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        _repositoryMock.Verify(r => r.Delete(It.Is<int>(id => id == 1)), Times.Once);
    }
}