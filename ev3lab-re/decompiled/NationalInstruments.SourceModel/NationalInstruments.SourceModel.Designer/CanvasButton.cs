using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Input;
using Divelements.SandRibbon;

namespace NationalInstruments.SourceModel.Designer;

public class CanvasButton : Button
{
	public static readonly RoutedEvent ClickEvent = EventManager.RegisterRoutedEvent("CanvasButtonClick", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(CanvasButton));

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event RoutedEventHandler Click
	{
		add
		{
			((UIElement)(object)this).AddHandler(ClickEvent, value);
		}
		remove
		{
			((UIElement)(object)this).RemoveHandler(ClickEvent, value);
		}
	}

	public CanvasButton()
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

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		base.OnGotFocus(e);
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		base.OnLostFocus(e);
	}

	protected override void OnActivate(ActivateEventArgs e)
	{
		base.OnActivate(e);
		((UIElement)this).RaiseEvent(new RoutedEventArgs(ClickEvent, (DependencyObject)(object)this));
	}
}
