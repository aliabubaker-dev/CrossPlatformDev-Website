namespace PersonalInformation.Models;

public sealed record LocationFaq(string Question, string Answer);

public sealed record LocationInfo
{
    public required string Slug { get; init; }
    public required string City { get; init; }
    public required string Region { get; init; }
    public required string Country { get; init; }
    public required string CountryCode { get; init; }   // "IQ" or "CA"
    public required string Tagline { get; init; }
    public required string Intro { get; init; }
    public required string LocalAngle { get; init; }
    public required string[] LocalNeeds { get; init; }
    public required string[] RelatedSlugs { get; init; }
    public required LocationFaq LocalFaq { get; init; }
}