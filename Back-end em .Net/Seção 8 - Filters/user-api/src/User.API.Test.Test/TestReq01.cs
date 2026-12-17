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

public class ResponseObject
{
    public string? message { get; set; }
}
public class TestReq01 : IClassFixture<WebApplicationFactory<Program>>
{
    public HttpClient _clientTest;
    private Mock<IUserRepository> _repositoryMock;

    public TestReq01(WebApplicationFactory<Program> factory)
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

    [Trait("Category", "1. Crie o tratamento sobre a duplicidade de e-mails")]
    [Theory(DisplayName = "Será validado o tratamento")]
    [InlineData("/user", "jessica@betrybe.com", "jessica@betrybe.com", 409, "E-mail already exists")]
    [InlineData("/user", "jessicab@betrybe.com", "jessica@betrybe.com", 201, "User created")]
    public async Task TestPost(string url, string emailMock, string emailRequest, int assertStatusCode, string assertMessage)
    {
        if (emailMock == emailRequest) 
        {
            _repositoryMock.Setup(r => r.GetByEmail(It.IsAny<string>())).Returns(new UserModel { Email = emailMock});
        }
        

        var inputObj = new {
            Email = emailRequest,
            Password = "Abc12345",
            ConfirmPassword = "Abc12345",
            FirstName = "Jessica",
            LastName = "Soares",
            BirthDate = "1993-01-23",
            MaritalStatus = "married",
            Phone = "+825511912345678",
            AlternatePhone = "+5511909876543",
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