using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using NationalInstruments.Controls.Data;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

public partial class AxisOptions : UserControl
{
	private BrushContainer _tickBrushContainer = new BrushContainer();

	private BrushContainer _gridBrushContainer = new BrushContainer();

	private XamlElement _axisModel;

	private XamlElement _majorDivisionsModel;

	private XamlElement _majorGridLinesModel;

	private bool _initializing = true;

	private Range<double> _oldRange;

	private static PropertyIdentifier _scaleKindPropIdentifier = new PropertyIdentifier("ScaleKind");

	private static PropertyIdentifier _majDivisionPropIdentifier = new PropertyIdentifier("MajorDivisions");

	private static PropertyIdentifier _majGridLinesPropIdentifier = new PropertyIdentifier("MajorGridLines");

	private static PropertyIdentifier _adjusterPropIdentifier = new PropertyIdentifier("Adjuster");

	private static PropertyIdentifier _locationPropIdentifier = new PropertyIdentifier("Location");

	private static PropertyIdentifier _rangePropIdentifier = new PropertyIdentifier("Range");

	private static PropertyIdentifier _hScalePropIdentifier = new PropertyIdentifier("HorizontalScale");

	private static PropertyIdentifier _vScalePropIdentifier = new PropertyIdentifier("VerticalScale");

	private static PropertyIdentifier _strokePropertyIdentifier = new PropertyIdentifier("Stroke");

	private static PropertyIdentifier _tickBrushPropIdentifier = new PropertyIdentifier("TickBrush");

	private static PropertyIdentifier _plotsPropIdentifier = new PropertyIdentifier("Plots");

	private static PropertyIdentifier _countPropIdentifier = new PropertyIdentifier("Count");

	private static PropertyIdentifier _tickSizePropIdentifier = new PropertyIdentifier("TickSize");

	internal AxisOptionsInteractor Interactor;















	internal XamlElement AxisModel => _axisModel;

	internal XamlElement MajorDivisionsModel => _majorDivisionsModel;

	internal XamlElement MajorGridLinesModel => _majorGridLinesModel;

	public AxisOptions()
	{
		InitializeComponent();
		Initialize();
		_tickBrushContainer.BrushChanged += TickBrushContainer_BrushChanged;
		((ContentControl)_tickBrush).Content = _tickBrushContainer;
		_tickBrush.Header = _tickBrushContainer;
		_gridBrushContainer.BrushChanged += GridBrushContainer_BrushChanged;
		((ContentControl)_gridBrush).Content = _gridBrushContainer;
		_gridBrush.Header = _gridBrushContainer;
	}

	private void GridBrushContainer_BrushChanged(object sender, EventArgs e)
	{
		if (!_initializing)
		{
			XamlElement referenceProperty = _axisModel.GetReferenceProperty(_majGridLinesPropIdentifier, createIfNotExists: true);
			referenceProperty.SetValueProperty(_strokePropertyIdentifier, _gridBrushContainer.Brush);
		}
	}

	private void TickBrushContainer_BrushChanged(object sender, EventArgs e)
	{
		if (!_initializing)
		{
			XamlElement referenceProperty = _axisModel.GetReferenceProperty(_majDivisionPropIdentifier, createIfNotExists: true);
			referenceProperty.SetValueProperty(_tickBrushPropIdentifier, _tickBrushContainer.Brush);
		}
	}

	private void UpdateInterface()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (_majorDivisionsModel != null)
		{
			_MajTickCount.Value = (int)_majorDivisionsModel.GetValueProperty(_countPropIdentifier);
			DoubleNumericTextBox tickLength = _TickLength;
			Size val = (Size)_majorDivisionsModel.GetValueProperty(_tickSizePropIdentifier);
			tickLength.Value = val.Height;
			DoubleNumericTextBox tickWidth = _TickWidth;
			Size val2 = (Size)_majorDivisionsModel.GetValueProperty(_tickSizePropIdentifier);
			tickWidth.Value = val2.Width;
		}
		double minimum = ((Range<double>)_axisModel.GetValueProperty(_rangePropIdentifier)).Minimum;
		double maximum = ((Range<double>)_axisModel.GetValueProperty(_rangePropIdentifier)).Maximum;
		_Minimum.Value = minimum;
		_Maximum.Value = maximum;
		((Selector)_Adjuster).SelectedItem = (RangeAdjuster)_axisModel.GetValueProperty(_adjusterPropIdentifier);
		((Selector)_Location).SelectedIndex = (((RelativeLocation)_axisModel.GetValueProperty(_locationPropIdentifier) != RelativeLocation.Near) ? 1 : 0);
		((Selector)_Mapping).SelectedIndex = (((RangeScaleKind)_axisModel.GetValueProperty(_scaleKindPropIdentifier) != RangeScaleKind.Linear) ? 1 : 0);
		BrushContainer tickBrushContainer = _tickBrushContainer;
		object valueProperty = _majorDivisionsModel.GetValueProperty(_tickBrushPropIdentifier);
		tickBrushContainer.Brush = (Brush)((valueProperty is Brush) ? valueProperty : null);
		BrushContainer gridBrushContainer = _gridBrushContainer;
		object valueProperty2 = _majorGridLinesModel.GetValueProperty(_strokePropertyIdentifier);
		gridBrushContainer.Brush = (Brush)((valueProperty2 is Brush) ? valueProperty2 : null);
		((FrameworkElement)_tickBrush).DataContext = _tickBrushContainer;
		((FrameworkElement)_gridBrush).DataContext = _gridBrushContainer;
	}

	public void UnregisterEventHandlers()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		((Selector)_Adjuster).SelectionChanged -= _Adjuster_SelectionChanged;
		((Selector)_Location).SelectionChanged -= _Location_SelectionChanged;
		_MajTickCount.ValueChanged -= _MajTickCount_ValChangedEvent;
		_Maximum.ValueChanged -= RangeChangedEvent;
		_Minimum.ValueChanged -= RangeChangedEvent;
		_TickLength.ValueChanged -= _TickLength_ValChangedEvent;
		_TickWidth.ValueChanged -= _TickWidth_ValChangedEvent;
	}

	public void Initialize()
	{
		Interactor = new AxisOptionsInteractor(this);
		((ItemsControl)_Adjuster).ItemsSource = EnumObject.GetValues(typeof(RangeAdjuster));
	}

	public void SetAxis(XamlElement axisModel)
	{
		_axisModel = axisModel;
		_majorDivisionsModel = _axisModel.GetReferenceProperty(_majDivisionPropIdentifier, createIfNotExists: true);
		_majorGridLinesModel = _axisModel.GetReferenceProperty(_majGridLinesPropIdentifier, createIfNotExists: true);
		_initializing = true;
		UpdateInterface();
		_oldRange = new Range<double>(_Minimum.Value, _Maximum.Value);
		_initializing = false;
	}

	private void _Adjuster_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		Interactor.ChangeAdjuster(((Selector)_Adjuster).SelectedItem as RangeAdjuster, _initializing);
	}

	private void _Location_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		Interactor.ChangeLocation((((Selector)_Location).SelectedIndex == 0) ? RelativeLocation.Near : RelativeLocation.Far);
	}

	private void Mapping_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		Interactor.ChangeMapping((((Selector)_Mapping).SelectedIndex == 0) ? RangeScaleKind.Linear : RangeScaleKind.LogarithmBase10, _Minimum.Value, _Maximum.Value, _initializing);
	}

	private void RangeChangedEvent(object sender, ValueChangedEventArgs<double> e)
	{
		Interactor.ChangeRange(_Minimum.Value, _Maximum.Value, _initializing);
	}

	private void _MajTickCount_ValChangedEvent(object sender, ValueChangedEventArgs<int> e)
	{
		Interactor.ChangeMajorTickCount(_MajTickCount.Value, _initializing);
	}

	private void _TickWidth_ValChangedEvent(object sender, ValueChangedEventArgs<double> e)
	{
		Interactor.ChangeMajorTickWidth(_TickWidth.Value, _initializing);
	}

	private void _TickLength_ValChangedEvent(object sender, ValueChangedEventArgs<double> e)
	{
		Interactor.ChangeMajorTickLength(_TickLength.Value, _initializing);
	}

}
