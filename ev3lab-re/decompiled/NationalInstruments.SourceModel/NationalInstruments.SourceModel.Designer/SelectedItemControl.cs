using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;

namespace NationalInstruments.SourceModel.Designer;

public class SelectedItemControl : ContentControl
{
	public static readonly DependencyProperty SelectedProperty = DependencyProperty.Register("IsSelected", typeof(bool), typeof(SelectedItemControl), new PropertyMetadata((object)false, (PropertyChangedCallback)OnSelectedChanged));

	public bool IsSelected
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(SelectedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SelectedProperty, (object)value);
		}
	}

	public SelectedItemControl()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		MouseEventHandler val = null;
		MouseEventHandler val2 = null;
		base.DefaultStyleKey = typeof(SelectedItemControl);
		if (val == null)
		{
			val = (object o, MouseEventArgs e) =>
			{
				VisualStateManager.GoToState((Control)(object)this, "MouseOver", true);
			};
		}
		((UIElement)this).MouseEnter += val;
		if (val2 == null)
		{
			val2 = (object o, MouseEventArgs e) =>
			{
				VisualStateManager.GoToState((Control)(object)this, "Normal", true);
			};
		}
		((UIElement)this).MouseLeave += val2;
	}

	protected override AutomationPeer OnCreateAutomationPeer()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		return (AutomationPeer)new FrameworkElementAutomationPeer((FrameworkElement)(object)this);
	}

	private static void OnSelectedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((SelectedItemControl)(object)d).UpdateSelectedState();
	}

	private void UpdateSelectedState()
	{
		VisualStateManager.GoToState((Control)(object)this, IsSelected ? "Selected" : "Unselected", true);
	}

	static SelectedItemControl()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
	}
}
