namespace User.API.Test.Test;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Newtonsoft.Json;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;
using System.Diagnostics;
using System.Xml;
using System.IO;
using Moq;
using User.API.Repository;
using User.API.Models;

public class TestReq03 : IClassFixture<WebApplicationFactory<Program>>
{
    public HttpClient _clientTest;
    private Mock<IUserRepository> _repositoryMock;

    public TestReq03(WebApplicationFactory<Program> factory)
    {
        _repositoryMock = new Mock<IUserRepository>();

        _clientTest = factory.WithWebHostBuilder(builder => {
            builder.ConfigureServices(services => {
                var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IUserRepository));
                if (descriptor != null) 
                {
                    services.Remove(descriptor);
                }
                services.AddSingleton(_repositoryMock.Object);
            });
        }).CreateClient();
    }

    [Trait("Category", "3. Crie o tratamento sobre um serviço inoperante")]
    [Theory(DisplayName = "Será validado o tratamento")]
    [InlineData("/user", "+5511909876543", "+5511909876544", 201, "User created")]
    [InlineData("/user", "+85211909876543", "+5511909876544", 503, "Service Unavailable for Hong Kong phone numbers")]
    [InlineData("/user", "+5511909876543", "+85211909876544", 503, "Service Unavailable for Hong Kong phone numbers")]
    [InlineData("/user", "+85211909876543", "+85211909876544", 503, "Service Unavailable for Hong Kong phone numbers")]
    public async Task TestPost(string url, string phoneRequest, string alternatePhoneRequest, int assertStatusCode, string assertMessage)
    {

        var inputObj = new {
            Email =  "jessica@betrybe.com",
            Password = "Abc12345",
            ConfirmPassword = "Abc12345",
            FirstName = "Jessica",
            LastName = "Soares",
            BirthDate = "1993-01-23",
            MaritalStatus = "single",
            Phone = phoneRequest,
            AlternatePhone = alternatePhoneRequest,
            Passport = "123456789",
            Document = "123456789"
        };

        var response = await _clientTest.PostAsync(url,new StringContent(JsonConvert.SerializeObject(inputObj), System.Text.Encoding.UTF8, "application/json"));
        var responseString = await response.Content.ReadAsStringAsync();
        ResponseObject jsonResponse = JsonConvert.DeserializeObject<ResponseObject>(responseString)!;
        
        Assert.Equal(assertStatusCode, (int) response?.StatusCode!);
        Assert.Equal(assertMessage, jsonResponse.message);

    }
}