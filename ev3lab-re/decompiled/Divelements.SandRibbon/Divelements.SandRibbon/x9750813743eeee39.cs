using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;

namespace Divelements.SandRibbon;

internal class x9750813743eeee39 : FrameworkElementAutomationPeer, IInvokeProvider
{
	private Button x128517d7ded59312;

	public x9750813743eeee39(Button button)
		: base((FrameworkElement)(object)button)
	{
		x128517d7ded59312 = button;
	}

	protected override AutomationControlType GetAutomationControlTypeCore()
	{
		return (AutomationControlType)0;
	}

	public override object GetPattern(PatternInterface patternInterface)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if ((int)patternInterface == 0)
		{
			return this;
		}
		return ((FrameworkElementAutomationPeer)this).GetPattern(patternInterface);
	}

	protected override string GetNameCore()
	{
		string text = base.GetNameCore();
		if (string.IsNullOrEmpty(text))
		{
			text = x128517d7ded59312.Text;
		}
		return text;
	}

	public void Invoke()
	{
		x128517d7ded59312.x0aeb0f21e01d9348();
	}
}
