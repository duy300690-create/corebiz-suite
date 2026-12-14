using CoreBiz.Public.Api.Interfaces;
using CoreBiz.Shared.Contracts.Public;
using Microsoft.AspNetCore.Mvc;

namespace CoreBiz.Public.Api.Controllers;

[ApiController]
[Route("api/public")]
public class PublicContentController(IPublicContentService contentService) : ControllerBase
{
    [HttpGet("profile")]
    public async Task<ActionResult<CompanyProfileDto>> GetProfileAsync(CancellationToken cancellationToken)
        => Ok(await contentService.GetProfileAsync(cancellationToken));

    [HttpGet("products")]
    public async Task<ActionResult<IReadOnlyList<FeaturedProductDto>>> GetProductsAsync(CancellationToken cancellationToken)
        => Ok(await contentService.GetFeaturedProductsAsync(cancellationToken));

    [HttpGet("news")]
    public async Task<ActionResult<IReadOnlyList<NewsPostDto>>> GetNewsAsync(CancellationToken cancellationToken)
        => Ok(await contentService.GetNewsAsync(cancellationToken));

    [HttpPost("contact")]
    public async Task<ActionResult<ContactInquiryDto>> SubmitContactAsync([FromBody] ContactInquiryDto dto, CancellationToken cancellationToken)
        => Ok(await contentService.SubmitInquiryAsync(dto, cancellationToken));

    [HttpGet("contact")]
    public async Task<ActionResult<IReadOnlyList<ContactInquiryDto>>> GetInquiriesAsync(CancellationToken cancellationToken)
        => Ok(await contentService.GetInquiriesAsync(cancellationToken));
}
