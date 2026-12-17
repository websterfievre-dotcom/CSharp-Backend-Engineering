namespace SchoolLogin.Test.Test;
using SchoolLogin.Services;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;

public class TestReq01
{
        [Trait("Category", "1. Crie o serviço gerador de Token")]
        [Fact(DisplayName = "TestTokenGeneratorSuccess deve ser executado com sucesso")]       
        public void TestSuccessTestTokenGeneratorSuccess()
        {   
            var token = new TokenGenerator().Generate();
            token.Should().NotBeNullOrEmpty();

            var keys = token.Split('.');
            keys.Length.Should().Be(3);

            var tokenHandler = new JwtSecurityTokenHandler().ReadJwtToken(token);
            var claim = tokenHandler.Claims.First(claim => claim.Type == ClaimTypes.Country).Value;
            claim.Should().Be("Brazil");
        } 

}