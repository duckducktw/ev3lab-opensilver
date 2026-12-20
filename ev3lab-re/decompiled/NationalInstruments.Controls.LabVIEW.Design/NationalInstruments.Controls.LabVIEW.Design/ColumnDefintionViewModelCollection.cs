using System.Collections.Generic;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class ColumnDefintionViewModelCollection : XamlElementViewModelCollection
{
	private readonly List<ColumnDefinitionViewModel> _activeViews = new List<ColumnDefinitionViewModel>();

	private static readonly PropertyIdentifier _widthIdentifier = new PropertyIdentifier("Width");

	private static readonly PropertyIdentifier _minWidthIdentifier = new PropertyIdentifier("MinWidth");

	private static readonly PropertyIdentifier _maxWidthIdentifier = new PropertyIdentifier("MaxWidth");

	public ColumnDefintionViewModelCollection(CollectionPropertyViewModel owner, ListModelElement model)
		: base(owner)
	{
		Source = model;
	}

	protected override XamlElementViewModel CreateViewModel(XamlElement element)
	{
		ColumnDefinitionViewModel columnDefinitionViewModel = new ColumnDefinitionViewModel(this, element);
		_activeViews.Add(columnDefinitionViewModel);
		return columnDefinitionViewModel;
	}

	public void InvalidateActualWidths()
	{
		foreach (ColumnDefinitionViewModel activeView in _activeViews)
		{
			activeView.InvalidateActualWidth();
		}
	}

	protected override XamlElement BuildModelForItem(object item)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		ColumnDefinition val = (ColumnDefinition)item;
		XamlElementFactory exportedValue = Source.Host.CompositionContainer.GetExportedValue<XamlElementFactory>();
		XamlElement xamlElement = exportedValue.FromType(typeof(ColumnDefinition), new object[0]);
		xamlElement.SetValueProperty(_widthIdentifier, val.Width);
		xamlElement.SetValueProperty(_minWidthIdentifier, val.MinWidth);
		xamlElement.SetValueProperty(_maxWidthIdentifier, val.MaxWidth);
		return xamlElement;
	}

	protected override void OnViewModelRemoved(XamlElementViewModel model)
	{
		base.OnViewModelRemoved(model);
		_activeViews.Remove((ColumnDefinitionViewModel)model);
	}
}
