using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class X3RadioButton : RadioButton
{
	public X3RadioButton()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		DesigntimeCanvas.AddPreviewMouseEnter((DependencyObject)(object)this, OnCanvasMouseEnter);
		DesigntimeCanvas.AddPreviewMouseLeave((DependencyObject)(object)this, OnCanvasMouseLeave);
		DesigntimeCanvas.AddPreviewMouseLeftButtonDown((DependencyObject)(object)this, OnCanvasMouseLeftButtonDown);
		DesigntimeCanvas.AddPreviewMouseLeftButtonUp((DependencyObject)(object)this, OnCanvasMouseLeftButtonUp);
		DesigntimeCanvas.AddPreviewKeyDown((DependencyObject)(object)this, OnCanvasKeyDown);
		DesigntimeCanvas.AddPreviewKeyUp((DependencyObject)(object)this, OnCanvasKeyUp);
		DesignerEditControl.AddSelectedMouseButtonDownHandler((DependencyObject)(object)this, OnSelectedMouseButtonDown);
	}

	private void OnSelectedMouseButtonDown(object sender, RoutedEventArgs e)
	{
		SelectedMouseButtonDownEventArgs e2 = (SelectedMouseButtonDownEventArgs)(object)e;
		OnCanvasMouseLeftButtonDown(sender, e2.MouseButtonEventArgs);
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
		base.OnMouseLeftButtonDown(e);
	}

	private void OnCanvasMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonUp(e);
	}

	private void OnCanvasKeyUp(object sender, KeyEventArgs e)
	{
		base.OnKeyUp(e);
	}

	private void OnCanvasKeyDown(object sender, KeyEventArgs e)
	{
		base.OnKeyDown(e);
	}

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		base.OnGotFocus(e);
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		base.OnLostFocus(e);
	}

	protected override void OnClick()
	{
		base.OnClick();
	}

	protected override void OnToggle()
	{
		base.OnToggle();
	}

	protected override void OnIsPressedChanged(DependencyPropertyChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		base.OnIsPressedChanged(e);
	}
}
