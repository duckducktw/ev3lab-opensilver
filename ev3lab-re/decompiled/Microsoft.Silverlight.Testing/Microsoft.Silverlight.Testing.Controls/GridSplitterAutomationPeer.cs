using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;

namespace Microsoft.Silverlight.Testing.Controls;

public class GridSplitterAutomationPeer : FrameworkElementAutomationPeer, ITransformProvider
{
	bool ITransformProvider.CanMove => true;

	bool ITransformProvider.CanResize => false;

	bool ITransformProvider.CanRotate => false;

	public GridSplitterAutomationPeer(GridSplitter owner)
		: base((FrameworkElement)(object)owner)
	{
	}

	protected override AutomationControlType GetAutomationControlTypeCore()
	{
		return (AutomationControlType)27;
	}

	protected override string GetClassNameCore()
	{
		return ((object)((FrameworkElementAutomationPeer)this).Owner).GetType().Name;
	}

	public override object GetPattern(PatternInterface patternInterface)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if ((int)patternInterface == 16)
		{
			return this;
		}
		return ((FrameworkElementAutomationPeer)this).GetPattern(patternInterface);
	}

	void ITransformProvider.Move(double x, double y)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		GridSplitter gridSplitter = (GridSplitter)(object)((FrameworkElementAutomationPeer)this).Owner;
		if (!((AutomationPeer)this).IsEnabled())
		{
			throw new ElementNotEnabledException();
		}
		if (!double.IsInfinity(x) && !double.IsNaN(x) && !double.IsInfinity(y) && !double.IsNaN(y))
		{
			gridSplitter.InitializeAndMoveSplitter(x, y);
		}
	}

	void ITransformProvider.Resize(double width, double height)
	{
	}

	void ITransformProvider.Rotate(double degrees)
	{
	}
}
