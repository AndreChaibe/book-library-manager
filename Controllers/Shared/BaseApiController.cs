namespace GerenciadorDeLivraria.Controllers.Shared;

using Microsoft.AspNetCore.Mvc;

using GerenciadorDeLivraria.Communication;
using GerenciadorDeLivraria.Validators;

[Route("api/[controller]")]
[ApiController]
public abstract class BaseApiController : ControllerBase
{
    public static List<BookJson> BookList { get; set; } = [];
    protected ActionResult FromValidation(ValidationResult result) => StatusCode(result.StatusCode, result.ErrorMessage);
   
}