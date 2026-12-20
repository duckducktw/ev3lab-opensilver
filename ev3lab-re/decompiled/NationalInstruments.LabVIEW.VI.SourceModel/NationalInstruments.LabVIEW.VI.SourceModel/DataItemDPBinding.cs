using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class DataItemDPBinding
{
	public XamlElement Control { get; private set; }

	public PropertyIdentifier PropertyIdentifier { get; private set; }

	public bool IsDefaultProperty
	{
		get
		{
			if (Control.TryGetDefaultDependencyProperty(out var info))
			{
				return info.PropertyName == PropertyIdentifier;
			}
			return false;
		}
	}

	public DataItemDPBinding(XamlElement proxy, PropertyIdentifier propertyName)
	{
		Control = proxy;
		PropertyIdentifier = propertyName;
	}

	public override bool Equals(object obj)
	{
		if (obj is DataItemDPBinding dataItemDPBinding)
		{
			if (dataItemDPBinding.Control == Control)
			{
				return dataItemDPBinding.PropertyIdentifier == PropertyIdentifier;
			}
			return false;
		}
		return base.Equals(obj);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override string ToString()
	{
		return QualifiedName.ToStringOrDefault(Control.Name) + "." + PropertyIdentifier.Name;
	}
}
