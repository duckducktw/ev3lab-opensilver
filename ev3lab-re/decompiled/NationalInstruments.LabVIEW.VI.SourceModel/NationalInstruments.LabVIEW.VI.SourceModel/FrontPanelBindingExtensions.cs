using System;
using System.Collections.Generic;
using System.Linq;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public static class FrontPanelBindingExtensions
{
	public static void SetBinding(this XamlElement xamlElement, PropertyIdentifier property, DataItem dataItem)
	{
		VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(xamlElement);
		if (virtualInstrument != null)
		{
			if (dataItem != null)
			{
				virtualInstrument.BindingManager.SetBinding(xamlElement, property, dataItem);
				return;
			}
			throw new ArgumentException("Cannot bind to a null DataItem.", "dataItem");
		}
		throw new ArgumentException("Control model must be connected to a a VirtualInstrument.", "xamlElement");
	}

	public static void RemoveBinding(this XamlElement xamlElement, PropertyIdentifier property)
	{
		VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(xamlElement);
		if (virtualInstrument != null)
		{
			virtualInstrument.BindingManager.RemoveBinding(xamlElement, property);
			return;
		}
		throw new ArgumentException("Control model must be connected to a VirtualInstrument.", "xamlElement");
	}

	public static IEnumerable<DataItemBinding> BoundProperties(this XamlElement xamlElement)
	{
		VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(xamlElement);
		if (virtualInstrument != null)
		{
			return virtualInstrument.BindingManager.GetBoundProperties(xamlElement);
		}
		throw new ArgumentException("Control model must be connected to a FrontPanel.", "xamlElement");
	}

	public static IEnumerable<DataItemDPBinding> DPBindings(this DataItem dataItem)
	{
		if (dataItem.VirtualInstrument != null)
		{
			return (from binding in dataItem.VirtualInstrument.BindingManager.GetBoundControls(dataItem)
				select new DataItemDPBinding(binding.ControlModel, binding.Property)).ToList();
		}
		throw new ArgumentException("DataItem must be connected to a VirtualInstrument.", "dataItem");
	}
}
