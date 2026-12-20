using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.DataLogExperiment.DataServices;
using NationalInstruments.X3.DataLogExperiment.ViewModels;

namespace NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;

public partial class PlotStyleEditorControl : UserControl, ICreatePopup<DatalogPlotStyle>, IWeakEventListener
{
	public FrameworkElement PositioningUIElement => (FrameworkElement)(object)LayoutRoot;

	private PlotStyleEditorControlConfiguratorHelper _plotStyleEditorControlConfiguratorHelper;

	private DatalogPlotColorIndex _plotColorIndex;

	private DatalogPointShape _plotPointShape;











	public DatalogDataSetViewModel ViewModel => (DatalogDataSetViewModel)((FrameworkElement)this).DataContext;

	public DatalogPlotColorIndex PlotColorIndex
	{
		get
		{
			return _plotColorIndex;
		}
		set
		{
			if (value != _plotColorIndex || value == DatalogPlotColorIndex.Unknown)
			{
				_plotColorIndex = value;
				SetPlotStyleButtonColor(_plotColorIndex);
			}
		}
	}

	public DatalogPointShape PlotPointShape
	{
		get
		{
			return _plotPointShape;
		}
		set
		{
			_plotPointShape = value;
			((UIElement)NoStyle).Visibility = (Visibility)1;
			((UIElement)OpenCircle).Visibility = (Visibility)1;
			((UIElement)OpenSquare).Visibility = (Visibility)1;
			((UIElement)FilledCircle).Visibility = (Visibility)1;
			((UIElement)FilledSquare).Visibility = (Visibility)1;
			((UIElement)Plus).Visibility = (Visibility)1;
			((UIElement)X).Visibility = (Visibility)1;
			switch (value)
			{
			case DatalogPointShape.NoStyle:
				((UIElement)NoStyle).Visibility = (Visibility)0;
				break;
			case DatalogPointShape.OpenCircle:
				((UIElement)OpenCircle).Visibility = (Visibility)0;
				break;
			case DatalogPointShape.OpenSquare:
				((UIElement)OpenSquare).Visibility = (Visibility)0;
				break;
			case DatalogPointShape.FilledCircle:
				((UIElement)FilledCircle).Visibility = (Visibility)0;
				break;
			case DatalogPointShape.FilledSquare:
				((UIElement)FilledSquare).Visibility = (Visibility)0;
				break;
			case DatalogPointShape.Plus:
				((UIElement)Plus).Visibility = (Visibility)0;
				break;
			case DatalogPointShape.X:
				((UIElement)X).Visibility = (Visibility)0;
				break;
			}
		}
	}

	public bool CanBeConfigured => true;

	public FrameworkElement ClickableUIElement => null;

	public bool OnDiagramCanvas => false;


	public ITransactionManager TransactionManager => null;

	public PlotStyleEditorControl()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		InitializeComponent();
		_plotStyleEditorControlConfiguratorHelper = new PlotStyleEditorControlConfiguratorHelper(this);
		SetPlotStyleButtonColor(DatalogPlotColorIndex.Black0);
		((FrameworkElement)this).DataContextChanged += PlotStyleEditorControl_DataContextChanged;
	}

	private void PlotStyleEditorControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		PropertyChangedEventManager.AddListener(ViewModel, this, string.Empty);
		PlotColorIndex = DatalogPlotColor.GetIndexFromColor(((object)ViewModel.Color.Color/*cast due to constrained. prefix*/).ToString());
		PlotPointShape = ViewModel.PlotPointShape;
	}

	private void PlotStyleEditorButton_Click(object sender, RoutedEventArgs e)
	{
		_plotStyleEditorControlConfiguratorHelper.ManuallyShowPopup();
	}

	private void LayoutRoot_MouseEnter(object sender, MouseEventArgs e)
	{
		SetPlotStyleButtonColor(DatalogPlotColorIndex.HighlightColor);
	}

	private void LayoutRoot_MouseLeave(object sender, MouseEventArgs e)
	{
		SetPlotStyleButtonColor(PlotColorIndex);
	}

	private void SetPlotStyleButtonColor(DatalogPlotColorIndex index)
	{
		SolidColorBrush val = ((index != DatalogPlotColorIndex.Unknown) ? ColorHelpers.ConvertHexStringToSolidColorBrush(DatalogPlotColor.GetColorFromIndex(index)) : ViewModel.Color);
		((Shape)NoStyle).Fill = (Brush)(object)val;
		((Shape)OpenCircle).Stroke = (Brush)(object)val;
		((Shape)OpenSquare).Stroke = (Brush)(object)val;
		((Shape)FilledCircle).Stroke = (Brush)(object)val;
		((Shape)FilledCircle).Fill = (Brush)(object)val;
		((Shape)FilledSquare).Stroke = (Brush)(object)val;
		((Shape)FilledSquare).Fill = (Brush)(object)val;
		((Shape)Plus).Fill = (Brush)(object)val;
		((Shape)X).Fill = (Brush)(object)val;
	}

	public DatalogPlotStyle GetCurrentValue()
	{
		DatalogPlotStyle datalogPlotStyle = new DatalogPlotStyle();
		datalogPlotStyle.PlotPointShape = PlotPointShape;
		datalogPlotStyle.PlotColorIndex = PlotColorIndex;
		return datalogPlotStyle;
	}

	public void OnMouseEnter()
	{
	}

	public void OnMouseLeave()
	{
	}

	public void OnMouseLeftButtonDown()
	{
	}

	public void SetConfiguredValue(DatalogPlotStyle configuredValue)
	{
		PlotPointShape = configuredValue.PlotPointShape;
		PlotColorIndex = configuredValue.PlotColorIndex;
		ViewModel.Color = ColorHelpers.ConvertHexStringToSolidColorBrush(DatalogPlotColor.GetColorFromIndex(PlotColorIndex));
		ViewModel.PlotPointShape = PlotPointShape;
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager) && sender is DatalogDataSetViewModel)
		{
			ViewModelPropertyChanged(sender, (PropertyChangedEventArgs)e);
		}
		return true;
	}

	private void ViewModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		switch (e.PropertyName)
		{
		case "Color":
			PlotColorIndex = DatalogPlotColor.GetIndexFromColor(((object)ViewModel.Color.Color/*cast due to constrained. prefix*/).ToString());
			break;
		case "PlotPointShape":
			PlotPointShape = ViewModel.PlotPointShape;
			break;
		}
	}

}
