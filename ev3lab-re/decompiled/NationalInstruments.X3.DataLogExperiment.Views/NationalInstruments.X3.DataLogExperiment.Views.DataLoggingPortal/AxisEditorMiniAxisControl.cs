using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public partial class AxisEditorMiniAxisControl : UserControl
{
	public static readonly DependencyProperty IsNewAxisProperty = DependencyProperty.Register("IsNewAxis", typeof(bool), typeof(AxisEditorMiniAxisControl), new PropertyMetadata((PropertyChangedCallback)OnIsNewAxis));

	public static readonly DependencyProperty AxisColorProperty = DependencyProperty.Register("AxisColor", typeof(SolidColorBrush), typeof(AxisEditorMiniAxisControl), new PropertyMetadata((PropertyChangedCallback)OnAxisColorChanged));

	public static readonly DependencyProperty IsSelectedProperty = DependencyProperty.Register("IsSelected", typeof(bool), typeof(AxisEditorMiniAxisControl), new PropertyMetadata((PropertyChangedCallback)OnIsSelected));








	public bool IsNewAxis
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsNewAxisProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsNewAxisProperty, (object)value);
		}
	}

	public SolidColorBrush AxisColor
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (SolidColorBrush)((DependencyObject)this).GetValue(AxisColorProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(AxisColorProperty, (object)value);
		}
	}

	public bool IsSelected
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsSelectedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsSelectedProperty, (object)value);
		}
	}

	public AxisEditorMiniAxisControl()
	{
		InitializeComponent();
	}

	private static void OnIsNewAxis(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		AxisEditorMiniAxisControl axisEditorMiniAxisControl = (AxisEditorMiniAxisControl)(object)sender;
		if ((bool)args.NewValue)
		{
			((UIElement)axisEditorMiniAxisControl.NewAxisIcon).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)axisEditorMiniAxisControl.NewAxisIcon).Visibility = (Visibility)1;
		}
	}

	private static void OnAxisColorChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		AxisEditorMiniAxisControl axisEditorMiniAxisControl = (AxisEditorMiniAxisControl)(object)sender;
		SolidColorBrush fill = (SolidColorBrush)args.NewValue;
		((Shape)axisEditorMiniAxisControl.ScalePath).Fill = (Brush)(object)fill;
	}

	private static void OnIsSelected(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		AxisEditorMiniAxisControl axisEditorMiniAxisControl = (AxisEditorMiniAxisControl)(object)sender;
		if ((bool)args.NewValue)
		{
			axisEditorMiniAxisControl.AxisBorder.BorderThickness = new Thickness(3.0);
			axisEditorMiniAxisControl.AxisBorder.BorderBrush = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)0, (byte)150, byte.MaxValue));
		}
		else
		{
			axisEditorMiniAxisControl.AxisBorder.BorderThickness = new Thickness(1.0);
			axisEditorMiniAxisControl.AxisBorder.BorderBrush = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)100, (byte)100, (byte)100));
		}
	}

	private void AxisBorder_MouseEnter(object sender, MouseEventArgs e)
	{
		((UIElement)MouseOverBorder).Visibility = (Visibility)0;
	}

	private void AxisBorder_MouseLeave(object sender, MouseEventArgs e)
	{
		((UIElement)MouseOverBorder).Visibility = (Visibility)1;
	}

	[DebuggerNonUserCode]
	static AxisEditorMiniAxisControl()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
	}
}
