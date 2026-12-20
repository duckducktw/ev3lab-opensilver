using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.Design;

[ExportPropertyValidator("EventInfo", "clr-namespace:NationalInstruments.LabVIEW.FrontPanelRuntime;assembly=NationalInstruments.LabVIEW.FrontPanelRuntime")]
public class EventInfoValidator : IPropertyValidator
{
	public void ValidateProperties(TypelessXamlElement elementToValidate)
	{
		if (!elementToValidate.TryGetNamedAttributeStringValue("EventActionType", out var value) || !(value == "SetPropertyValue"))
		{
			return;
		}
		NameWithNamespace nameWithNamespace = new NameWithNamespace("EventSetPropertyActionInfo", "clr-namespace:NationalInstruments.LabVIEW.FrontPanelRuntime;assembly=NationalInstruments.LabVIEW.FrontPanelRuntime");
		string text = string.Empty;
		bool flag = false;
		foreach (TypelessXamlElement item in elementToValidate.TypelessXamlElementChildren())
		{
			if (item.ParsedType == nameWithNamespace && item.TryGetNamedAttributeStringValue("PropertyValueBehavior", out var value2) && value2 == "Script")
			{
				NameWithNamespace key = new NameWithNamespace("EventSetPropertyActionInfo.PropertyValue", "clr-namespace:NationalInstruments.LabVIEW.FrontPanelRuntime;assembly=NationalInstruments.LabVIEW.FrontPanelRuntime");
				if (item.ElementPropertyValues.TryGetValue(key, out var value3) && value3 is TypelessXamlElement)
				{
					text = (string)((TypelessXamlElement)value3).ContentObjects[0];
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			NameWithNamespace key2 = new NameWithNamespace("EventInfo.EventSetPropertyActionInfo", "clr-namespace:NationalInstruments.LabVIEW.FrontPanelRuntime;assembly=NationalInstruments.LabVIEW.FrontPanelRuntime");
			elementToValidate.ElementPropertyValues.Remove(key2);
			TypelessXamlElement typelessXamlElement = new TypelessXamlElement();
			typelessXamlElement.ParsedType = new NameWithNamespace("EventScriptActionInfo", "clr-namespace:NationalInstruments.LabVIEW.FrontPanelRuntime;assembly=NationalInstruments.LabVIEW.FrontPanelRuntime");
			TypelessXamlElement typelessXamlElement2 = new TypelessXamlElement();
			typelessXamlElement2.ParsedType = new NameWithNamespace("String", "clr-namespace:System;assembly=mscorlib");
			typelessXamlElement2.ContentObjects.Add(text);
			NameWithNamespace key3 = new NameWithNamespace("EventScriptActionInfo.Script", "clr-namespace:NationalInstruments.LabVIEW.FrontPanelRuntime;assembly=NationalInstruments.LabVIEW.FrontPanelRuntime");
			typelessXamlElement.ElementPropertyValues.Add(key3, text);
			NameWithNamespace key4 = new NameWithNamespace("EventInfo.EventScriptActionInfo", "clr-namespace:NationalInstruments.LabVIEW.FrontPanelRuntime;assembly=NationalInstruments.LabVIEW.FrontPanelRuntime");
			elementToValidate.ElementPropertyValues.Add(key4, typelessXamlElement);
			elementToValidate.RenameAttribute("EventActionType", "EventActionType", "Script");
		}
	}
}
