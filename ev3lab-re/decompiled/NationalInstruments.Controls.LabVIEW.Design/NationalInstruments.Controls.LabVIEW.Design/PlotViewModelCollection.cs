using System.Collections.Generic;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class PlotViewModelCollection : XamlElementViewModelCollection
{
	private List<PlotViewModel> _activeViews = new List<PlotViewModel>();

	private GraphAxesViewModel _graphAxesVM;

	private static PropertyIdentifier _rendererPropIdentifier = new PropertyIdentifier("Renderer");

	private static PropertyIdentifier _plotRenderersPropIdentifier = new PropertyIdentifier("PlotRenderers");

	private static PropertyIdentifier _strokePropIdentifier = new PropertyIdentifier("Stroke");

	private static PropertyIdentifier _fillPropIdentifier = new PropertyIdentifier("Fill");

	private static PropertyIdentifier _namePropIdentifier = new PropertyIdentifier("Name");

	private static PropertyIdentifier _hScalePropIdentifier = new PropertyIdentifier("HorizontalScale");

	private static PropertyIdentifier _vScalePropIdentifier = new PropertyIdentifier("VerticalScale");

	public PlotViewModelCollection(GraphPlotsViewModel owner, ListModelElement model, GraphAxesViewModel axesVM)
		: base(owner)
	{
		_graphAxesVM = axesVM;
		Source = model;
	}

	protected override XamlElementViewModel CreateViewModel(XamlElement element)
	{
		PlotViewModel plotViewModel = new PlotViewModel(this, element, _graphAxesVM);
		_activeViews.Add(plotViewModel);
		return plotViewModel;
	}

	protected override XamlElement BuildModelForItem(object item)
	{
		Plot plot = (Plot)item;
		XamlElementFactory exportedValue = Source.Host.CompositionContainer.GetExportedValue<XamlElementFactory>();
		XamlElement xamlElement = exportedValue.FromType(typeof(Plot), new object[0]);
		xamlElement.SetValueProperty(_rendererPropIdentifier, plot.Renderer);
		if (plot.Renderer is PlotRendererGroup plotRendererGroup)
		{
			XamlElement referenceProperty = xamlElement.GetReferenceProperty(_rendererPropIdentifier, createIfNotExists: true);
			ListModelElement listModelElement = referenceProperty.GetReferenceProperty(_plotRenderersPropIdentifier, createIfNotExists: true) as ListModelElement;
			for (int i = 0; i < listModelElement.Count; i++)
			{
				if (plotRendererGroup.PlotRenderers[i] is LinePlotRenderer)
				{
					XamlElement xamlElement2 = listModelElement[i];
					xamlElement2.SetValueProperty(_strokePropIdentifier, xamlElement2.GetValueProperty(_strokePropIdentifier));
				}
				else if (plotRendererGroup.PlotRenderers[i] is PointPlotRenderer)
				{
					XamlElement xamlElement3 = listModelElement[i];
					xamlElement3.SetValueProperty(_strokePropIdentifier, xamlElement3.GetValueProperty(_strokePropIdentifier));
					xamlElement3.SetValueProperty(_fillPropIdentifier, xamlElement3.GetValueProperty(_fillPropIdentifier));
				}
				else if (plotRendererGroup.PlotRenderers[i] is AreaPlotRenderer)
				{
					XamlElement xamlElement4 = listModelElement[i];
					xamlElement4.SetValueProperty(_fillPropIdentifier, xamlElement4.GetValueProperty(_fillPropIdentifier));
				}
				else if (plotRendererGroup.PlotRenderers[i] is BarPlotRenderer)
				{
					XamlElement xamlElement5 = listModelElement[i];
					xamlElement5.SetValueProperty(_strokePropIdentifier, xamlElement5.GetValueProperty(_strokePropIdentifier));
					xamlElement5.SetValueProperty(_fillPropIdentifier, xamlElement5.GetValueProperty(_fillPropIdentifier));
				}
			}
		}
		xamlElement.SetValueProperty(_namePropIdentifier, plot.Label);
		xamlElement.SetValueProperty(_hScalePropIdentifier, plot.HorizontalScale);
		xamlElement.SetValueProperty(_vScalePropIdentifier, plot.VerticalScale);
		return xamlElement;
	}

	protected override void OnViewModelRemoved(XamlElementViewModel model)
	{
		base.OnViewModelRemoved(model);
		_activeViews.Remove((PlotViewModel)model);
	}
}
