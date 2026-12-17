using Microsoft.AspNetCore.Mvc.Testing;
using System.Text;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using SchoolLogin.Models;

namespace SchoolLogin.Test.Test;
public class TestReq03 :  IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public TestReq03(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Trait("Category", "3. Construa endpoint que necessita de autorização")]
    [Theory(DisplayName = "TestSuccessTestHomeSuccess deve ser executado com sucesso")]
    [InlineData("tulio.olivieri@betrybe.com", "Tulio123")]
    [InlineData("marina.novais@betrybe.com", "Marina123")]
    [InlineData("jaqueline.milsted@betrybe.com", "Jack123")]
    [InlineData("arthur.procopio@betrybe.com", "Arthur123")]
    public async Task TestSuccessTestHomeSuccess(string email, string password)
    {
        Student student = new Student {
            Email = email,
            Password = password
        };
        var client = _factory.CreateClient();
        var json = JsonConvert.SerializeObject(student);
        var body = new StringContent(json, Encoding.UTF8, "application/json");                

        var response = await client.PostAsync("/login", body);
        var token = await response.Content.ReadAsStringAsync();

        var clientHome = _factory.CreateClient();
        clientHome.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        var responseHome = await clientHome.GetAsync("/home");
        var responseHomeBody = await responseHome.Content.ReadAsStringAsync();

        responseHome.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        responseHomeBody.Should().Be("Authorized Route");

    }


    [Trait("Category", "3. Construa endpoint que necessita de autorização")]
    [Theory(DisplayName = "TestSuccessTestHomeUnauthorized deve ser executado com sucesso")]
    [InlineData("tulio.olivieri@betrybe.com", "Tulio123")]
    [InlineData("marina.novais@betrybe.com", "Marina123")]
    [InlineData("jaqueline.milsted@betrybe.com", "Jack123")]
    [InlineData("arthur.procopio@betrybe.com", "Arthur123")]
    public async Task TestSuccessTestHomeUnauthorized(string email, string password)
    {

        var clientHome = _factory.CreateClient();
        var responseHome = await clientHome.GetAsync("/home");
        responseHome.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);

    }
   
}
