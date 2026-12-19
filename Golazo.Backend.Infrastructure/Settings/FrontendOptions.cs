using Golazo.Backend.Application.Interfaces;
namespace Golazo.Backend.Infrastructure.Settings
{
    public class FrontendOptions : IFrontendSettings
    {
        public const string SectionName = "Frontend";

        public string LoginPageLink { get; set; } = null!;
    }
}
