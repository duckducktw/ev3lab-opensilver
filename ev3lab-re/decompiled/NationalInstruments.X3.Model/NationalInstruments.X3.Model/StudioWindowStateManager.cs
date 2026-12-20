using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.X3.Model;

public class StudioWindowStateManager : DependencyObject
{
	public static readonly DependencyProperty ActivityWindowModeProperty = DependencyProperty.RegisterAttached("ActivityWindowMode", typeof(string), typeof(StudioWindowStateManager), new PropertyMetadata((PropertyChangedCallback)((DependencyObject s, DependencyPropertyChangedEventArgs e) =>
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		VisualStateManager.GoToState((Control)s, (string)e.NewValue, true);
	})));

	public static readonly DependencyProperty ActivityWindowStateProperty = DependencyProperty.RegisterAttached("ActivityWindowState", typeof(string), typeof(StudioWindowStateManager), new PropertyMetadata((PropertyChangedCallback)((DependencyObject s, DependencyPropertyChangedEventArgs e) =>
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		VisualStateManager.GoToState((Control)s, (string)e.NewValue, true);
	})));

	public static readonly DependencyProperty SectionContentProperty = DependencyProperty.RegisterAttached("SectionContent", typeof(string), typeof(StudioWindowStateManager), new PropertyMetadata((PropertyChangedCallback)((DependencyObject s, DependencyPropertyChangedEventArgs e) =>
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		VisualStateManager.GoToState((Control)s, (string)e.NewValue, true);
	})));

	public static readonly DependencyProperty ConnectionCenterStateProperty = DependencyProperty.RegisterAttached("ConnectionCenterState", typeof(string), typeof(StudioWindowStateManager), new PropertyMetadata((PropertyChangedCallback)((DependencyObject s, DependencyPropertyChangedEventArgs e) =>
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		VisualStateManager.GoToState((Control)s, (string)e.NewValue, true);
	})));

	public static readonly DependencyProperty PaletteStateExpandedCollapsedProperty = DependencyProperty.RegisterAttached("PaletteStateExpandedCollapsed", typeof(string), typeof(StudioWindowStateManager), new PropertyMetadata((PropertyChangedCallback)((DependencyObject s, DependencyPropertyChangedEventArgs e) =>
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		VisualStateManager.GoToState((Control)s, (string)e.NewValue, true);
	})));

	public static readonly DependencyProperty RibbonStateProperty = DependencyProperty.RegisterAttached("RibbonState", typeof(string), typeof(StudioWindowStateManager), new PropertyMetadata((PropertyChangedCallback)((DependencyObject s, DependencyPropertyChangedEventArgs e) =>
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		VisualStateManager.GoToState((Control)s, (string)e.NewValue, true);
	})));

	public static string GetActivityWindowMode(DependencyObject obj)
	{
		return (string)obj.GetValue(ActivityWindowModeProperty);
	}

	public static void SetActivityWindowMode(DependencyObject obj, string value)
	{
		obj.SetValue(ActivityWindowModeProperty, (object)value);
	}

	public static string GetActivityWindowState(DependencyObject obj)
	{
		return (string)obj.GetValue(ActivityWindowStateProperty);
	}

	public static void SetActivityWindowState(DependencyObject obj, string value)
	{
		obj.SetValue(ActivityWindowStateProperty, (object)value);
	}

	public static string GetSectionContentProperty(DependencyObject obj)
	{
		return (string)obj.GetValue(SectionContentProperty);
	}

	public static void SetSectionContentProperty(DependencyObject obj, string value)
	{
		obj.SetValue(SectionContentProperty, (object)value);
	}

	public static string GetConnectionCenterStateProperty(DependencyObject obj)
	{
		return (string)obj.GetValue(ConnectionCenterStateProperty);
	}

	public static void SetConnectionCenterStateProperty(DependencyObject obj, string value)
	{
		obj.SetValue(ConnectionCenterStateProperty, (object)value);
	}

	public static string GetPaletteStateExpandedCollapsedProperty(DependencyObject obj)
	{
		return (string)obj.GetValue(PaletteStateExpandedCollapsedProperty);
	}

	public static void SetPaletteStateExpandedCollapsedProperty(DependencyObject obj, string value)
	{
		obj.SetValue(PaletteStateExpandedCollapsedProperty, (object)value);
	}

	public static string GetRibbonStateProperty(DependencyObject obj)
	{
		return (string)obj.GetValue(RibbonStateProperty);
	}

	public static void SetRibbonStateProperty(DependencyObject obj, string value)
	{
		obj.SetValue(RibbonStateProperty, (object)value);
	}

	static StudioWindowStateManager()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected Obj, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected Obj, but got Unknown
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected Obj, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected Obj, but got Unknown
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected Obj, but got Unknown
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected Obj, but got Unknown
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Expected Obj, but got Unknown
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected Obj, but got Unknown
	}
}
