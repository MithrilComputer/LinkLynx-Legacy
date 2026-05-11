using LinkLynx.Options;
using LinkLynx.PublicAPI.Interfaces;
using LinkLynx.Tests.SystemTests.Fixtures;
using LinkLynx.Wiring.DI;

namespace LinkLynx.Tests.GeneralFixtures
{
    public static class TestLinkLynxFactory
    {
        public static ILinkLynx CreateLinkLynx(LinkLynxBuildOptions options)
        {
            TestBootStrap bootstrapper = new TestBootStrap();

            ServiceProvider serviceProvider = bootstrapper.CreateDefault(options);

            return serviceProvider.GetRequired<ILinkLynx>();
        }
    }
}
