using System;
using System.Collections;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;

namespace NationalInstruments.SourceModel.Designer;

public partial class ToolTipTool : UserControl, IDesignerTool
{
	private ToolTip _tip;

	private TextBlock _tipContent;

	public static readonly DependencyProperty ToolTipToolProperty = DependencyProperty.Register("ToolTipTool", typeof(ToolTipTool), typeof(DesignerEditControl), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));



	public string TipText
	{
		get
		{
			return _tipContent.Text;
		}
		set
		{
			_tipContent.Text = value;
		}
	}

	public bool IsEditTool => true;

	public bool IsModalTool => false;

	public FrameworkElement Child
	{
		get
		{
			return ((IEnumerable)((Panel)ToolContent).Children).OfType<FrameworkElement>().FirstOrDefault();
		}
		set
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)ToolContent).Children).Clear();
			if (value != null)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)ToolContent).Children).Add((UIElement)(object)value);
			}
		}
	}

	public bool UseCustomEventRouting => true;

	public ToolTipTool()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		InitializeComponent();
		DesigntimeCanvas.AddMouseMove((DependencyObject)(object)this, HandleMouseMove);
		_tip = new ToolTip();
		_tipContent = new TextBlock();
		((ContentControl)_tip).Content = _tipContent;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Tipfor", Justification = "TODO")]
	public void ShowToolTipfor(DependencyObject mouseOver)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (mouseOver != null)
		{
			TipText = ToolTipService.GetToolTip(mouseOver) as string;
			_tip.Placement = ToolTipService.GetPlacement(mouseOver);
			_tip.PlacementTarget = ToolTipService.GetPlacementTarget(mouseOver);
			_tip.IsOpen = !string.IsNullOrEmpty(TipText);
		}
		else
		{
			TipText = string.Empty;
			_tip.IsOpen = false;
		}
	}

	public void Activate(DesignerEditControl designer, Panel designerPanel, bool isAggregate)
	{
		((DependencyObject)designer).SetValue(ToolTipToolProperty, (object)this);
	}

	public void Deactivate(DesignerEditControl designer, bool designerDeactivate, IDesignerTool replacementTool)
	{
		if (GetToolTipTool((FrameworkElement)(object)designer) == this)
		{
			((DependencyObject)designer).SetValue(ToolTipToolProperty, (object)null);
		}
	}

	public void CancelPendingOperations()
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Can't use the base type because Silverlight requires the child type")]
	public static ToolTipTool GetToolTipTool(FrameworkElement source)
	{
		return ((DependencyObject)(object)source).GetInheritedValue(ToolTipToolProperty) as ToolTipTool;
	}

	private void HandleMouseMove(object sender, MouseEventArgs e)
	{
		ProcessMouseMove(new UIPosition((FrameworkElement)(object)this, e));
	}

	internal void ProcessMouseMove(UIPosition position)
	{
		DependencyObject val = (DependencyObject)(object)DesignerNodeHelpers.GetFrameworkElementAtPosition((UIElement)(object)this, position, null);
		string empty = string.Empty;
		FrameworkElement selectableElement = DesignerNodeHelpers.GetSelectableElement(val);
		while (val != null)
		{
			empty = ToolTipService.GetToolTip(val) as string;
			if (!string.IsNullOrEmpty(empty) || (object)val == selectableElement)
			{
				break;
			}
			val = VisualTreeWalker.GetParent(val);
		}
		ShowToolTipfor(val);
	}

}
