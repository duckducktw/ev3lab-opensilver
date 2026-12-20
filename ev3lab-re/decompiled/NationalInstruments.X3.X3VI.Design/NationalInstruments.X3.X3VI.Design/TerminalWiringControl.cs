using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Wiring;

namespace NationalInstruments.X3.X3VI.Design;

public partial class TerminalWiringControl : UserControl, ITerminalVisual
{
	public Grid EntireVisualGrid => entireVisualGrid;

	private FrameworkElement _overrideTerminalSizingVisual;






	private WireableTerminal Terminal => ((FrameworkElement)this).DataContext as WireableTerminal;

	private bool IsTransactionStarted
	{
		get
		{
			if (Terminal != null && Terminal.Parent != null && Terminal.Parent.TransactionManager != null)
			{
				return Terminal.Parent.TransactionManager.IsTransactionStarted;
			}
			return false;
		}
	}

	private WireTerminal WiringStartTerminal
	{
		get
		{
			if (IsTransactionStarted)
			{
				StartWiringTerminalTransactionTag startWiringTerminalTransactionTag = Terminal.Parent.TransactionManager.ActiveCompositeTransaction.Tags.OfType<StartWiringTerminalTransactionTag>().FirstOrDefault();
				if (startWiringTerminalTransactionTag != null)
				{
					return startWiringTerminalTransactionTag.Terminal;
				}
			}
			return null;
		}
	}


	public bool ShouldShowTerminalNames => false;

	public TerminalWiringControl()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		InitializeComponent();
		((UIElement)this).MouseLeftButtonUp += TerminalWiringControl_MouseLeftButtonUp;
		((FrameworkElement)this).DataContextChanged += TerminalWiringControl_DataContextChanged;
	}

	private void TerminalWiringControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Expected Obj, but got Unknown
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected Obj, but got Unknown
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Expected Obj, but got Unknown
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Expected Obj, but got Unknown
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Expected Obj, but got Unknown
		((UIElement)myImage).Visibility = (Visibility)1;
		if (Terminal == null)
		{
			return;
		}
		if (X3DataTypeHelper.GetX3TypeFromDataType(Terminal.DataType) == X3Type.X3Sequence)
		{
			if (Terminal.Direction == Direction.Input)
			{
				myImage.Source = (ImageSource)new BitmapImage(new Uri("Resources/SequenceInHilight.png", UriKind.Relative));
			}
			else if (Terminal.Direction == Direction.Output)
			{
				myImage.Source = (ImageSource)new BitmapImage(new Uri("Resources/SequenceOutHilight.png", UriKind.Relative));
			}
			((UIElement)myImage).Visibility = (Visibility)0;
			((Shape)myRectangle).Fill = (Brush)(object)Brushes.Transparent;
		}
		else if (Terminal.Direction == Direction.Input)
		{
			((FrameworkElement)myImage).Margin = new Thickness(0.0, -7.0, 0.0, 0.0);
			((UIElement)myImage).Opacity = 0.5;
			((UIElement)myImage).Visibility = (Visibility)0;
			((Shape)myRectangle).Fill = (Brush)(object)Brushes.Transparent;
			if (X3DataTypeHelper.GetX3TypeFromDataType(Terminal.DataType) == X3Type.X3Boolean)
			{
				myImage.Source = (ImageSource)new BitmapImage(new Uri("Resources/InputBooleanHilight.png", UriKind.Relative));
				return;
			}
			if (X3DataTypeHelper.GetX3TypeFromDataType(Terminal.DataType) == X3Type.X3BooleanArray)
			{
				myImage.Source = (ImageSource)new BitmapImage(new Uri("Resources/InputBooleanArrayHilight.png", UriKind.Relative));
				return;
			}
			if (X3DataTypeHelper.GetX3TypeFromDataType(Terminal.DataType) == X3Type.X3Numeric)
			{
				myImage.Source = (ImageSource)new BitmapImage(new Uri("Resources/InputNumericHilight.png", UriKind.Relative));
				return;
			}
			if (X3DataTypeHelper.GetX3TypeFromDataType(Terminal.DataType) == X3Type.X3NumericArray)
			{
				myImage.Source = (ImageSource)new BitmapImage(new Uri("Resources/InputNumericArrayHilight.png", UriKind.Relative));
				return;
			}
			if (X3DataTypeHelper.GetX3TypeFromDataType(Terminal.DataType) == X3Type.X3String)
			{
				myImage.Source = (ImageSource)new BitmapImage(new Uri("Resources/InputStringHilight.png", UriKind.Relative));
				return;
			}
			((Shape)myRectangle).Fill = (Brush)(LinearGradientBrush)((FrameworkElement)this).Resources[(object)"BlueGradientForTerminal"];
			((UIElement)myImage).Visibility = (Visibility)1;
		}
		else
		{
			((Shape)myRectangle).Fill = (Brush)(object)Brushes.Transparent;
		}
	}

	private void TerminalWiringControl_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (Terminal != null)
		{
			WiringTool wiringTool = WiringTool.GetWiringTool((FrameworkElement)(object)this);
			if (wiringTool != null && wiringTool.InWireOperation)
			{
				wiringTool.StartOrEndWiringFromTerminal(Terminal, (FrameworkElement)(object)this);
			}
		}
		e.Handled = true;
	}

	public bool ScaleTo(double scale)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (_overrideTerminalSizingVisual != null)
		{
			Rect visualRect = UIHelpers.GetVisualRect((UIElement)(object)_overrideTerminalSizingVisual, (FrameworkElement)((FrameworkElement)this).Parent);
			((FrameworkElement)this).Width = visualRect.Width;
			((FrameworkElement)this).Height = visualRect.Height;
		}
		else if (((FrameworkElement)this).DataContext is WireableTerminal wireableTerminal)
		{
			((FrameworkElement)this).Width = wireableTerminal.Width * scale;
			((FrameworkElement)this).Height = wireableTerminal.Height * scale;
		}
		return true;
	}

	public void HighlightTerminal(bool highlight)
	{
		((UIElement)wireTerminal).Visibility = (Visibility)1;
		if (Terminal == null)
		{
			return;
		}
		bool flag = false;
		if (WiringStartTerminal != null)
		{
			flag = X3ManhattanWiringBehavior.DoesWireToThisFromThatCauseProblemIgnoringWiringEndConnected(Terminal, WiringStartTerminal.ConnectedWireableTerminal);
		}
		if (flag)
		{
			return;
		}
		if (IsTransactionStarted)
		{
			if (Terminal.Direction != Direction.Output && WiringStartTerminal != null && X3DataTypeHelper.IsDataTypeCompatable(WiringStartTerminal.DataType, Terminal.DataType))
			{
				((UIElement)wireTerminal).Visibility = (Visibility)0;
			}
		}
		else if (Terminal.Direction == Direction.Output)
		{
			((UIElement)wireTerminal).Visibility = (Visibility)0;
		}
	}

	public void OverrideTerminalSizing(FrameworkElement visual)
	{
		_overrideTerminalSizingVisual = visual;
	}

	public Rect UpdateArrangeRect(Rect defaultArrangeRect, Point transformedHotspot, TerminalVisualPositioning determinedPositioning, Terminal terminal, bool isHighlighted)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected Obj, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		WireableTerminal wireableTerminal = terminal as WireableTerminal;
		Rect result = defaultArrangeRect;
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		FrameworkElement val = designer.TryGetVisualForModel(wireableTerminal.Wireable);
		if (val != null && val != null)
		{
			if (_overrideTerminalSizingVisual != null)
			{
				result = UIHelpers.GetVisualRect((UIElement)(object)_overrideTerminalSizingVisual, (FrameworkElement)((FrameworkElement)this).Parent);
			}
			else
			{
				GeneralTransform adornerTransform = DesignerNodeHelpers.GetAdornerTransform((UIElement)(object)this, (UIElement)(object)val);
				Point val2 = adornerTransform.Transform(new Point(0.0, 0.0));
				Point val3 = adornerTransform.Transform(new Point(1.0, 1.0));
				double num = val3.X - val2.X;
				double num2 = val3.Y - val2.Y;
				if (num < 0.0)
				{
					num *= -1.0;
				}
				if (num2 < 0.0)
				{
					num2 *= -1.0;
				}
				Rect visualRect = UIHelpers.GetVisualRect((UIElement)(object)val, (FrameworkElement)((FrameworkElement)this).Parent);
				Rect bounds = wireableTerminal.Bounds;
				double num3 = bounds.Left * num + visualRect.Left;
				Rect bounds2 = wireableTerminal.Bounds;
				double num4 = bounds2.Top * num2 + visualRect.Top;
				Rect bounds3 = wireableTerminal.Bounds;
				double num5 = bounds3.Width * num;
				Rect bounds4 = wireableTerminal.Bounds;
				result = new Rect(num3, num4, num5, bounds4.Height * num2);
			}
		}
		return result;
	}

	public void Initialize(TerminalVisualPositioning positioning)
	{
	}

}
