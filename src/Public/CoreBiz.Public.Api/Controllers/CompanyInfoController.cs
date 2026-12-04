using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Public.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CompanyInfoController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new
    {
        CompanyName = "CoreBiz Enterprise",
        Tagline = "Giải pháp sản xuất & vận hành doanh nghiệp",
        Status = "Placeholder API"
    });
}
