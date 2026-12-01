using Application.Abstractions.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Business.Jwks;

[ApiController]
[Route("autenticacao/.well-known")]
public sealed class JwksController(IJwtIssuer jwtIssuer) : ControllerBase
{
    [HttpGet("jwks.json")]
    public IActionResult GetJwks() => Ok(jwtIssuer.GetJwks());
}
