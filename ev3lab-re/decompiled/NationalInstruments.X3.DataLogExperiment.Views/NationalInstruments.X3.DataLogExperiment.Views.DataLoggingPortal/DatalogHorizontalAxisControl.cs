using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.Controls;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Primitives.Regions;
using NationalInstruments.X3.DataLogExperiment.ViewModels;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public partial class DatalogHorizontalAxisControl : UserControl
{
	private DoubleAxis _axis;

	public static readonly DependencyProperty RangeProperty = DependencyProperty.Register("Range", typeof(Range<double>), typeof(DatalogHorizontalAxisControl), new PropertyMetadata((PropertyChangedCallback)OnRangeChanged));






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
				_axis.GetDataMapper().DataMapperChanged += DatalogHorizontalAxisControl_DataMapperChanged;
			}
		}
	}

	public DataLogExperimentViewModel ViewModel { get; set; }

	public Range<double> Range
	{
		get
		{
			return (Range<double>)((DependencyObject)this).GetValue(RangeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RangeProperty, (object)value);
		}
	}

	private static void OnRangeChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		DatalogHorizontalAxisControl datalogHorizontalAxisControl = (DatalogHorizontalAxisControl)(object)sender;
		Range<double> range = (Range<double>)args.NewValue;
		((DoubleAxis)((ScalePresenter)datalogHorizontalAxisControl.ScaleRegionPanel.RegionChildren[0]).Scale).Range = range;
	}

	public DatalogHorizontalAxisControl()
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected Obj, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected Obj, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected Obj, but got Unknown
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected Obj, but got Unknown
		InitializeComponent();
		_axis = new DoubleAxis();
		_axis.Range = new Range<double>(0.0, 100.0);
		_axis.Adjuster = RangeAdjuster.None;
		_axis.Orientation = (Orientation)1;
		_axis.Label = "Label";
		_axis.LabelVisibility = (Visibility)1;
		_axis.MajorGridLines = new GridLines();
		_axis.MajorGridLines.Stroke = (Brush)new SolidColorBrush(Colors.Transparent);
		_axis.MajorDivisions = new RangeLabeledDivisions
		{
			TickBrush = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)77, (byte)99, (byte)99)),
			TickSize = new Size(2.0, 6.0)
		};
		_axis.MinorDivisions = new RangeDivisions
		{
			TickBrush = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)77, (byte)99, (byte)99)),
			TickSize = new Size(2.0, 4.0)
		};
		_axis.BaselineStroke = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)77, (byte)99, (byte)99));
		_axis.BaselineStrokeThickness = 2.0;
		((ScalePresenter)ScaleRegionPanel.RegionChildren[0]).Scale = _axis;
	}

	private void DatalogHorizontalAxisControl_DataMapperChanged(object sender, DataMapperChangedEventArgs e)
	{
		ViewModel.XAxisRange = Axis.Range;
	}

	[DebuggerNonUserCode]
	static DatalogHorizontalAxisControl()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
