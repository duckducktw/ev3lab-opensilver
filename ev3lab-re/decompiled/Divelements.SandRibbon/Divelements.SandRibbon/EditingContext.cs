using System;
using System.ComponentModel;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Divelements.SandRibbon;

public class EditingContext : Control
{
	public static readonly DependencyProperty TextProperty;

	public static readonly DependencyProperty ColorProperty;

	public static readonly DependencyProperty IsAvailableProperty;

	public static readonly DependencyProperty TitleBarBrushProperty;

	private EventHandler x3db697461e130d07;

	private string xa860e35844c20ac7 = string.Empty;

	private Ribbon x7dbf5865e0ab6623;

	private int x271e10535404ecb1;

	public int SortKey
	{
		get
		{
			return x271e10535404ecb1;
		}
		set
		{
			if (value != x271e10535404ecb1)
			{
				x271e10535404ecb1 = value;
				if (Ribbon != null)
				{
					Ribbon.x9ae0f77847889d65();
				}
			}
		}
	}

	public Brush TitleBarBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(TitleBarBrushProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(TitleBarBrushProperty, (object)value);
		}
	}

	public bool IsAvailable
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsAvailableProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(IsAvailableProperty, (object)value);
		}
	}

	[Category("Common")]
	public string Reference
	{
		get
		{
			return xa860e35844c20ac7;
		}
		set
		{
			if (value == null)
			{
				value = string.Empty;
			}
			value = value.ToUpper();
			xa860e35844c20ac7 = value;
			if (Ribbon != null)
			{
				Ribbon.EditingContexts.xf81d8cf76774e95c();
			}
		}
	}

	public Ribbon Ribbon
	{
		get
		{
			return x7dbf5865e0ab6623;
		}
		internal set
		{
			x7dbf5865e0ab6623 = value;
			if (x7dbf5865e0ab6623 != null)
			{
				IsAvailable = DesignerProperties.GetIsInDesignMode((DependencyObject)(object)value);
			}
			else
			{
				IsAvailable = false;
			}
		}
	}

	[Category("Common")]
	public string Text
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(TextProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TextProperty, (object)value);
		}
	}

	[Category("Common")]
	public Color Color
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Color)((DependencyObject)this).GetValue(ColorProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(ColorProperty, (object)value);
		}
	}

	public event EventHandler IsAvailableChanged
	{
		add
		{
			EventHandler eventHandler = x3db697461e130d07;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x3db697461e130d07, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler eventHandler = x3db697461e130d07;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref x3db697461e130d07, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	static EditingContext()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected Obj, but got Unknown
		TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(EditingContext), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)x960926b0f5d831bc));
		ColorProperty = DependencyProperty.Register("Color", typeof(Color), typeof(EditingContext), new PropertyMetadata((object)Colors.Transparent, (PropertyChangedCallback)xb4f3fc6f80401a7e));
		IsAvailableProperty = DependencyProperty.Register("IsAvailable", typeof(bool), typeof(EditingContext), new PropertyMetadata((object)false, (PropertyChangedCallback)xb8bb81ee2b105b34));
		TitleBarBrushProperty = DependencyProperty.Register("TitleBarBrush", typeof(Brush), typeof(EditingContext), new PropertyMetadata((PropertyChangedCallback)null));
	}

	public EditingContext()
	{
		base.DefaultStyleKey = typeof(EditingContext);
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonDown(e);
		if (Ribbon != null && IsAvailable)
		{
			xf68e311296d01448();
			e.Handled = true;
		}
	}

	private void xf68e311296d01448()
	{
		foreach (RibbonTab tab in Ribbon.Tabs)
		{
			if (tab.EditingContext == this)
			{
				Ribbon.SelectedTab = tab;
				break;
			}
		}
	}

	protected virtual void OnIsAvailableChanged(EventArgs e)
	{
		if (x3db697461e130d07 != null)
		{
			x3db697461e130d07(this, e);
		}
	}

	public void Activate(EditingContextActivateMode activateMode)
	{
		if (Ribbon == null)
		{
			throw new InvalidOperationException();
		}
		if (!IsAvailable)
		{
			IsAvailable = true;
			if (activateMode == EditingContextActivateMode.ShowTabsAndSelect && !Ribbon.IsMinimized)
			{
				xf68e311296d01448();
			}
		}
	}

	public void Deactivate()
	{
		if (Ribbon == null)
		{
			throw new InvalidOperationException();
		}
		IsAvailable = false;
	}

	private void x3799366e6a213606()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		LinearGradientBrush val = new LinearGradientBrush();
		val.EndPoint = new Point(0.0, 1.0);
		GradientStopCollection gradientStops = ((GradientBrush)val).GradientStops;
		GradientStop val2 = new GradientStop();
		val2.Offset = -0.1;
		val2.Color = Colors.Transparent;
		((PresentationFrameworkCollection<GradientStop>)(object)gradientStops).Add(val2);
		GradientStopCollection gradientStops2 = ((GradientBrush)val).GradientStops;
		GradientStop val3 = new GradientStop();
		val3.Offset = 0.6;
		val3.Color = ColorPicker.x74bdc417575c0599(Color, Colors.Transparent, 0.5f);
		((PresentationFrameworkCollection<GradientStop>)(object)gradientStops2).Add(val3);
		GradientStopCollection gradientStops3 = ((GradientBrush)val).GradientStops;
		GradientStop val4 = new GradientStop();
		val4.Offset = 1.0;
		val4.Color = Color;
		((PresentationFrameworkCollection<GradientStop>)(object)gradientStops3).Add(val4);
		TitleBarBrush = (Brush)(object)val;
	}

	private static void xb8bb81ee2b105b34(DependencyObject x800a2ad83daa6425, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		EditingContext editingContext = (EditingContext)(object)x800a2ad83daa6425;
		editingContext.OnIsAvailableChanged(EventArgs.Empty);
		if (editingContext.Ribbon != null)
		{
			editingContext.Ribbon.xf81d8cf76774e95c();
		}
	}

	private static object xc61dc89f65d46d62(DependencyObject x800a2ad83daa6425, object xbcea506a33cf9111)
	{
		if (DesignerProperties.GetIsInDesignMode(x800a2ad83daa6425))
		{
			return true;
		}
		return xbcea506a33cf9111;
	}

	private static void x960926b0f5d831bc(DependencyObject x800a2ad83daa6425, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		EditingContext editingContext = (EditingContext)(object)x800a2ad83daa6425;
		if (editingContext.Ribbon != null)
		{
			editingContext.Ribbon.xc597c4041faa1200(editingContext);
		}
	}

	private static void xb4f3fc6f80401a7e(DependencyObject x800a2ad83daa6425, DependencyPropertyChangedEventArgs xfbf34718e704c6bc)
	{
		EditingContext editingContext = (EditingContext)(object)x800a2ad83daa6425;
		editingContext.x3799366e6a213606();
		if (editingContext.Ribbon != null)
		{
			editingContext.Ribbon.xc597c4041faa1200(editingContext);
		}
	}
}
