using CoreBiz.Shared.Contracts.Public;

namespace CoreBiz.Public.Api.Interfaces;

public interface IPublicContentService
{
    Task<CompanyProfileDto> GetProfileAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FeaturedProductDto>> GetFeaturedProductsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<NewsPostDto>> GetNewsAsync(CancellationToken cancellationToken = default);
    Task<ContactInquiryDto> SubmitInquiryAsync(ContactInquiryDto dto, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ContactInquiryDto>> GetInquiriesAsync(CancellationToken cancellationToken = default);
}
