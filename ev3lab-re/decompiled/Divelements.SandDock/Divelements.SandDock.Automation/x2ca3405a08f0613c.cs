using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;

namespace Divelements.SandDock.Automation;

internal class x2ca3405a08f0613c : FrameworkElementAutomationPeer, IWindowProvider, IDockProvider
{
	private ToolWindow x76b3d9d2638e5ecd;

	private DockPosition x7c844f05e4434730 = (DockPosition)5;

	WindowInteractionState IWindowProvider.InteractionState => (WindowInteractionState)2;

	bool IWindowProvider.IsModal => false;

	bool IWindowProvider.IsTopmost => false;

	bool IWindowProvider.Maximizable => false;

	bool IWindowProvider.Minimizable => false;

	WindowVisualState IWindowProvider.VisualState => (WindowVisualState)0;

	DockPosition IDockProvider.DockPosition
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return x8e7241361856d7cd(x76b3d9d2638e5ecd);
		}
	}

	internal x2ca3405a08f0613c(ToolWindow window)
		: base((FrameworkElement)(object)window)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		x76b3d9d2638e5ecd = window;
		window.DockSituationChanged += xa0afd3e6ac88f7e3;
	}

	private void xa0afd3e6ac88f7e3(object xe0292b9ed559da7d, EventArgs xfbf34718e704c6bc)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		DockPosition val = x8e7241361856d7cd(x76b3d9d2638e5ecd);
		((AutomationPeer)this).RaisePropertyChangedEvent(DockPatternIdentifiers.DockPositionProperty, (object)x7c844f05e4434730, (object)val);
		x7c844f05e4434730 = val;
	}

	protected override string GetClassNameCore()
	{
		return "DockableWindow";
	}

	protected override AutomationControlType GetAutomationControlTypeCore()
	{
		return (AutomationControlType)32;
	}

	protected override bool IsOffscreenCore()
	{
		return x76b3d9d2638e5ecd.DockSituation == DockSituation.None;
	}

	public override object GetPattern(PatternInterface patternInterface)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected I4, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		return ((int)patternInterface - 10) switch
		{
			0 => (object)this, 
			2 => (object)this, 
			_ => ((FrameworkElementAutomationPeer)this).GetPattern(patternInterface), 
		};
	}

	protected override string GetNameCore()
	{
		string text = base.GetNameCore();
		if (string.IsNullOrEmpty(text))
		{
			text = x76b3d9d2638e5ecd.Title;
		}
		return text;
	}

	private DockPosition x8e7241361856d7cd(ToolWindow x76b3d9d2638e5ecd)
	{
		if (x76b3d9d2638e5ecd.DockSituation == DockSituation.Docked)
		{
			if (x76b3d9d2638e5ecd.Metadata.LastFixedDockSide != DockSide.Left)
			{
				if (x76b3d9d2638e5ecd.Metadata.LastFixedDockSide != DockSide.Top)
				{
					if (x76b3d9d2638e5ecd.Metadata.LastFixedDockSide != DockSide.Right)
					{
						return (DockPosition)2;
					}
					return (DockPosition)3;
				}
				return (DockPosition)0;
			}
			return (DockPosition)1;
		}
		if (x76b3d9d2638e5ecd.DockSituation != DockSituation.Document)
		{
			return (DockPosition)5;
		}
		return (DockPosition)4;
	}

	protected override void SetFocusCore()
	{
		x76b3d9d2638e5ecd.Open(WindowOpenMethod.OpenSelectActivate);
	}

	private void x5c1ad910b806fd26()
	{
		if (x76b3d9d2638e5ecd.AllowClose)
		{
			x76b3d9d2638e5ecd.Close();
		}
	}

	private void xd0b7a8a47666f15d(WindowVisualState x01b557925841ae51)
	{
	}

	private bool x9fdcad2e5a92f313(int x6dd1e06caa358e7f)
	{
		return true;
	}

	private void xf79b681937901291(DockPosition x88cc036b3409a9b1)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected I4, but got Unknown
		switch ((int)x88cc036b3409a9b1)
		{
		case 1:
			if (x76b3d9d2638e5ecd.DockingRules.AllowDockLeft)
			{
				x76b3d9d2638e5ecd.Dock(WindowOpenMethod.OpenSelectActivate, DockSide.Left);
			}
			break;
		case 0:
			if (x76b3d9d2638e5ecd.DockingRules.AllowDockTop)
			{
				x76b3d9d2638e5ecd.Dock(WindowOpenMethod.OpenSelectActivate, DockSide.Top);
			}
			break;
		case 3:
			if (x76b3d9d2638e5ecd.DockingRules.AllowDockRight)
			{
				x76b3d9d2638e5ecd.Dock(WindowOpenMethod.OpenSelectActivate, DockSide.Right);
			}
			break;
		case 2:
			if (x76b3d9d2638e5ecd.DockingRules.AllowDockBottom)
			{
				x76b3d9d2638e5ecd.Dock(WindowOpenMethod.OpenSelectActivate, DockSide.Bottom);
			}
			break;
		case 4:
			if (x76b3d9d2638e5ecd.DockingRules.AllowTab)
			{
				x76b3d9d2638e5ecd.Document(WindowOpenMethod.OpenSelectActivate);
			}
			break;
		default:
			if (x76b3d9d2638e5ecd.DockingRules.AllowFloat)
			{
				x76b3d9d2638e5ecd.Float(WindowOpenMethod.OpenSelectActivate);
			}
			break;
		}
	}

	void IWindowProvider.Close()
	{
	}

	void IWindowProvider.SetVisualState(WindowVisualState state)
	{
	}

	bool IWindowProvider.WaitForInputIdle(int milliseconds)
	{
		return true;
	}

	void IDockProvider.SetDockPosition(DockPosition dockPosition)
	{
	}
}
