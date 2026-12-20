using System.Windows.Controls;

namespace Microsoft.Silverlight.Testing;

public abstract class PresentationTest : WorkItemTest
{
	public Panel TestPanel => UnitTestHarness.TestPanelManager.TestPanel;
}
