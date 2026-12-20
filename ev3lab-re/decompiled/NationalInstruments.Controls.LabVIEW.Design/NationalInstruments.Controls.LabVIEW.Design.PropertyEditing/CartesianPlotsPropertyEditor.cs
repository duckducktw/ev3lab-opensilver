using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

public partial class CartesianPlotsPropertyEditor : UserControl
{
	private ListModelElement _plotsProxy;

	private GraphModelElement _graphModel;

	internal PlotsPropertyEditorInteractor Interactor;

	public static readonly DependencyProperty PlotsProperty = DependencyProperty.Register("Plots", typeof(PlotCollection), typeof(CartesianPlotsPropertyEditor), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		CartesianPlotsPropertyEditor cartesianPlotsPropertyEditor = (CartesianPlotsPropertyEditor)(object)sender;
		cartesianPlotsPropertyEditor.OnPlotsChanged();
	})));





	internal GraphModelElement GraphModel => _graphModel;

	internal ListModelElement PlotsModel => _plotsProxy;

	public PlotCollection Plots
	{
		get
		{
			return (PlotCollection)((DependencyObject)this).GetValue(PlotsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PlotsProperty, (object)value);
		}
	}

	public CartesianPlotsPropertyEditor()
	{
		InitializeComponent();
		Interactor = new PlotsPropertyEditorInteractor(this);
	}

	private void OnPlotsChanged()
	{
		_propertyListing.ItemsSource = Plots;
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		IUserInterface exportedValue = editSite.Host.CompositionContainer.GetExportedValue<IUserInterface>();
		IList<FrameworkElement> list = (from item in exportedValue.ActiveSelection
			where item.Model is GraphModelElement
			select item.View).ToList();
		int count = list.Count;
		if (count > 1 || Plots == null || count == 0)
		{
			((UIElement)_propertyListing).Visibility = (Visibility)1;
			((UIElement)_addButton).Visibility = (Visibility)1;
			((UIElement)_mixedMessage).Visibility = (Visibility)0;
		}
		else if (count == 1)
		{
			((UIElement)_propertyListing).Visibility = (Visibility)0;
			((UIElement)_addButton).Visibility = (Visibility)0;
			((UIElement)_mixedMessage).Visibility = (Visibility)1;
			_graphModel = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)list[0]) as GraphModelElement;
		}
		if (_graphModel != null)
		{
			_plotsProxy = _graphModel.GetReferenceProperty(new PropertyIdentifier("Plots"), createIfNotExists: true) as ListModelElement;
		}
	}

	private void OnAddClick(object sender, RoutedEventArgs e)
	{
		Interactor.AddPlot();
	}

	private void OnEditClick(object sender, RoutedEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Interactor.LaunchDialog(((FrameworkElement)sender).DataContext as Plot);
	}

	private void OnDeleteClick(object sender, RoutedEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Interactor.DeletePlot(((FrameworkElement)sender).DataContext as Plot);
	}

	[DebuggerNonUserCode]
	static CartesianPlotsPropertyEditor()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
	}
}
