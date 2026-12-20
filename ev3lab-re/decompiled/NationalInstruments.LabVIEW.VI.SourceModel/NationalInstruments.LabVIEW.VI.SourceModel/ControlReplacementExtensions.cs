using System;
using System.Collections.Generic;
using System.Linq;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public static class ControlReplacementExtensions
{
	public static void ReplaceWithType(this XamlElement xamlElement, Type newControlType, string entangledProperty)
	{
		VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(xamlElement);
		XamlElement replacement = xamlElement.Host.GetExportedValue<XamlElementFactory>().FromXamlElement(xamlElement, newControlType, new object[0]);
		List<DataItemBinding> bindings = xamlElement.BoundProperties().ToList();
		virtualInstrument.BindingManager.ClearBindings(xamlElement);
		xamlElement.Replace(replacement);
		xamlElement.UpdateDataItemsAfterReplace(bindings, replacement, entangledProperty, virtualInstrument);
	}

	public static void UpdateDataItemsAfterReplace(this XamlElement xamlElement, IEnumerable<DataItemBinding> bindings, XamlElement replacement, string entangledProperty, VirtualInstrument vi)
	{
		IPropertyTypeModerator propertyTypeModerator = ((xamlElement is IProvidePropertyBindingBehavior providePropertyBindingBehavior) ? providePropertyBindingBehavior.CreateModerator() : null);
		IEnumerable<string> enumerable = ((propertyTypeModerator != null && entangledProperty != null) ? propertyTypeModerator.GetEntangledProperties(entangledProperty) : null);
		if (vi == null)
		{
			return;
		}
		foreach (DataItemBinding binding in bindings)
		{
			DataItem dataItem = binding.DataItem;
			if (dataItem != null)
			{
				vi.BindingManager.SetBinding(replacement, binding.Property, dataItem);
				if (enumerable != null && enumerable.Contains(binding.Property.ToString()))
				{
					dataItem.AdaptToDiagramType = false;
				}
			}
		}
	}
}
