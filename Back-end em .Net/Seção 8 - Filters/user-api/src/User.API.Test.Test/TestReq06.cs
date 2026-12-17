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
using Newtonsoft.Json.Linq;

public class TestReq06 : IClassFixture<WebApplicationFactory<Program>>
{
    public HttpClient _clientTest;
    private Mock<IUserRepository> _repositoryMock;

    public TestReq06(WebApplicationFactory<Program> factory)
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

    [Trait("Category", "6. Crie o tratamento sobre atributos de login")]
    [Theory(DisplayName = "Será validado o tratamento")]
    [InlineData("/user", "Email", "alberta@betrybe.com", 201, "User created")]
    [InlineData("/user", "Email", "albertabetrybe.com", 400, "Invalid e-mail address")]
    [InlineData("/user", "Password", "Abc12345", 201, "User created")]
    [InlineData("/user", "Password", "bc12345", 400, "Password must contain uppercase letter, lowercase letter and a number")]
    [InlineData("/user", "Password", "A123457894", 400, "Password must contain uppercase letter, lowercase letter and a number")]
    [InlineData("/user", "Password", "Abcdefghijklm", 400, "Password must contain uppercase letter, lowercase letter and a number")]
    [InlineData("/user", "ConfirmPassword", "Abc12345", 201, "User created")]
    [InlineData("/user", "ConfirmPassword", "Abc123456", 400, "Passwords don't match")]
    public async Task TestPost(string url, string attributeToChange, string valueToChange, int assertStatusCode, string assertMessage)
    {

        var inputObj = new {
            Email =  "jessica@betrybe.com",
            Password = "Abc12345",
            ConfirmPassword = "Abc12345",
            FirstName = "Jessica",
            LastName = "Soares",
            BirthDate = "1993-01-23",
            MaritalStatus = "single",
            Phone = "+5511909876543",
            AlternatePhone = "+5511909876544",
            Passport = "123456789",
            Document = "123456789"
        };
        

        var jsonBody = JsonConvert.SerializeObject(inputObj);
        var jsonParsed = JObject.Parse(jsonBody);

        try {
            jsonParsed[attributeToChange] = valueToChange;
        } catch(Exception) {}

        jsonBody = jsonParsed.ToString();
        
        var response = await _clientTest.PostAsync(url, new StringContent(jsonBody, System.Text.Encoding.UTF8, "application/json"));
        var responseString = await response.Content.ReadAsStringAsync();
        ResponseObject jsonResponse = JsonConvert.DeserializeObject<ResponseObject>(responseString)!;
        
        Assert.Equal(assertStatusCode, (int) response?.StatusCode!);
        Assert.Equal(assertMessage, jsonResponse.message);

    }
}