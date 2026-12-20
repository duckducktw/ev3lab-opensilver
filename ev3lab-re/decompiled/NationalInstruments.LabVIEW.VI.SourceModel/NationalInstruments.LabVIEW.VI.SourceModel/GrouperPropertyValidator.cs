using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[ExportPropertyValidator("Grouper", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class GrouperPropertyValidator : IPropertyValidator
{
	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.Double.TryParse(System.String,System.Double@)", Justification = "TODO")]
	public void ValidateProperties(TypelessXamlElement elementToValidate)
	{
		string s = elementToValidate.AttributePropertyValues[new NameWithNamespace("Width", "http://schemas.ni.com/controls/2009/xaml/presentation")] as string;
		double result = 1.0;
		double.TryParse(s, out result);
		string s2 = elementToValidate.AttributePropertyValues[new NameWithNamespace("Height", "http://schemas.ni.com/controls/2009/xaml/presentation")] as string;
		double result2 = 1.0;
		double.TryParse(s2, out result2);
		TypelessXamlElement typelessXamlElement = null;
		if (elementToValidate.ContentObjects.Count == 1)
		{
			typelessXamlElement = elementToValidate.ContentObjects.OfType<TypelessXamlElement>().FirstOrDefault((TypelessXamlElement contentObject) => contentObject.ParsedType.Name == "Canvas");
		}
		if (!(typelessXamlElement != null))
		{
			return;
		}
		elementToValidate.ContentObjects.Remove(typelessXamlElement);
		TypelessXamlElement[] array = typelessXamlElement.ContentObjects.Cast<TypelessXamlElement>().ToArray();
		for (int num = array.Length - 1; num >= 0; num--)
		{
			string s3 = (string)array[num].AttributePropertyValues[new NameWithNamespace("Canvas.Left", "http://schemas.microsoft.com/winfx/2006/xaml/presentation")];
			double result3 = 0.0;
			double.TryParse(s3, out result3);
			string s4 = (string)array[num].AttributePropertyValues[new NameWithNamespace("Canvas.Top", "http://schemas.microsoft.com/winfx/2006/xaml/presentation")];
			double result4 = 0.0;
			double.TryParse(s4, out result4);
			NameWithNamespace nameWithNamespace = array[num].AttributePropertyValues.Keys.FirstOrDefault((NameWithNamespace n) => string.CompareOrdinal(n.Name, "Width") == 0);
			double result5 = 1.0;
			if (nameWithNamespace != null)
			{
				string s5 = (string)array[num].AttributePropertyValues[nameWithNamespace];
				double.TryParse(s5, out result5);
				if (double.IsNaN(result5))
				{
					nameWithNamespace = null;
				}
			}
			NameWithNamespace nameWithNamespace2 = array[num].AttributePropertyValues.Keys.FirstOrDefault((NameWithNamespace n) => string.CompareOrdinal(n.Name, "Height") == 0);
			double result6 = 1.0;
			if (nameWithNamespace2 != null)
			{
				string s6 = (string)array[num].AttributePropertyValues[nameWithNamespace2];
				double.TryParse(s6, out result6);
				if (double.IsNaN(result6))
				{
					nameWithNamespace2 = null;
				}
			}
			double num2 = Math.Max(Math.Min(result3 / result, 1.0), 0.0);
			double num3 = Math.Max(Math.Min(result4 / result2, 1.0), 0.0);
			array[num].AttributePropertyValues.Add(new NameWithNamespace("Grouper.Left", "http://schemas.ni.com/controls/2009/xaml/presentation"), num2.ToString(CultureInfo.InvariantCulture));
			array[num].AttributePropertyValues.Add(new NameWithNamespace("Grouper.Top", "http://schemas.ni.com/controls/2009/xaml/presentation"), num3.ToString(CultureInfo.InvariantCulture));
			array[num].AttributePropertyValues.Add(new NameWithNamespace("Grouper.RelativeWidth", "http://schemas.ni.com/controls/2009/xaml/presentation"), ((nameWithNamespace != null) ? (result5 / result) : (1.0 - num2)).ToString(CultureInfo.InvariantCulture));
			array[num].AttributePropertyValues.Add(new NameWithNamespace("Grouper.RelativeHeight", "http://schemas.ni.com/controls/2009/xaml/presentation"), ((nameWithNamespace2 != null) ? (result6 / result2) : (1.0 - num3)).ToString(CultureInfo.InvariantCulture));
			array[num].AttributePropertyValues.Remove(new NameWithNamespace("Canvas.Left", "http://schemas.microsoft.com/winfx/2006/xaml/presentation"));
			array[num].AttributePropertyValues.Remove(new NameWithNamespace("Canvas.Top", "http://schemas.microsoft.com/winfx/2006/xaml/presentation"));
			typelessXamlElement.ContentObjects.Remove(array[num]);
			elementToValidate.ContentObjects.Add(array[num]);
		}
	}
}
