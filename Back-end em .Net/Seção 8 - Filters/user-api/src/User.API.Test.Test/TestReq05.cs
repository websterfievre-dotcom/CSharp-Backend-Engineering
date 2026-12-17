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

public class TestReq05 : IClassFixture<WebApplicationFactory<Program>>
{
    public HttpClient _clientTest;
    private Mock<IUserRepository> _repositoryMock;

    public TestReq05(WebApplicationFactory<Program> factory)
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

    [Trait("Category", "5. Crie o tratamento sobre tamanho de atributos")]
    [Theory(DisplayName = "Será validado o tratamento")]
    [InlineData("/user", "Phone", "+5511909876543", 201, "User created")]
    [InlineData("/user", "Phone", "000", 400, "Phone must be between 5 and 25 characters")]
    [InlineData("/user", "Phone", "012345678901234567890123456", 400, "Phone must be between 5 and 25 characters")]
    [InlineData("/user", "AlternatePhone", "+5511909876543", 201, "User created")]
    [InlineData("/user", "AlternatePhone", "000", 400, "Alternate phone must be between 5 and 25 characters")]
    [InlineData("/user", "AlternatePhone", "012345678901234567890123456", 400, "Alternate phone must be between 5 and 25 characters")]
    [InlineData("/user", "Passport", "123456789", 201, "User created")]
    [InlineData("/user", "Passport", "1234567890", 400, "Passport must be 9 characters long")]
    [InlineData("/user", "Passport", "12345678", 400, "Passport must be 9 characters long")]
    [InlineData("/user", "Document", "123456789", 201, "User created")]
    [InlineData("/user", "Document", "12345678", 400, "Document must be between 9 and 14 characters")]
    [InlineData("/user", "Document", "123456789012345", 400, "Document must be between 9 and 14 characters")]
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