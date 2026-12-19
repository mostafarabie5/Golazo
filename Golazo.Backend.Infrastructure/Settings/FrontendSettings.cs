using Golazo.Backend.Application.Interfaces;
namespace Golazo.Backend.Infrastructure.Settings
{
    public class FrontendSettings : IFrontendSettings
    {
        public string LoginPageLink { get; set; } = null!;
    }
}
