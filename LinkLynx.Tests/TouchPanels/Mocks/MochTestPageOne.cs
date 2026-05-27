using LinkLynx.Core.Attributes;
using LinkLynx.Core.CrestronWrappers;
using LinkLynx.SignalRouting.Implementations.Collections.Pages.Logic;
using LinkLynx.Tests.GeneralMocks;

namespace LinkLynx.Tests.TouchPanels.Mocks
{
    [Page(1)]
    public class TestPage : PageLogicScript
    {
        public static int NumberOfCalls { get; private set; }

        public TestPage(TouchPanelDevice panel) : base(panel)
        {

        }

        public override void SetDefaults()
        {
            NumberOfCalls = 0;
        }

        [Join(TestButtons.Button1)]
        public void TestMethod(SignalEventData args)
        {
            NumberOfCalls++;
        }

        public override void Initialize()
        {
            
        }
    }
}
