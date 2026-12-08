using CoreBiz.Public.Api.Interfaces;
using CoreBiz.Shared.Contracts.Public;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Public.Api.Controllers;

[ApiController]
[Route("api/public")]
public class PublicContentController(IPublicContentService contentService) : ControllerBase
{
    [HttpGet("profile")]
    public async Task<ActionResult<CompanyProfileDto>> GetProfile()
        => Ok(await contentService.GetProfileAsync());

    [HttpGet("products")]
    public async Task<ActionResult<IReadOnlyList<FeaturedProductDto>>> GetProducts()
        => Ok(await contentService.GetFeaturedProductsAsync());

    [HttpGet("news")]
    public async Task<ActionResult<IReadOnlyList<NewsPostDto>>> GetNews()
        => Ok(await contentService.GetNewsAsync());

    [HttpPost("contact")]
    public async Task<ActionResult<ContactInquiryDto>> SubmitContact([FromBody] ContactInquiryDto dto)
        => Ok(await contentService.SubmitInquiryAsync(dto));

    [HttpGet("contact")]
    public async Task<ActionResult<IReadOnlyList<ContactInquiryDto>>> GetInquiries()
        => Ok(await contentService.GetInquiriesAsync());
}
