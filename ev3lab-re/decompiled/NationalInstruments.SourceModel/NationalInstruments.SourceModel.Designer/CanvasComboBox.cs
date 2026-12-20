using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace NationalInstruments.SourceModel.Designer;

public class CanvasComboBox : ComboBoxWithBindingBugWorkaround
{
	public CanvasComboBox()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		DesigntimeCanvas.AddPreviewMouseEnter((DependencyObject)(object)this, OnCanvasMouseEnter);
		DesigntimeCanvas.AddPreviewMouseLeave((DependencyObject)(object)this, OnCanvasMouseLeave);
		DesigntimeCanvas.AddMouseLeftButtonDown((DependencyObject)(object)this, OnCanvasMouseLeftButtonDown);
		DesignerEditControl.AddSelectedMouseButtonDownHandler((DependencyObject)(object)this, OnSelectedMouseButtonDown);
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnSelectedMouseButtonDown(object sender, RoutedEventArgs e)
	{
		SelectedMouseButtonDownEventArgs e2 = (SelectedMouseButtonDownEventArgs)(object)e;
		e2.MouseButtonEventArgs.Handled = false;
		OnCanvasMouseLeftButtonDown(sender, e2.MouseButtonEventArgs);
		e2.MouseButtonEventArgs.Handled = true;
	}

	private void OnCanvasMouseEnter(object sender, MouseEventArgs e)
	{
		base.OnMouseEnter(e);
	}

	private void OnCanvasMouseLeave(object sender, MouseEventArgs e)
	{
		base.OnMouseLeave(e);
	}

	private void OnCanvasMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		bool isDropDownOpen = ((ComboBox)this).IsDropDownOpen;
		base.OnMouseLeftButtonDown(e);
		if (isDropDownOpen == ((ComboBox)this).IsDropDownOpen)
		{
			((ComboBox)this).IsDropDownOpen = !((ComboBox)this).IsDropDownOpen;
		}
	}

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		base.OnGotFocus(e);
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		base.OnLostFocus(e);
	}
}
