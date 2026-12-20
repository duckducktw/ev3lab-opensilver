using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.SourceModel.PropertyEditing;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportXamlElement("NationalInstruments.Controls.RoundLED")]
public class LVButtonModelElement : FrontPanelModelElement
{
	private static readonly PropertyIdentifier _isReadOnlyId = new PropertyIdentifier("IsReadOnly");

	private string _editElementName;

	public override IEnumerable<PropertyEntry> Properties
	{
		get
		{
			IEnumerable<PropertyEntry> props = GetBaseProperties();
			foreach (PropertyEntry entry in props)
			{
				if (entry.PropertyName == "TrueContent" || entry.PropertyName == "FalseContent")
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

	public override PropertyValue GetPropertyValue(PropertyEntry prop)
	{
		PropertyValue propertyValue = base.GetPropertyValue(prop);
		if (prop.PropertyName == "TrueContent" || prop.PropertyName == "FalseContent")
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

	public override bool CanEditText(FrameworkElement source)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected Obj, but got Unknown
		if (source is TextBlock)
		{
			FrameworkElement val = (FrameworkElement)VisualTreeHelper.GetParent((DependencyObject)(object)source);
			_editElementName = null;
			bool? flag = null;
			bool flag2 = false;
			while (val != null)
			{
				flag2 = ((UIElement)val).Opacity > 0.0 && (int)((UIElement)val).Visibility == 0;
				if (string.CompareOrdinal(val.Name, "PART_contentTrue") == 0)
				{
					flag = true;
				}
				else if (string.CompareOrdinal(val.Name, "PART_contentFalse") == 0)
				{
					flag = false;
				}
				if (flag.HasValue)
				{
					if (flag == true)
					{
						_editElementName = (flag2 ? "TrueContent" : "FalseContent");
					}
					else
					{
						_editElementName = (flag2 ? "FalseContent" : "TrueContent");
					}
					break;
				}
				val = (FrameworkElement)VisualTreeHelper.GetParent((DependencyObject)(object)val);
			}
			if (_editElementName != null)
			{
				return true;
			}
		}
		return base.CanEditText(source);
	}

	public override string GetText(FrameworkElement source)
	{
		return (string)GetValueProperty(new PropertyIdentifier(_editElementName));
	}

	public override void SetText(FrameworkElement source, string value)
	{
		SetValueProperty(new PropertyIdentifier(_editElementName), value);
	}

	public override FrameworkElement EditText(FrameworkElement source)
	{
		return source;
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
