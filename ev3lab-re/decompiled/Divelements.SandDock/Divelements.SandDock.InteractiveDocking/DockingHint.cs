using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Divelements.SandDock.InteractiveDocking;

[TemplateVisualState(GroupName = "HintType", Name = "LeftWindowEdge")]
[TemplateVisualState(GroupName = "HintType", Name = "WindowMiddle")]
[TemplateVisualState(GroupName = "HintType", Name = "BottomWindowEdge")]
[TemplateVisualState(GroupName = "HintType", Name = "RightWindowEdge")]
[TemplateVisualState(GroupName = "HintType", Name = "ToolWindowGroupMiddle")]
[TemplateVisualState(GroupName = "HintType", Name = "DocumentWindowGroupMiddle")]
[TemplateVisualState(GroupName = "HintType", Name = "TopWindowEdge")]
public class DockingHint : DockingHintBase
{
	public static readonly DependencyProperty DockingOperationProperty;

	private bool xe24ae256293e16b6;

	private WindowGroup x2df2648551d39285;

	private DockingRules x7c92c43084985bae;

	private DockingHintType xaa418eafa7b95bfe;

	internal bool x3452082a8fecf97d
	{
		get
		{
			return xe24ae256293e16b6;
		}
		set
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Expected Obj, but got Unknown
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Expected Obj, but got Unknown
			if (value != xe24ae256293e16b6)
			{
				xe24ae256293e16b6 = value;
				Storyboard val = new Storyboard();
				DoubleAnimation val2 = new DoubleAnimation();
				((Timeline)val2).Duration = new Duration(TimeSpan.FromMilliseconds(200.0));
				val2.To = (xe24ae256293e16b6 ? 1 : 0);
				Storyboard.SetTarget((Timeline)(object)val2, (DependencyObject)(object)this);
				Storyboard.SetTargetProperty((Timeline)(object)val2, new PropertyPath(UIElement.OpacityProperty));
				((PresentationFrameworkCollection<Timeline>)(object)val.Children).Add((Timeline)(object)val2);
				val.Begin();
			}
		}
	}

	internal WindowGroup xba4e4c184d813a0d
	{
		get
		{
			return x2df2648551d39285;
		}
		set
		{
			x2df2648551d39285 = value;
		}
	}

	static DockingHint()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		DockingOperationProperty = DependencyProperty.RegisterAttached("DockingOperation", typeof(DockingOperationType), typeof(DockingHint), new PropertyMetadata((object)DockingOperationType.None));
	}

	internal DockingHint(DockSite dockSite, DockingHintType hintType, DockingRules rules, UIElement displayElement)
		: base(dockSite, displayElement)
	{
		xaa418eafa7b95bfe = hintType;
		x7c92c43084985bae = rules;
		base.DefaultStyleKey = typeof(DockingHint);
		((UIElement)this).Opacity = 0.0;
		if (hintType != DockingHintType.DocumentWindowGroupMiddle)
		{
			Canvas.SetZIndex((UIElement)(object)this, 2);
		}
	}

	protected override Thickness GetMargin()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		if (xba4e4c184d813a0d != null)
		{
			return xba4e4c184d813a0d.xf23ea33e3f122673();
		}
		return xaa418eafa7b95bfe switch
		{
			DockingHintType.TopWindowEdge => new Thickness(0.0, 12.0, 0.0, 0.0), 
			DockingHintType.LeftWindowEdge => new Thickness(12.0, 0.0, 0.0, 0.0), 
			DockingHintType.RightWindowEdge => new Thickness(0.0, 0.0, 12.0, 0.0), 
			DockingHintType.BottomWindowEdge => new Thickness(0.0, 0.0, 0.0, 12.0), 
			_ => base.GetMargin(), 
		};
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		VisualStateManager.GoToState((Control)(object)this, xaa418eafa7b95bfe.ToString(), false);
	}

	internal DockingOperationBase xc5a140008c7e32aa(x49f2d44527a78c38 xfbf34718e704c6bc)
	{
		switch (xaa418eafa7b95bfe)
		{
		case DockingHintType.BottomWindowEdge:
			if (xca783ec36c4e29ed(xfbf34718e704c6bc) == DockingOperationType.DockBottomOutside)
			{
				return new CreateNewContainerOperation(DockSite, DockSide.Bottom, DockSiteEdge.Outside);
			}
			break;
		case DockingHintType.WindowMiddle:
			switch (xca783ec36c4e29ed(xfbf34718e704c6bc))
			{
			case DockingOperationType.DockLeftInside:
				if (x7c92c43084985bae.AllowDockLeft)
				{
					return new CreateNewContainerOperation(DockSite, DockSide.Left, DockSiteEdge.Inside);
				}
				break;
			case DockingOperationType.DockTopInside:
				if (x7c92c43084985bae.AllowDockTop)
				{
					return new CreateNewContainerOperation(DockSite, DockSide.Top, DockSiteEdge.Inside);
				}
				break;
			case DockingOperationType.DockRightInside:
				if (x7c92c43084985bae.AllowDockRight)
				{
					return new CreateNewContainerOperation(DockSite, DockSide.Right, DockSiteEdge.Inside);
				}
				break;
			case DockingOperationType.DockBottomInside:
				if (x7c92c43084985bae.AllowDockBottom)
				{
					return new CreateNewContainerOperation(DockSite, DockSide.Bottom, DockSiteEdge.Inside);
				}
				break;
			case DockingOperationType.TabGeneral:
				if (x7c92c43084985bae.AllowTab && DockSite.DocumentContainer != null)
				{
					return new TabOperation(DockSite.DocumentContainer);
				}
				break;
			}
			break;
		case DockingHintType.ToolWindowGroupMiddle:
		case DockingHintType.DocumentWindowGroupMiddle:
			if (xba4e4c184d813a0d == null)
			{
				break;
			}
			switch (xca783ec36c4e29ed(xfbf34718e704c6bc))
			{
			case DockingOperationType.SplitGroupLeft:
				return new SplitWindowGroupOperation(xba4e4c184d813a0d, DockSide.Left);
			case DockingOperationType.SplitGroupRight:
				return new SplitWindowGroupOperation(xba4e4c184d813a0d, DockSide.Right);
			case DockingOperationType.SplitGroupTop:
				return new SplitWindowGroupOperation(xba4e4c184d813a0d, DockSide.Top);
			case DockingOperationType.SplitGroupBottom:
				return new SplitWindowGroupOperation(xba4e4c184d813a0d, DockSide.Bottom);
			case DockingOperationType.JoinGroup:
				if (x7c92c43084985bae.AllowMerge && xba4e4c184d813a0d.xec3c1f05c8eaa0ba())
				{
					return new JoinWindowGroupOperation(xba4e4c184d813a0d);
				}
				break;
			}
			if (xba4e4c184d813a0d.xbbcc37c87e05da77(xfbf34718e704c6bc))
			{
				return new JoinWindowGroupOperation(x2df2648551d39285);
			}
			break;
		case DockingHintType.LeftWindowEdge:
			if (xca783ec36c4e29ed(xfbf34718e704c6bc) == DockingOperationType.DockLeftOutside)
			{
				return new CreateNewContainerOperation(DockSite, DockSide.Left, DockSiteEdge.Outside);
			}
			break;
		case DockingHintType.TopWindowEdge:
			if (xca783ec36c4e29ed(xfbf34718e704c6bc) != DockingOperationType.DockTopOutside)
			{
				break;
			}
			if (0 == 0)
			{
				return new CreateNewContainerOperation(DockSite, DockSide.Top, DockSiteEdge.Outside);
			}
			goto case DockingHintType.BottomWindowEdge;
		case DockingHintType.RightWindowEdge:
			if (xca783ec36c4e29ed(xfbf34718e704c6bc) == DockingOperationType.DockRightOutside)
			{
				return new CreateNewContainerOperation(DockSite, DockSide.Right, DockSiteEdge.Outside);
			}
			break;
		}
		return null;
	}

	private DockingOperationType xca783ec36c4e29ed(x49f2d44527a78c38 xfbf34718e704c6bc)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		IEnumerable<UIElement> enumerable = VisualTreeHelper.FindElementsInHostCoordinates(xfbf34718e704c6bc.GetPosition(Application.Current.RootVisual), (UIElement)(object)this);
		foreach (UIElement item in enumerable)
		{
			FrameworkElement val = (FrameworkElement)(object)((item is FrameworkElement) ? item : null);
			if (val != null)
			{
				DockingOperationType dockingOperation = GetDockingOperation(val);
				if (dockingOperation != DockingOperationType.None)
				{
					return dockingOperation;
				}
			}
		}
		return DockingOperationType.None;
	}

	private bool x498c9edbaefef944(FrameworkElement xa504b9bb5ba5f862, MouseEventArgs xfbf34718e704c6bc)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (xa504b9bb5ba5f862 != null)
		{
			Rect val = new Rect(0.0, 0.0, xa504b9bb5ba5f862.ActualWidth, xa504b9bb5ba5f862.ActualHeight);
			if (val.Contains(xfbf34718e704c6bc.GetPosition((UIElement)(object)xa504b9bb5ba5f862)))
			{
				return true;
			}
		}
		return false;
	}

	public static void SetDockingOperation(FrameworkElement element, DockingOperationType value)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		((DependencyObject)element).SetValue(DockingOperationProperty, (object)value);
	}

	public static DockingOperationType GetDockingOperation(FrameworkElement element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return (DockingOperationType)((DependencyObject)element).GetValue(DockingOperationProperty);
	}
}
