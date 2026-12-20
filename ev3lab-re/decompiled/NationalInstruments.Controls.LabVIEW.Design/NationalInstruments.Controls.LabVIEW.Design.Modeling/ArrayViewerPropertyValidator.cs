using System;
using System.Linq;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportPropertyValidator("ArrayViewer", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class ArrayViewerPropertyValidator : IPropertyValidator
{
	private const string ElementType = "ElementType";

	public void ValidateProperties(TypelessXamlElement elementToValidate)
	{
		NameWithNamespace nameWithNamespace = elementToValidate.AttributePropertyValues.Keys.FirstOrDefault((NameWithNamespace k) => k.Name == "ElementType");
		object obj = ((nameWithNamespace == null) ? null : elementToValidate.AttributePropertyValues[nameWithNamespace]);
		string text = obj as string;
		if (text != null)
		{
			if (text.StartsWith("NationalInstruments.Controls.LatchedState", StringComparison.Ordinal))
			{
				text = typeof(bool).AssemblyQualifiedName;
			}
			int num = text.IndexOf(',');
			string text2 = text.Substring(0, num);
			string text3 = text.Substring(1 + num).TrimStart(new char[0]);
			string text4 = text3[..text3.IndexOf(',')];
			int num2 = text2.LastIndexOf('.');
			string text5 = text2.Substring(0, num2);
			string key = text2.Substring(1 + num2);
			MarkupExtension markupExtension = new MarkupExtension();
			markupExtension.Name = "Type";
			MarkupExtension markupExtension2 = markupExtension;
			markupExtension2.Properties[key] = string.Empty;
			markupExtension2.NamespacePrefixes[key] = "clr-namespace:" + text5 + ";assembly=" + text4;
			elementToValidate.AttributePropertyValues[nameWithNamespace] = markupExtension2;
		}
	}
}
