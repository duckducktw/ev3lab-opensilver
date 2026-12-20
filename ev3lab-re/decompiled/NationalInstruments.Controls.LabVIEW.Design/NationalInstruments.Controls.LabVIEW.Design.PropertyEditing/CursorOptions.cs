using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;
using NationalInstruments.PropertyEditing.Design;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

public partial class CursorOptions : UserControl
{
	private static PropertyIdentifier _targetBrushPropIdentifier = new PropertyIdentifier("TargetBrush");

	private static PropertyIdentifier _crosshairBrushPropIdentifier = new PropertyIdentifier("CrosshairBrush");

	private BrushContainer _lineBrushContainer = new BrushContainer();

	private BrushContainer _pointFillContainer = new BrushContainer();

	private static PropertyIdentifier _targetSizePropIdentifier = new PropertyIdentifier("TargetSize");

	private static PropertyIdentifier _snapToDataPropIdentifier = new PropertyIdentifier("SnapToData");

	private static PropertyIdentifier _horizontalCrosshairLengthPropIdentifier = new PropertyIdentifier("HorizontalCrosshairLength");

	private static PropertyIdentifier _verticalCrosshairLengthPropIdentifier = new PropertyIdentifier("VerticalCrosshairLength");

	private static PropertyIdentifier _crosshairThicknessPropIdentifier = new PropertyIdentifier("CrosshairThickness");

	private static PropertyIdentifier _allowablePlotsPropIdentifier = new PropertyIdentifier("AllowablePlots");

	private XamlElement _cursorModel;

	private bool _initializing;

	internal CursorOptionsInteractor Interactor;











	internal XamlElement CursorModel => _cursorModel;

	public CursorOptions()
	{
		InitializeComponent();
		Initialize();
		_lineBrushContainer.BrushChanged += LineBrushContainer_BrushChanged;
		((ContentControl)_lineStroke).Content = _lineBrushContainer;
		_lineStroke.Header = _lineBrushContainer;
		_pointFillContainer.BrushChanged += PointFillContainer_BrushChanged;
		((ContentControl)_pointFill).Content = _pointFillContainer;
		_pointFill.Header = _pointFillContainer;
	}

	private void UpdateInterface()
	{
		BrushContainer lineBrushContainer = _lineBrushContainer;
		object valueProperty = _cursorModel.GetValueProperty(_crosshairBrushPropIdentifier);
		lineBrushContainer.Brush = (Brush)((valueProperty is Brush) ? valueProperty : null);
		BrushContainer pointFillContainer = _pointFillContainer;
		object valueProperty2 = _cursorModel.GetValueProperty(_targetBrushPropIdentifier);
		pointFillContainer.Brush = (Brush)((valueProperty2 is Brush) ? valueProperty2 : null);
		((FrameworkElement)_lineStroke).DataContext = _lineBrushContainer;
		((FrameworkElement)_pointFill).DataContext = _pointFillContainer;
	}

	private void PointFillContainer_BrushChanged(object sender, EventArgs e)
	{
		_cursorModel.SetValueProperty(_targetBrushPropIdentifier, _pointFillContainer.Brush);
	}

	private void LineBrushContainer_BrushChanged(object sender, EventArgs e)
	{
		_cursorModel.SetValueProperty(_crosshairBrushPropIdentifier, _lineBrushContainer.Brush);
	}

	public void Initialize()
	{
		Interactor = new CursorOptionsInteractor(this);
	}

	public void SetCursor(XamlElement cursorModel)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		_cursorModel = cursorModel;
		_initializing = true;
		((Selector)_SnapTypeSelector).SelectionChanged += SnapTypeSelector_SelectionChanged;
		if ((bool)_cursorModel.GetValueProperty(_snapToDataPropIdentifier))
		{
			((Selector)_SnapTypeSelector).SelectedIndex = 0;
		}
		else
		{
			((Selector)_SnapTypeSelector).SelectedIndex = 1;
		}
		_LineWidth.Value = (double)_cursorModel.GetValueProperty(_horizontalCrosshairLengthPropIdentifier);
		_LineWidth.ValueChanged += OnLineWidthValChanged;
		_PointSize.SizeValue = (Size)_cursorModel.GetValueProperty(_targetSizePropIdentifier);
		_PointSize.SizeChanged += PointSize_SizeChanged;
		UpdateInterface();
		_initializing = false;
	}

	private void SnapTypeSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_initializing)
		{
			Interactor.SetProperty(_cursorModel, _snapToDataPropIdentifier, ((Selector)_SnapTypeSelector).SelectedIndex != 0);
			Interactor.SetProperty(_cursorModel, _allowablePlotsPropIdentifier, (((Selector)_SnapTypeSelector).SelectedIndex != 0) ? PlotsToSearch.Single : PlotsToSearch.Any);
		}
	}

	private void OnLineWidthValChanged(object sender, EventArgs e)
	{
		Interactor.SetProperty(_cursorModel, _horizontalCrosshairLengthPropIdentifier, _LineWidth.Value);
		Interactor.SetProperty(_cursorModel, _verticalCrosshairLengthPropIdentifier, _LineWidth.Value);
	}

	private void PointSize_SizeChanged(object sender, EventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Interactor.SetProperty(_cursorModel, _targetSizePropIdentifier, _PointSize.SizeValue);
	}

	private static void AddBinding(DependencyObject source, string path, FrameworkElement target, DependencyProperty targetProperty)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		Binding val = new Binding();
		val.Source = source;
		val.Path = new PropertyPath(path, new object[0]);
		val.Mode = (BindingMode)3;
		Binding val2 = val;
		target.SetBinding(targetProperty, val2);
	}

}
