using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using NationalInstruments.Controls.Data;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class ColorScaleMarkersViewModelCollection : XamlElementViewModelCollection
{
	private static PropertyIdentifier _valuePropIdentifier = new PropertyIdentifier("Value");

	private static PropertyIdentifier _colorPropIdentifier = new PropertyIdentifier("Color");

	public ColorScaleMarkersViewModelCollection(IntensityGraphColorScaleViewModel owner, ListModelElement model)
		: base(owner)
	{
		Source = model;
	}

	protected override XamlElementViewModel CreateViewModel(XamlElement element)
	{
		return new ColorScaleMarkerViewModel(this, element, Source);
	}

	protected override XamlElement BuildModelForItem(object item)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		ColorScaleMarker colorScaleMarker = (ColorScaleMarker)item;
		XamlElementFactory exportedValue = Source.Host.CompositionContainer.GetExportedValue<XamlElementFactory>();
		XamlElement xamlElement = exportedValue.FromType(typeof(ColorScaleMarker), new object[0]);
		xamlElement.SetValueProperty(_valuePropIdentifier, colorScaleMarker.Value);
		xamlElement.SetValueProperty(_colorPropIdentifier, colorScaleMarker.Color);
		return xamlElement;
	}

	public void OrderMarkers()
	{
		WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.RemoveListener(Source, this);
		List<XamlElementViewModel> list = this.OrderBy((XamlElementViewModel p) => ((ColorScaleMarkerViewModel)p).Value).ToList();
		ElementViews.Clear();
		using (IActiveTransaction activeTransaction = Source.TransactionManager.BeginTransaction("Changing color scale marker order", TransactionPurpose.User))
		{
			Source.Clear();
			foreach (XamlElementViewModel item in list)
			{
				ElementViews.Add(item);
				Source.Add(item.Model);
			}
			activeTransaction.Commit();
		}
		WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(Source, this);
		RaiseCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
	}

	protected override void OnViewModelRemoved(XamlElementViewModel model)
	{
		base.OnViewModelRemoved(model);
	}
}
