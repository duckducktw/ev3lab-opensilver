using System.Collections.Generic;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.SourceModel.PropertyEditing;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportXamlElement("NationalInstruments.Controls.LVHyperlinkControl")]
public class HyperlinkModelElement : ContentControlModelElement
{
	public override IEnumerable<PropertyEntry> Properties
	{
		get
		{
			IEnumerable<PropertyEntry> props = GetBaseProperties();
			foreach (PropertyEntry entry in props)
			{
				if (entry.PropertyName == "Content")
				{
					yield return new CustomPropertyEntry(entry, typeof(string));
				}
				else
				{
					yield return entry;
				}
			}
		}
	}

	public override bool DropDefaultTerminal => false;

	public override PropertyValue GetPropertyValue(PropertyEntry prop)
	{
		PropertyValue propertyValue = base.GetPropertyValue(prop);
		if (prop.PropertyName == "Content")
		{
			object value = propertyValue.Value;
			propertyValue.Value = ((value == null) ? string.Empty : value.ToString());
		}
		return propertyValue;
	}

	private IEnumerable<PropertyEntry> GetBaseProperties()
	{
		return base.Properties;
	}

	public override void RemoveChildren(IEnumerable<ReparentingInformation> infos)
	{
		base.RemoveChildren(infos);
		SetValueProperty(new PropertyIdentifier("Content"), "Hyperlink Button");
	}

	public override void AddChildren(IEnumerable<ReparentingInformation> infos)
	{
		SetValueProperty(new PropertyIdentifier("Content"), string.Empty);
		base.AddChildren(infos);
	}
}
