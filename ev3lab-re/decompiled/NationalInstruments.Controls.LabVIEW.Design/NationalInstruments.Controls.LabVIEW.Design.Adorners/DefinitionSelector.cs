using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public partial class DefinitionSelector : UserControl
{
	private Grid _adornedGrid;

	private RowDefinitionsPropertyViewModel _rows;

	private ColumnDefinitionsPropertyViewModel _columns;

	public static readonly DependencyProperty ScaleFactorProperty = DependencyProperty.Register("ScaleFactor", typeof(double), typeof(DefinitionSelector), new PropertyMetadata((object)1.0));



	public double ScaleFactor
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ScaleFactorProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScaleFactorProperty, (object)value);
		}
	}

	public DefinitionSelector(Grid g, DefinitionType type)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected Obj, but got Unknown
		_adornedGrid = g;
		GridModelElement element = (GridModelElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)g);
		if (type == DefinitionType.RowDefinitions)
		{
			_rows = new RowDefinitionsPropertyViewModel(element);
			((FrameworkElement)this).DataContext = _rows;
		}
		else
		{
			_columns = new ColumnDefinitionsPropertyViewModel(element);
			((FrameworkElement)this).DataContext = _columns;
		}
		InitializeComponent();
		Binding val = new Binding("ScaleFactor");
		val.Source = this;
		((FrameworkElement)_selector).SetBinding(DefinitionSelectorListbox.ScaleFactorProperty, val);
		((FrameworkElement)this).Loaded += OnLoaded;
		((FrameworkElement)this).Unloaded += OnUnloaded;
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		((FrameworkElement)_adornedGrid).LayoutUpdated -= OnGridLayoutUpdated;
		((FrameworkElement)_adornedGrid).LayoutUpdated += OnGridLayoutUpdated;
	}

	private void OnUnloaded(object sender, RoutedEventArgs e)
	{
		((FrameworkElement)_adornedGrid).LayoutUpdated -= OnGridLayoutUpdated;
	}

	private void OnGridLayoutUpdated(object sender, EventArgs e)
	{
		if (_rows != null)
		{
			RowDefintionViewModelCollection rowDefintionViewModelCollection = _rows.Collection as RowDefintionViewModelCollection;
			rowDefintionViewModelCollection.InvalidateActualHeights();
		}
		if (_columns != null)
		{
			ColumnDefintionViewModelCollection columnDefintionViewModelCollection = _columns.Collection as ColumnDefintionViewModelCollection;
			columnDefintionViewModelCollection.InvalidateActualWidths();
		}
	}

	[DebuggerNonUserCode]
	static DefinitionSelector()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
	}
}
