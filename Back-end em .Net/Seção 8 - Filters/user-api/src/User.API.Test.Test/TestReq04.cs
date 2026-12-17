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


public class TestReq04 : IClassFixture<WebApplicationFactory<Program>>
{
    public HttpClient _clientTest;
    private Mock<IUserRepository> _repositoryMock;

    public TestReq04(WebApplicationFactory<Program> factory)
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

    [Trait("Category", "4. Crie o tratamento sobre obrigatoriedade de atributos")]
    [Theory(DisplayName = "Será validado o tratamento")]
    [InlineData("/user", "Nothing", 201, "User created")]
    [InlineData("/user", "Email", 400, "E-mail is required")]
    [InlineData("/user", "Password", 400, "Password is required")]
    [InlineData("/user", "ConfirmPassword", 400, "Confirm password is required")]
    [InlineData("/user", "FirstName", 400, "First name is required")]
    [InlineData("/user", "LastName", 400, "Last name is required")]
    [InlineData("/user", "BirthDate", 400, "Birth date is required")]
    [InlineData("/user", "MaritalStatus", 400, "Marital status is required")]
    [InlineData("/user", "Phone", 400, "Phone is required")]
    [InlineData("/user", "AlternatePhone", 400, "Alternate phone is required")]
    [InlineData("/user", "Passport", 400, "Passport is required")]
    [InlineData("/user", "Document", 400, "Document is required")]
    public async Task TestPost(string url, string attributeToRemove, int assertStatusCode, string assertMessage)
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
        jsonParsed.Properties()
                  .Where(attr => attr.Name == attributeToRemove)
                  .First()
                  .Remove();
        } catch(Exception) {}

        jsonBody = jsonParsed.ToString();

        var response = await _clientTest.PostAsync(url, new StringContent(jsonBody, System.Text.Encoding.UTF8, "application/json"));
        var responseString = await response.Content.ReadAsStringAsync();
        ResponseObject jsonResponse = JsonConvert.DeserializeObject<ResponseObject>(responseString)!;
        
        Assert.Equal(assertStatusCode, (int) response?.StatusCode!);
        Assert.Equal(assertMessage, jsonResponse.message);

    }
}