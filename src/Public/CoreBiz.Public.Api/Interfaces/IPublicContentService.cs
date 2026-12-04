using CoreBiz.Shared.Contracts.Public;

namespace CoreBiz.Public.Api.Interfaces;

public interface IPublicContentService
{
    Task<CompanyProfileDto> GetProfileAsync();
    Task<IReadOnlyList<FeaturedProductDto>> GetFeaturedProductsAsync();
    Task<IReadOnlyList<NewsPostDto>> GetNewsAsync();
    Task<ContactInquiryDto> SubmitInquiryAsync(ContactInquiryDto dto);
    Task<IReadOnlyList<ContactInquiryDto>> GetInquiriesAsync();
}
