using LinkLynx.Engine.Domains.Logic;
using LinkLynx.Engine.Service.Domains;

namespace LinkLynx.Tests.Engine.Mocks
{
    internal class TestDomainScript : DomainScript
    {
        public bool TestRun { get; private set; } = false;
        public bool Initialized { get; private set; } = false;
        public bool Disposed { get; private set; } = false;

        public TestDomainScript(DomainManager parentDomain) : base(parentDomain) { }

        public override void Initialize()
        {
            Initialized = true;
        }

        protected override void OnDispose()
        {
            Disposed = true;
        }

        public void RunTest()
        {
            TestRun = true;
        }
    }
}
