using System.Collections.Generic;
using System.Linq;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.SourceModel.PropertyEditing;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportXamlElement("NationalInstruments.Controls.NIButton")]
public class NIButtonModelElement : ContentControlModelElement
{
	private static readonly PropertyIdentifier _isReadOnlyId = new PropertyIdentifier("IsReadOnly");

	private static readonly PropertyIdentifier _contentId = new PropertyIdentifier("Content");

	public override IEnumerable<PropertyEntry> Properties
	{
		get
		{
			IEnumerable<PropertyEntry> props = GetBaseProperties();
			foreach (PropertyEntry entry in props)
			{
				if (entry.PropertyName == "Content")
				{
					if (!this.BoundProperties().Any((DataItemBinding tuple) => tuple.Property == _contentId))
					{
						yield return new CustomPropertyEntry(entry, typeof(string));
					}
				}
				else
				{
					yield return entry;
				}
			}
		}
	}

	protected override bool ShouldCreateButtonControlPropertyModerator => true;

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

	public override void SetValueProperty(PropertyIdentifier propIdent, object value, bool useTransactions)
	{
		base.SetValueProperty(propIdent, value, useTransactions);
		if (propIdent.Name == "Content" && Children.Count > 0)
		{
			Children.Clear();
			if (value is XamlElement)
			{
				SetContentChild(value as XamlElement);
			}
		}
		else
		{
			base.SetValueProperty(propIdent, value, useTransactions);
		}
	}

	public override void AddChildren(IEnumerable<ReparentingInformation> infos)
	{
		base.AddChildren(infos);
		ClearValueProperty(_contentId, useTransactions: true);
	}

	public override bool CanAddChildren(IEnumerable<ReparentingInformation> infos)
	{
		if (this.BoundProperties().Any((DataItemBinding tuple) => tuple.Property == _contentId))
		{
			return false;
		}
		return base.CanAddChildren(infos);
	}

	private IEnumerable<PropertyEntry> GetBaseProperties()
	{
		return base.Properties;
	}

	public override void RemoveChildren(IEnumerable<ReparentingInformation> infos)
	{
		base.RemoveChildren(infos);
		SetValueProperty(_contentId, "Button");
	}

	public override bool? IsControl()
	{
		if (IsValuePropertySet(_isReadOnlyId))
		{
			return !(bool)GetValueProperty(_isReadOnlyId);
		}
		return true;
	}

	public override bool SwitchControlAndIndicator(bool toIndicator)
	{
		SetValueProperty(_isReadOnlyId, toIndicator);
		return true;
	}
}
