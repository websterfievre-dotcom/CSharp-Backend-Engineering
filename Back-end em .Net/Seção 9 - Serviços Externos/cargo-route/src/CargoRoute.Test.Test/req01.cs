namespace CargoRoute.Test.Test;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using RichardSzalay.MockHttp;
using CargoRoute.UseCase;
using CargoRoute.DTOs;

public class TestReq01 : IClassFixture<WebApplicationFactory<Program>>
{

    public HttpClient _client;

    public TestReq01(WebApplicationFactory<Program> factory)
    {
         _client = factory.CreateClient();
    }
    
    [Trait("CargoRoute", "1. Crie a funcionalidade de calcular distâncias")]
    [Theory(DisplayName = "Crie a funcionalidade de calcular distâncias")]
    [InlineData("/cargo/distance")]
    public async Task TestCalculateDistance(string url)
    {

        var mockClient = new MockHttpMessageHandler();

        var jsonCepA = "{\"cep\" : \"098123456\", \"logradouro\" : \"rua A\", \"bairro\" : \"bairroA\" , \"localidade\" : \"CidadeA\", \"uf\": \"EA\", \"complemento\" : \"a\", \"ibge\":\"0\", \"gia\":\"0\", \"ddd\":\"0\" , \"siafi\":\"0\"}";
        var jsonCepB = "{\"cep\" : \"098123457\", \"logradouro\" : \"rua B\", \"bairro\" : \"bairroB\" , \"localidade\" : \"CidadeB\", \"uf\": \"EB\", \"complemento\" : \"b\", \"ibge\":\"0\", \"gia\":\"0\", \"ddd\":\"0\" , \"siafi\":\"0\"}";
        var jsonCepC = "{\"cep\" : \"098123458\", \"logradouro\" : \"rua C\", \"bairro\" : \"bairroC\" , \"localidade\" : \"CidadeC\", \"uf\": \"EC\", \"complemento\" : \"c\", \"ibge\":\"0\", \"gia\":\"0\", \"ddd\":\"0\" , \"siafi\":\"0\"}";

        mockClient.When($"http://viacep.com.br/ws/098123456/json/").Respond("application/json",jsonCepA);
        mockClient.When($"http://viacep.com.br/ws/098123457/json/").Respond("application/json",jsonCepB);
        mockClient.When($"http://viacep.com.br/ws/098123458/json/").Respond("application/json",jsonCepC);


        var jsonCoordinateA = "[{\"lat\" : \"-3\", \"lon\":\"-50\"}]";
        var jsonCoordinateB = "[{\"lat\" : \"-3\", \"lon\":\"-20\"}]";
        var jsonCoordinateC = "[{\"lat\" : \"-3\", \"lon\":\"-40\"}]";
        mockClient.When($"https://nominatim.openstreetmap.org/*").WithQueryString("street", "rua A,10,bairroA").Respond("application/json", jsonCoordinateA);
        mockClient.When($"https://nominatim.openstreetmap.org/*").WithQueryString("street", "rua B,10,bairroB").Respond("application/json", jsonCoordinateB);
        mockClient.When($"https://nominatim.openstreetmap.org/*").WithQueryString("street", "rua C,10,bairroC").Respond("application/json", jsonCoordinateC);

        var client = new HttpClient(mockClient);

        var calculateDistanceUseCase = new CalculateDistance(client);

        DistanceRequest request = new DistanceRequest();
        request.Origin = new Pointer { Cep = "098123456", Number = "10"};
        request.Destinations = new List<Pointer>();
        request.Destinations.Add(new Pointer { Cep = "098123457", Number = "10"});
        request.Destinations.Add(new Pointer { Cep = "098123458", Number = "10"});

        
        DistanceResponse response = await calculateDistanceUseCase.Execute(request);
        Assert.Contains("098123456", response.Origin.Cep);
        Assert.Contains("10", response.Origin.Number);

        Assert.Contains("098123458", response.Destinations[0].Cep);
        Assert.Contains("10", response.Destinations[0].Number);
        Assert.Equal(1110, response.Destinations[0].DistanceFromOrigin);
        Assert.Equal(1110, response.Destinations[0].DistanceFromPreviousPoint);

        Assert.Contains("098123457", response.Destinations[1].Cep);
        Assert.Contains("10", response.Destinations[1].Number);
        Assert.Equal(3331, response.Destinations[1].DistanceFromOrigin);
        Assert.Equal(2221, response.Destinations[1].DistanceFromPreviousPoint);
    }
}