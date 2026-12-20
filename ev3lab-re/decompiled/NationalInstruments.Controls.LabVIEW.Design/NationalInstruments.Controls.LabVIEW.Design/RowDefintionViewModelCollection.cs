using System.Collections.Generic;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class RowDefintionViewModelCollection : XamlElementViewModelCollection
{
	private readonly List<RowDefinitionViewModel> _activeViews = new List<RowDefinitionViewModel>();

	private static readonly PropertyIdentifier _heightIdentifier = new PropertyIdentifier("Height");

	private static readonly PropertyIdentifier _minHeightIdentifier = new PropertyIdentifier("MinHeight");

	private static readonly PropertyIdentifier _maxHeightIdentifier = new PropertyIdentifier("MaxHeight");

	public RowDefintionViewModelCollection(CollectionPropertyViewModel owner, ListModelElement model)
		: base(owner)
	{
		Source = model;
	}

	protected override XamlElementViewModel CreateViewModel(XamlElement element)
	{
		RowDefinitionViewModel rowDefinitionViewModel = new RowDefinitionViewModel(this, element);
		_activeViews.Add(rowDefinitionViewModel);
		return rowDefinitionViewModel;
	}

	public void InvalidateActualHeights()
	{
		foreach (RowDefinitionViewModel activeView in _activeViews)
		{
			activeView.InvalidateActualHeight();
		}
	}

	protected override XamlElement BuildModelForItem(object item)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		RowDefinition val = (RowDefinition)item;
		XamlElementFactory exportedValue = Source.Host.CompositionContainer.GetExportedValue<XamlElementFactory>();
		XamlElement xamlElement = exportedValue.FromType(typeof(RowDefinition), new object[0]);
		xamlElement.SetValueProperty(_heightIdentifier, val.Height);
		xamlElement.SetValueProperty(_minHeightIdentifier, val.MinHeight);
		xamlElement.SetValueProperty(_maxHeightIdentifier, val.MaxHeight);
		return xamlElement;
	}

	protected override void OnViewModelRemoved(XamlElementViewModel model)
	{
		base.OnViewModelRemoved(model);
		_activeViews.Remove((RowDefinitionViewModel)model);
	}
}
