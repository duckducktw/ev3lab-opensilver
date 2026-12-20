using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Divelements.SandRibbon.Primitives;

namespace Divelements.SandRibbon;

public class ToolBarTray : TypedItemsControl<ToolBar>
{
	public static readonly DependencyProperty LineProperty;

	public static readonly DependencyProperty OffsetProperty;

	static ToolBarTray()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		LineProperty = DependencyProperty.RegisterAttached("Line", typeof(int), typeof(ToolBarTray), new PropertyMetadata((object)0, (PropertyChangedCallback)x273fd2af28db3f04));
		OffsetProperty = DependencyProperty.RegisterAttached("Offset", typeof(double), typeof(ToolBarTray), new PropertyMetadata((object)0.0, (PropertyChangedCallback)xfe654bcb39c5cd90));
	}

	public ToolBarTray()
	{
		base.DefaultStyleKey = typeof(ToolBarTray);
	}

	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		base.PrepareContainerForItemOverride(element, item);
		if (element is ToolBar toolBar)
		{
			toolBar.xff23f6c46f2caa1b = true;
		}
	}

	protected override void ClearContainerForItemOverride(DependencyObject element, object item)
	{
		base.ClearContainerForItemOverride(element, item);
		if (element is ToolBar toolBar)
		{
			toolBar.xff23f6c46f2caa1b = false;
		}
	}

	public static void SetLine(ToolBar element, int value)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		((DependencyObject)element).SetValue(LineProperty, (object)value);
	}

	[Category("Common Properties")]
	public static int GetLine(ToolBar element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return (int)((DependencyObject)element).GetValue(LineProperty);
	}

	private static void x273fd2af28db3f04(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		ToolBar toolBar = (ToolBar)(object)x4bbc2c453c470189;
		if (VisualTreeHelper.GetParent((DependencyObject)(object)toolBar) is ToolBarTrayPanel toolBarTrayPanel)
		{
			((UIElement)toolBarTrayPanel).InvalidateMeasure();
		}
	}

	public static void SetOffset(ToolBar element, double value)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		((DependencyObject)element).SetValue(OffsetProperty, (object)value);
	}

	[Category("Common Properties")]
	public static double GetOffset(ToolBar element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		return (double)((DependencyObject)element).GetValue(OffsetProperty);
	}

	private static void xfe654bcb39c5cd90(DependencyObject x4bbc2c453c470189, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		ToolBar toolBar = (ToolBar)(object)x4bbc2c453c470189;
		if (VisualTreeHelper.GetParent((DependencyObject)(object)toolBar) is ToolBarTrayPanel toolBarTrayPanel)
		{
			((UIElement)toolBarTrayPanel).InvalidateArrange();
		}
	}
}
