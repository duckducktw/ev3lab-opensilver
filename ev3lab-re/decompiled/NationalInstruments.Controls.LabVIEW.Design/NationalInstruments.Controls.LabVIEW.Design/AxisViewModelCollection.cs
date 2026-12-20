using System.Collections.Generic;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class AxisViewModelCollection : XamlElementViewModelCollection
{
	private List<AxisViewModel> _activeViews = new List<AxisViewModel>();

	private static PropertyIdentifier _scaleKindPropIdentifier = new PropertyIdentifier("ScaleKind");

	private static PropertyIdentifier _majDivisionPropIdentifier = new PropertyIdentifier("MajorDivisions");

	private static PropertyIdentifier _majGridLinesPropIdentifier = new PropertyIdentifier("MajorGridLines");

	private static PropertyIdentifier _orientation = new PropertyIdentifier("Orientation");

	private static PropertyIdentifier _locationPropIdentifier = new PropertyIdentifier("Location");

	private static PropertyIdentifier _labelPropIdentifier = new PropertyIdentifier("Label");

	public AxisViewModelCollection(GraphAxesViewModel owner, ListModelElement model)
		: base(owner)
	{
		Source = model;
	}

	protected override XamlElementViewModel CreateViewModel(XamlElement element)
	{
		AxisViewModel axisViewModel = new AxisViewModel(this, element);
		_activeViews.Add(axisViewModel);
		return axisViewModel;
	}

	protected override XamlElement BuildModelForItem(object item)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		DoubleAxis doubleAxis = (DoubleAxis)item;
		XamlElementFactory exportedValue = Source.Host.CompositionContainer.GetExportedValue<XamlElementFactory>();
		XamlElement xamlElement = exportedValue.FromType(typeof(DoubleAxis), new object[0]);
		XamlElement value = exportedValue.FromType(typeof(RangeLabeledDivisions), new object[0]);
		xamlElement.SetValueProperty(_majDivisionPropIdentifier, value);
		XamlElement value2 = exportedValue.FromType(typeof(GridLines), new object[0]);
		xamlElement.SetValueProperty(_majGridLinesPropIdentifier, value2);
		xamlElement.SetValueProperty(_orientation, doubleAxis.Orientation);
		xamlElement.SetValueProperty(_locationPropIdentifier, doubleAxis.Location);
		xamlElement.SetValueProperty(_labelPropIdentifier, doubleAxis.Label);
		xamlElement.SetValueProperty(_scaleKindPropIdentifier, doubleAxis.ScaleKind);
		return xamlElement;
	}

	protected override void OnViewModelRemoved(XamlElementViewModel model)
	{
		base.OnViewModelRemoved(model);
		_activeViews.Remove((AxisViewModel)model);
	}
}
