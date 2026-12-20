using System.Collections.Generic;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.LabVIEW.VI.ViewModel;

public class LinkToControl : LinkToItem
{
	public override string IndentedName => Proxy.IndentedControlName();

	public XamlElement Proxy { get; set; }

	public LinkToControl(XamlElement proxy)
	{
		Proxy = proxy;
	}

	public override bool Equals(object obj)
	{
		LinkToControl linkToControl = obj as LinkToControl;
		if (linkToControl != null)
		{
			return linkToControl.Proxy == Proxy;
		}
		return base.Equals(obj);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override void LinkTo(DataAccessorEditor editor)
	{
		PropertyIdentifier previousProperty = null;
		DataItemDPBinding singleBinding = editor.DataItemEditor.SingleBinding;
		if (singleBinding != null)
		{
			previousProperty = singleBinding.PropertyIdentifier;
		}
		IEnumerable<PropertyEntry> bindablePropertyList = DataItemEditor.GetBindablePropertyList(Proxy);
		PropertyIdentifier propertyIdentifier = editor.DataItemEditor.ChoosePropertyForNewControl(Proxy, bindablePropertyList, previousProperty);
		editor.SetSingleBinding(Proxy, propertyIdentifier);
	}
}
