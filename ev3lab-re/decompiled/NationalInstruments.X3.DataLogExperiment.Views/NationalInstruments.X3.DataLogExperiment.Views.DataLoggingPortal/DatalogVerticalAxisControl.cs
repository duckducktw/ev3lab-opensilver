using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.ContextHelp;
using NationalInstruments.Controls;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.Data;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.DataLogExperiment.DataServices;
using NationalInstruments.X3.DataLogExperiment.ViewModels;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public partial class DatalogVerticalAxisControl : UserControl, IWeakEventListener, INotifyPropertyChanged
{
	private const double TriggerLockOpacity = 0.25;

	private Tuple<double, double> _rangeScaleVerticalSize = new Tuple<double, double>(15.0, 427.0);

	private bool _mouseDownFlag;

	private Point _cachedMousePosition;

	private double _cachedTriggerTopMargin;

	private double _cachedTriggerGridTopMargin;

	private TriggerControl _cachedTrigger;

	private Grid _cachedTriggerGrid;

	private bool _isTrigger1ValueInitialized;

	private Thickness _zone0SymbolControlMargin = new Thickness(40.0, 18.0, 0.0, 0.0);

	private Thickness _zone1SymbolControlMargin = new Thickness(20.0, 0.0, 1.0, -16.0);

	private Thickness _zone2SymbolControlMargin = new Thickness(20.0, 0.0, 0.0, -17.0);

	private double _triggerTabPosition;

	private DoubleAxis _axis;

	public static readonly DependencyProperty ShowEnabledTriggersProperty = DependencyProperty.Register("ShowEnabledTriggers", typeof(bool), typeof(DatalogVerticalAxisControl), new PropertyMetadata((PropertyChangedCallback)OnShowEnabledTriggersChanged));

	public static readonly DependencyProperty TriggerLockProperty = DependencyProperty.Register("TriggerLock", typeof(bool), typeof(DatalogVerticalAxisControl), new PropertyMetadata((PropertyChangedCallback)OnTriggerLockChanged));

	public static readonly DependencyProperty TriggerColorProperty = DependencyProperty.Register("TriggerColor", typeof(SolidColorBrush), typeof(DatalogVerticalAxisControl), new PropertyMetadata((PropertyChangedCallback)OnTriggerColorChanged));

	public static readonly DependencyProperty IsTrigger0EnabledProperty = DependencyProperty.Register("IsTrigger0Enabled", typeof(bool), typeof(DatalogVerticalAxisControl), new PropertyMetadata((PropertyChangedCallback)OnIsTrigger0EnabledChanged));

	public static readonly DependencyProperty IsTrigger1EnabledProperty = DependencyProperty.Register("IsTrigger1Enabled", typeof(bool), typeof(DatalogVerticalAxisControl), new PropertyMetadata((PropertyChangedCallback)OnIsTrigger1EnabledChanged));

	public static readonly DependencyProperty Trigger0ValueProperty = DependencyProperty.Register("Trigger0Value", typeof(double), typeof(DatalogVerticalAxisControl), new PropertyMetadata((PropertyChangedCallback)OnTrigger0ValueChanged));

	public static readonly DependencyProperty Trigger1ValueProperty = DependencyProperty.Register("Trigger1Value", typeof(double), typeof(DatalogVerticalAxisControl), new PropertyMetadata((PropertyChangedCallback)OnTrigger1ValueChanged));

	public static readonly DependencyProperty EnabledZoneSymbol0Property = DependencyProperty.Register("EnabledZoneSymbol0", typeof(string), typeof(DatalogVerticalAxisControl), new PropertyMetadata((PropertyChangedCallback)OnEnabledZoneSymbol0Changed));

	public static readonly DependencyProperty EnabledZoneSymbol1Property = DependencyProperty.Register("EnabledZoneSymbol1", typeof(string), typeof(DatalogVerticalAxisControl), new PropertyMetadata((PropertyChangedCallback)OnEnabledZoneSymbol1Changed));

	public static readonly DependencyProperty EnabledZoneSymbol2Property = DependencyProperty.Register("EnabledZoneSymbol2", typeof(string), typeof(DatalogVerticalAxisControl), new PropertyMetadata((PropertyChangedCallback)OnEnabledZoneSymbol2Changed));
































	public double TriggerTabPosition
	{
		get
		{
			return _triggerTabPosition;
		}
		set
		{
			if (_triggerTabPosition != value)
			{
				_triggerTabPosition = value;
				Trigger0.TabPosition = value;
				Trigger1.TabPosition = value;
				SetZoneSymbolControlPosition(value);
			}
		}
	}

	public DoubleAxis Axis
	{
		get
		{
			return _axis;
		}
		set
		{
			if (value != _axis)
			{
				_axis = value;
				((ScalePresenter)ScaleRegionPanel.RegionChildren[0]).Scale = value;
				_axis.GetDataMapper().DataMapperChanged += DatalogVerticalAxisControl_DataMapperChanged;
			}
		}
	}

	public DatalogVerticalAxisViewModel ViewModel { get; set; }

	private Range<double> Range
	{
		get
		{
			return ViewModel.Range;
		}
		set
		{
			if (ViewModel.Range != value)
			{
				ViewModel.Range = value;
			}
		}
	}

	public string AxisID { get; set; }

	public WritableGraph ParentGraph { get; set; }

	public bool ShowEnabledTriggers
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ShowEnabledTriggersProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ShowEnabledTriggersProperty, (object)value);
		}
	}

	public bool TriggerLock
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(TriggerLockProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TriggerLockProperty, (object)value);
		}
	}

	public SolidColorBrush TriggerColor
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (SolidColorBrush)((DependencyObject)this).GetValue(TriggerColorProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TriggerColorProperty, (object)value);
		}
	}

	public bool IsTrigger0Enabled
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsTrigger0EnabledProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsTrigger0EnabledProperty, (object)value);
		}
	}

	public bool IsTrigger1Enabled
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsTrigger1EnabledProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsTrigger1EnabledProperty, (object)value);
		}
	}

	public double Trigger0Value
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(Trigger0ValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(Trigger0ValueProperty, (object)value);
		}
	}

	public double Trigger1Value
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(Trigger1ValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(Trigger1ValueProperty, (object)value);
		}
	}

	public string EnabledZoneSymbol0
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(EnabledZoneSymbol0Property);
		}
		set
		{
			((DependencyObject)this).SetValue(EnabledZoneSymbol0Property, (object)value);
		}
	}

	public string EnabledZoneSymbol1
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(EnabledZoneSymbol1Property);
		}
		set
		{
			((DependencyObject)this).SetValue(EnabledZoneSymbol1Property, (object)value);
		}
	}

	public string EnabledZoneSymbol2
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(EnabledZoneSymbol2Property);
		}
		set
		{
			((DependencyObject)this).SetValue(EnabledZoneSymbol2Property, (object)value);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private static void OnShowEnabledTriggersChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		DatalogVerticalAxisControl datalogVerticalAxisControl = (DatalogVerticalAxisControl)(object)sender;
		if ((bool)args.NewValue)
		{
			((UIElement)datalogVerticalAxisControl.Zone0SymbolControl).Visibility = (Visibility)0;
			if (datalogVerticalAxisControl.IsTrigger0Enabled)
			{
				((UIElement)datalogVerticalAxisControl.Trigger0Grid).Visibility = (Visibility)0;
			}
			if (datalogVerticalAxisControl.IsTrigger1Enabled)
			{
				((UIElement)datalogVerticalAxisControl.Trigger1Grid).Visibility = (Visibility)0;
			}
		}
		else
		{
			((UIElement)datalogVerticalAxisControl.Zone0SymbolControl).Visibility = (Visibility)1;
			((UIElement)datalogVerticalAxisControl.Trigger0Grid).Visibility = (Visibility)1;
			((UIElement)datalogVerticalAxisControl.Trigger1Grid).Visibility = (Visibility)1;
		}
	}

	private static void OnTriggerLockChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected Obj, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		DatalogVerticalAxisControl datalogVerticalAxisControl = (DatalogVerticalAxisControl)(object)sender;
		if ((bool)args.NewValue)
		{
			((UIElement)datalogVerticalAxisControl.Trigger0Grid).Opacity = 0.25;
			((UIElement)datalogVerticalAxisControl.Trigger0Grid).IsHitTestVisible = false;
			((UIElement)datalogVerticalAxisControl.Trigger1Grid).Opacity = 0.25;
			((UIElement)datalogVerticalAxisControl.Trigger1Grid).IsHitTestVisible = false;
			((UIElement)datalogVerticalAxisControl.Zone0SymbolControl).Opacity = 0.25;
			datalogVerticalAxisControl.YAxisBorder.BorderBrush = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)106, (byte)106, (byte)106));
		}
		else
		{
			((UIElement)datalogVerticalAxisControl.Trigger0Grid).Opacity = 1.0;
			((UIElement)datalogVerticalAxisControl.Trigger0Grid).IsHitTestVisible = true;
			((UIElement)datalogVerticalAxisControl.Trigger1Grid).Opacity = 1.0;
			((UIElement)datalogVerticalAxisControl.Trigger1Grid).IsHitTestVisible = true;
			((UIElement)datalogVerticalAxisControl.Zone0SymbolControl).Opacity = 1.0;
			datalogVerticalAxisControl.YAxisBorder.BorderBrush = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)66, (byte)176, (byte)253));
		}
	}

	private static void OnTriggerColorChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		DatalogVerticalAxisControl datalogVerticalAxisControl = (DatalogVerticalAxisControl)(object)sender;
		SolidColorBrush val = (SolidColorBrush)args.NewValue;
		datalogVerticalAxisControl.Trigger0.Color = val;
		datalogVerticalAxisControl.Trigger1.Color = val;
		datalogVerticalAxisControl.Zone0SymbolControl.Color = val;
		datalogVerticalAxisControl.Zone1SymbolControl.Color = val;
		datalogVerticalAxisControl.Zone2SymbolControl.Color = val;
		((Shape)datalogVerticalAxisControl.DragScaleLine).Fill = (Brush)(object)val;
	}

	private static void OnIsTrigger0EnabledChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		DatalogVerticalAxisControl datalogVerticalAxisControl = (DatalogVerticalAxisControl)(object)sender;
		bool flag = (bool)args.NewValue;
		if (datalogVerticalAxisControl.ShowEnabledTriggers)
		{
			if (flag)
			{
				((UIElement)datalogVerticalAxisControl.Trigger0Grid).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)datalogVerticalAxisControl.Trigger0Grid).Visibility = (Visibility)1;
			}
		}
	}

	private static void OnIsTrigger1EnabledChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		DatalogVerticalAxisControl datalogVerticalAxisControl = (DatalogVerticalAxisControl)(object)sender;
		bool flag = (bool)args.NewValue;
		if (!datalogVerticalAxisControl.ShowEnabledTriggers)
		{
			return;
		}
		if (flag)
		{
			((UIElement)datalogVerticalAxisControl.Trigger1Grid).Visibility = (Visibility)0;
			if (datalogVerticalAxisControl.Trigger1Value >= datalogVerticalAxisControl.Trigger0Value)
			{
				double trigger0Value = datalogVerticalAxisControl.Trigger0Value;
				double trigger1Value = datalogVerticalAxisControl.Trigger1Value;
				datalogVerticalAxisControl.Trigger1Value = datalogVerticalAxisControl.Range.Minimum;
				datalogVerticalAxisControl.Trigger0Value = trigger1Value;
				datalogVerticalAxisControl.Trigger1Value = trigger0Value;
			}
		}
		else
		{
			((UIElement)datalogVerticalAxisControl.Trigger1Grid).Visibility = (Visibility)1;
		}
	}

	private static void OnTrigger0ValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		DatalogVerticalAxisControl datalogVerticalAxisControl = (DatalogVerticalAxisControl)(object)sender;
		double num = (double)args.NewValue;
		double position = datalogVerticalAxisControl.ConvertTriggerValueToAxisPosition(num);
		if (datalogVerticalAxisControl.IsAxisPositionValid((FrameworkElement)(object)datalogVerticalAxisControl.Trigger0Grid, position))
		{
			datalogVerticalAxisControl.Trigger0.Value = num;
			datalogVerticalAxisControl.SetAxisPosition((FrameworkElement)(object)datalogVerticalAxisControl.Trigger0Grid, position);
		}
	}

	private static void OnTrigger1ValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		DatalogVerticalAxisControl datalogVerticalAxisControl = (DatalogVerticalAxisControl)(object)sender;
		double num = (double)args.NewValue;
		double position = datalogVerticalAxisControl.ConvertTriggerValueToAxisPosition(num);
		if (datalogVerticalAxisControl.IsAxisPositionValid((FrameworkElement)(object)datalogVerticalAxisControl.Trigger1Grid, position))
		{
			datalogVerticalAxisControl.Trigger1.Value = num;
			datalogVerticalAxisControl.SetAxisPosition((FrameworkElement)(object)datalogVerticalAxisControl.Trigger1Grid, position);
		}
		datalogVerticalAxisControl._isTrigger1ValueInitialized = true;
	}

	private static void OnEnabledZoneSymbol0Changed(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		DatalogVerticalAxisControl datalogVerticalAxisControl = (DatalogVerticalAxisControl)(object)sender;
		string symbol = (string)args.NewValue;
		datalogVerticalAxisControl.Zone0SymbolControl.Symbol = symbol;
	}

	private static void OnEnabledZoneSymbol1Changed(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		DatalogVerticalAxisControl datalogVerticalAxisControl = (DatalogVerticalAxisControl)(object)sender;
		string symbol = (string)args.NewValue;
		datalogVerticalAxisControl.Zone1SymbolControl.Symbol = symbol;
	}

	private static void OnEnabledZoneSymbol2Changed(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		DatalogVerticalAxisControl datalogVerticalAxisControl = (DatalogVerticalAxisControl)(object)sender;
		string symbol = (string)args.NewValue;
		datalogVerticalAxisControl.Zone2SymbolControl.Symbol = symbol;
	}

	public DatalogVerticalAxisControl()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		InitializeComponent();
		Axis = new DoubleAxis();
		((ScalePresenter)ScaleRegionPanel.RegionChildren[0]).Scale = Axis;
		((ScalePresenter)ScaleRegionPanel.RegionChildren[0]).ToolTipMinimumValueLabel = Datalogging.TooltipMinimumValue;
		((ScalePresenter)ScaleRegionPanel.RegionChildren[0]).ToolTipMaximumValueLabel = Datalogging.TooltipMaximumValue;
		((ScalePresenter)ScaleRegionPanel.RegionChildren[0]).ContextHelpIdProperty = AttachedProperties.HelpIdProperty;
		Axis.GetDataMapper().DataMapperChanged += DatalogVerticalAxisControl_DataMapperChanged;
		PropertyChangedEventManager.AddListener(Trigger0, this, string.Empty);
		PropertyChangedEventManager.AddListener(Trigger1, this, string.Empty);
	}

	private void Trigger_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		_mouseDownFlag = true;
		_cachedMousePosition = ((MouseEventArgs)e).GetPosition((UIElement)(object)this);
		_cachedTrigger = sender as TriggerControl;
		Thickness margin = ((FrameworkElement)_cachedTrigger).Margin;
		_cachedTriggerTopMargin = margin.Top;
		DependencyObject parent = ((FrameworkElement)_cachedTrigger).Parent;
		_cachedTriggerGrid = (Grid)(object)((parent is Grid) ? parent : null);
		Thickness margin2 = ((FrameworkElement)_cachedTriggerGrid).Margin;
		_cachedTriggerGridTopMargin = margin2.Top;
		e.Handled = true;
		((UIElement)sender).CaptureMouse();
	}

	private void LayoutRoot_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (_mouseDownFlag)
		{
			Point position = e.GetPosition((UIElement)(object)this);
			double num = position.Y - _cachedMousePosition.Y;
			double num2 = _cachedTriggerGridTopMargin + num;
			if (IsAxisPositionValid((FrameworkElement)(object)_cachedTriggerGrid, num2))
			{
				SetAxisPosition((FrameworkElement)(object)_cachedTriggerGrid, num2);
				SetTriggerValue(_cachedTrigger, num2);
			}
		}
	}

	private void LayoutRoot_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		_mouseDownFlag = false;
		((UIElement)sender).ReleaseMouseCapture();
	}

	private void SetTriggerValue(TriggerControl trigger, double value)
	{
		if (((FrameworkElement)trigger).Name == "Trigger0")
		{
			Trigger0Value = ConvertAxisPositionToTriggerValue(value);
		}
		else
		{
			Trigger1Value = ConvertAxisPositionToTriggerValue(value);
		}
	}

	private void SetAxisPosition(FrameworkElement control, double position)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (!double.IsNaN(position))
		{
			Thickness margin = control.Margin;
			double left = margin.Left;
			Thickness margin2 = control.Margin;
			double right = margin2.Right;
			Thickness margin3 = control.Margin;
			control.Margin = new Thickness(left, position, right, margin3.Bottom);
		}
	}

	private bool IsAxisPositionValid(FrameworkElement control, double position)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (control.Name == "Trigger0Grid")
		{
			if (IsTrigger1Enabled)
			{
				if (!_isTrigger1ValueInitialized)
				{
					return true;
				}
				if (position >= _rangeScaleVerticalSize.Item1)
				{
					Thickness margin = ((FrameworkElement)Trigger1Grid).Margin;
					if (position < margin.Top)
					{
						return true;
					}
				}
			}
			else if (position >= _rangeScaleVerticalSize.Item1 && position < _rangeScaleVerticalSize.Item2)
			{
				return true;
			}
		}
		else
		{
			Thickness margin2 = ((FrameworkElement)Trigger0Grid).Margin;
			if (position >= margin2.Top && position <= _rangeScaleVerticalSize.Item2)
			{
				return true;
			}
		}
		return false;
	}

	private double ConvertTriggerValueToAxisPosition(double triggerValue)
	{
		if (triggerValue >= Range.Minimum && triggerValue <= Range.Maximum)
		{
			double num = _rangeScaleVerticalSize.Item2 - _rangeScaleVerticalSize.Item1;
			double num2 = Range.Maximum - Range.Minimum;
			return (Range.Maximum - triggerValue) * (num / num2) + _rangeScaleVerticalSize.Item1;
		}
		return double.NaN;
	}

	private double ConvertAxisPositionToTriggerValue(double axisPosition)
	{
		if (axisPosition <= _rangeScaleVerticalSize.Item2 && axisPosition >= _rangeScaleVerticalSize.Item1)
		{
			double num = _rangeScaleVerticalSize.Item2 - _rangeScaleVerticalSize.Item1;
			double num2 = Range.Maximum - Range.Minimum;
			return Range.Maximum - (axisPosition - _rangeScaleVerticalSize.Item1) * (num2 / num);
		}
		return double.NaN;
	}

	private void SetZoneSymbolControlPosition(double index)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		double num = index * 40.0;
		((FrameworkElement)Zone0SymbolControl).Margin = new Thickness(_zone0SymbolControlMargin.Left + num, _zone0SymbolControlMargin.Top, _zone0SymbolControlMargin.Right, _zone0SymbolControlMargin.Bottom);
		((FrameworkElement)Zone1SymbolControl).Margin = new Thickness(_zone1SymbolControlMargin.Left + num, _zone1SymbolControlMargin.Top, _zone1SymbolControlMargin.Right, _zone1SymbolControlMargin.Bottom);
		((FrameworkElement)Zone2SymbolControl).Margin = new Thickness(_zone2SymbolControlMargin.Left + num, _zone2SymbolControlMargin.Top, _zone2SymbolControlMargin.Right, _zone2SymbolControlMargin.Bottom);
	}

	private void AutoScaleGrid_MouseEnter(object sender, MouseEventArgs e)
	{
		((UIElement)AutoScaleCheckBox).Visibility = (Visibility)0;
	}

	private void AutoScaleGrid_MouseLeave(object sender, MouseEventArgs e)
	{
		((UIElement)AutoScaleCheckBox).Visibility = (Visibility)1;
	}

	private void ToggleAxisScaleFit()
	{
		DoubleAxis doubleAxis = (DoubleAxis)((ScalePresenter)ScaleRegionPanel.RegionChildren[0]).Scale;
		if (!((ToggleButton)AutoScaleCheckBox).IsChecked.HasValue)
		{
			return;
		}
		if (((ToggleButton)AutoScaleCheckBox).IsChecked.Value)
		{
			TypeFilteredCollection<DatalogDataSet, Element> dataSetDictionary = ViewModel.DatalogExperimentModel.DataSetDictionary;
			double num = double.PositiveInfinity;
			double num2 = double.NegativeInfinity;
			foreach (DatalogDataSet item in dataSetDictionary)
			{
				if (item.VerticalAxisID == ViewModel.ID)
				{
					if (item.MinDataPoint < num)
					{
						num = item.MinDataPoint;
					}
					if (item.MaxDataPoint > num2)
					{
						num2 = item.MaxDataPoint;
					}
				}
			}
			if (double.IsPositiveInfinity(num) || double.IsNegativeInfinity(num2))
			{
				num = ViewModel.FitToScaleMin;
				num2 = ViewModel.FitToScaleMax;
			}
			else if (num == num2)
			{
				double num3 = Math.Round(num);
				num = num3 - 1.0;
				num2 = num3 + 1.0;
			}
			if (num == num2)
			{
				num = double.MinValue;
				num2 = double.MaxValue;
			}
			Range<double> adjustedRange;
			using (Buffer<double> buffer = BufferPool.Default.GetBuffer(new double[2] { num, num2 }, Unit.None))
			{
				BufferCollection<double> data = new BufferCollection<double>(buffer);
				IRangeDataMapper<double> mapper = Proxy.UnwrapTo<IRangeDataMapper<double>>(doubleAxis.GetDataMapper());
				adjustedRange = RangeAdjuster.FitVisibleLoosely.GetAdjustedRange(data, mapper);
			}
			doubleAxis.Adjuster = RangeAdjuster.None;
			doubleAxis.Range = new Range<double>(adjustedRange.Minimum, adjustedRange.Maximum);
			ToolTipService.SetToolTip((DependencyObject)(object)AutoScaleCheckBox, (object)Datalogging.TooltipFullScale);
			((DependencyObject)AutoScaleCheckBox).SetValue(AttachedProperties.HelpIdProperty, (object)"DataloggingAutoScale");
		}
		else
		{
			doubleAxis.Adjuster = RangeAdjuster.None;
			doubleAxis.Range = new Range<double>(ViewModel.FitToScaleMin, ViewModel.FitToScaleMax);
			ToolTipService.SetToolTip((DependencyObject)(object)AutoScaleCheckBox, (object)Datalogging.TooltipAutoScale);
			((DependencyObject)AutoScaleCheckBox).SetValue(AttachedProperties.HelpIdProperty, (object)"DataloggingFullScale");
		}
		ParentGraph.Refresh();
	}

	private void AutoScaleCheckBox_Click(object sender, RoutedEventArgs e)
	{
		ToggleAxisScaleFit();
	}

	private void ScaleGrid_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		Thickness margin = ((FrameworkElement)ScaleRegionPanel).Margin;
		double top = margin.Top;
		Thickness margin2 = ((FrameworkElement)ScaleRegionPanel).Margin;
		double num = margin2.Top + ((FrameworkElement)ScaleRegionPanel).ActualHeight;
		Thickness margin3 = ((FrameworkElement)ScaleRegionPanel).Margin;
		_rangeScaleVerticalSize = new Tuple<double, double>(top, num - margin3.Bottom);
		SetAxisPosition((FrameworkElement)(object)Trigger0Grid, ConvertTriggerValueToAxisPosition(Trigger0Value));
		SetAxisPosition((FrameworkElement)(object)Trigger1Grid, ConvertTriggerValueToAxisPosition(Trigger1Value));
	}

	private void DatalogVerticalAxisControl_DataMapperChanged(object sender, DataMapperChangedEventArgs e)
	{
		if (Axis.Range.Minimum != Range.Minimum || Axis.Range.Maximum != Range.Maximum)
		{
			ViewModel.ToggleAxisScaleFit(((ToggleButton)AutoScaleCheckBox).IsChecked.Value, Axis.Range);
		}
		SetAxisPosition((FrameworkElement)(object)Trigger0Grid, ConvertTriggerValueToAxisPosition(Trigger0Value));
		SetAxisPosition((FrameworkElement)(object)Trigger1Grid, ConvertTriggerValueToAxisPosition(Trigger1Value));
		if (IsTrigger0Enabled)
		{
			if (Trigger0Value >= Range.Minimum && Trigger0Value <= Range.Maximum)
			{
				((UIElement)Trigger0Grid).Visibility = (Visibility)0;
				((UIElement)Zone0SymbolControl).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)Trigger0Grid).Visibility = (Visibility)1;
				((UIElement)Zone0SymbolControl).Visibility = (Visibility)1;
			}
		}
		if (IsTrigger1Enabled)
		{
			if (Trigger1Value >= Range.Minimum && Trigger1Value <= Range.Maximum)
			{
				((UIElement)Trigger1Grid).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)Trigger1Grid).Visibility = (Visibility)1;
			}
		}
		DragScaleMaxTextBlock.Text = ConfiguredValueUtilities.GetUserValueString(Math.Round(Range.Maximum, 2));
		DragScaleMinTextBlock.Text = ConfiguredValueUtilities.GetUserValueString(Math.Round(Range.Minimum, 2));
	}

	public void SetDragMode(bool isDragMode)
	{
		if (isDragMode)
		{
			((UIElement)ScaleRegionPanel).Visibility = (Visibility)1;
			((UIElement)DragScaleGrid).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)ScaleRegionPanel).Visibility = (Visibility)0;
			((UIElement)DragScaleGrid).Visibility = (Visibility)1;
		}
	}

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager) && sender is TriggerControl)
		{
			TriggerPropertyChanged(sender, (PropertyChangedEventArgs)e);
		}
		return true;
	}

	private void TriggerPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		string propertyName = e.PropertyName;
		string text;
		if ((text = propertyName) != null && text == "Value")
		{
			if (((FrameworkElement)(TriggerControl)sender).Name == "Trigger0")
			{
				Trigger0Value = Trigger0.Value;
			}
			else
			{
				Trigger1Value = Trigger1.Value;
			}
		}
	}

	[DebuggerNonUserCode]
	static DatalogVerticalAxisControl()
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
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected Obj, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected Obj, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected Obj, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected Obj, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected Obj, but got Unknown
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Expected Obj, but got Unknown
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected Obj, but got Unknown
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Expected Obj, but got Unknown
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Expected Obj, but got Unknown
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Expected Obj, but got Unknown
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Expected Obj, but got Unknown
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Expected Obj, but got Unknown
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Expected Obj, but got Unknown
	}
}
