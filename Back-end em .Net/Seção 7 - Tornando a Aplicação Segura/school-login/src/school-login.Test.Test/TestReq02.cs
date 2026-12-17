using Microsoft.AspNetCore.Mvc.Testing;
using System.Text;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using SchoolLogin.Models;

namespace SchoolLogin.Test.Test;

public class LoginJson {
    public string? token { get; set; }
}

public class TestReq02 :  IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public TestReq02(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Trait("Category", "2. Construa o endpoint com ação de Login na API")]
    [Theory(DisplayName = "TestLoginSuccess deve ser executado com sucesso")]
    [InlineData("tulio.olivieri@betrybe.com", "Tulio123")]
    [InlineData("marina.novais@betrybe.com", "Marina123")]
    [InlineData("jaqueline.milsted@betrybe.com", "Jack123")]
    [InlineData("arthur.procopio@betrybe.com", "Arthur123")]
    public async Task TestSuccessTestLoginSuccess(string email, string password)
    {
        Student student = new Student {
            Email = email,
            Password = password
        };
        var client = _factory.CreateClient();
        var json = JsonConvert.SerializeObject(student);
        var body = new StringContent(json, Encoding.UTF8, "application/json");                

        var response = await client.PostAsync("/login", body);
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);

        var responseString = await response.Content.ReadAsStringAsync();
        responseString.Should().NotBeNullOrEmpty();
    }

    [Trait("Category", "2. Construa o endpoint com ação de Login na API")]
    [Theory(DisplayName = "TestLoginSuccess deve ser executado com sucesso")]
    [InlineData("tulio.olivieri@abetrybe.com", "Tulio123")]
    [InlineData("marina.novais@abetrybe.com", "Marina123")]
    [InlineData("jaqueline.milsted@abetrybe.com", "Jack123")]
    [InlineData("arthur.procopio@abetrybe.com", "Arthur123")]
    public async Task TestSuccessTestLoginNotFound(string email, string password)
    {
        Student student = new Student {
            Email = email,
            Password = password
        };
        var client = _factory.CreateClient();
        var json = JsonConvert.SerializeObject(student);
        var body = new StringContent(json, Encoding.UTF8, "application/json");                

        var response = await client.PostAsync("/login", body);
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);

        var responseString = await response.Content.ReadAsStringAsync();
        responseString.Should().Be("Sorry! Student not found!");
    }

    [Trait("Category", "2. Construa o endpoint com ação de Login na API")]
    [Theory(DisplayName = "TestLoginSuccess deve ser executado com sucesso")]
    [InlineData("", "tulio123")]
    [InlineData("marina.novais@betrybe.co", "")]
    [InlineData("", "")]
    public async Task TestSuccessTestLoginBadRequest(string email, string password)
    {
        Student student = new Student {
            Email = email,
            Password = password
        };
        var client = _factory.CreateClient();
        var json = JsonConvert.SerializeObject(student);
        var body = new StringContent(json, Encoding.UTF8, "application/json");                

        var response = await client.PostAsync("/login", body);
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
    }

}
