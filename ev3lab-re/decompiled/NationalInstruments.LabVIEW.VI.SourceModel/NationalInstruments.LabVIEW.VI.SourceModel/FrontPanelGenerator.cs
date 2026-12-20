using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Linq;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[Export(typeof(IXamlElementGenerator))]
[ExportMetadata("GeneratedType", typeof(FrontPanel))]
public class FrontPanelGenerator : IXamlElementGenerator
{
	[Import]
	public DefaultXamlElementGenerator DefaultXamlElementGenerator { get; set; }

	public void GenerateXamlElement(XamlModelGenerator generator, XamlElement xamlElement, XamlGeneratingHints hints)
	{
		FrontPanel xamlElement2 = xamlElement as FrontPanel;
		string ns = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";
		if ((hints & XamlGeneratingHints.CompileTime) != 0)
		{
			FrontPanelResizeMode frontPanelResizeMode = FrontPanelResizeMode.FixedSize;
			if (xamlElement.IsValuePropertySet(new PropertyIdentifier("FrontPanelResizeMode")))
			{
				frontPanelResizeMode = (FrontPanelResizeMode)xamlElement.GetValueProperty(new PropertyIdentifier("FrontPanelResizeMode"));
			}
			switch (frontPanelResizeMode)
			{
			case FrontPanelResizeMode.FixedSize:
				generator.XmlWriter.WriteStartElement("Grid", ns);
				generator.XmlWriter.WriteStartElement("ScrollViewer", ns);
				generator.XmlWriter.WriteAttributeString("HorizontalScrollBarVisibility", "Auto");
				generator.XmlWriter.WriteAttributeString("VerticalScrollBarVisibility", "Auto");
				generator.XmlWriter.WriteAttributeString("BorderThickness", "0");
				generator.XmlWriter.WriteAttributeString("IsTabStop", "False");
				generator.XmlWriter.WriteAttributeString("UseLayoutRounding", "False");
				break;
			case FrontPanelResizeMode.ScaleToFit:
				generator.XmlWriter.WriteStartElement("Grid", ns);
				generator.XmlWriter.WriteStartElement("Viewbox", ns);
				generator.XmlWriter.WriteAttributeString("Stretch", "Uniform");
				break;
			}
			XamlElementTypeInfo typeInfo = xamlElement.GetTypeInfo(hints);
			DefaultXamlElementGenerator.WriteElementStartTag(xamlElement, hints, generator);
			List<XamlElementPropertyInfo> propertyElementQueue = new List<XamlElementPropertyInfo>();
			DefaultXamlElementGenerator.WriteNameAttributes(xamlElement, hints, generator);
			DefaultXamlElementGenerator.WriteAttributesAndEnqueuePropertyElements(xamlElement, hints, generator, propertyElementQueue);
			if ((object)typeInfo.ElementType == typeof(FrontPanelCanvas) && xamlElement.IsValuePropertySet(new PropertyIdentifier("ControlSkin")))
			{
				bool forSilverlight = XamlModelGenerator.Platform == XamlPlatformOption.Silverlight;
				string controlSkin = (string)xamlElement.GetValueProperty(new PropertyIdentifier("ControlSkin"));
				ISkinUpdater skinUpdater = xamlElement.Host.GetExportedValue<IDocumentManager>().GetAlreadyBoundDocument(xamlElement.File.Envoy) as ISkinUpdater;
				if (skinUpdater != null)
				{
					SkinHelpers.SetupSkins(skinUpdater, xamlElement);
				}
				if (skinUpdater != null && skinUpdater.HasSkins(controlSkin, forSilverlight))
				{
					IEnumerable<string> skins = skinUpdater.GetSkins(controlSkin, forSilverlight);
					if (skins.Any())
					{
						generator.XmlWriter.WriteStartElement(string.Format(CultureInfo.InvariantCulture, "{0}.Resources", new object[1] { typeInfo.ElementName }), typeInfo.ElementNamespace);
						generator.XmlWriter.WriteStartElement("ResourceDictionary", ns);
						generator.XmlWriter.WriteStartElement("ResourceDictionary.MergedDictionaries", ns);
						foreach (string item in skins)
						{
							generator.XmlWriter.WriteStartElement("ResourceDictionary", ns);
							generator.XmlWriter.WriteAttributeString("Source", item);
							generator.XmlWriter.WriteEndElement();
						}
						generator.XmlWriter.WriteEndElement();
						generator.XmlWriter.WriteEndElement();
						generator.XmlWriter.WriteEndElement();
					}
				}
			}
			Collection<XamlElement> generatedElements = new Collection<XamlElement>();
			DefaultXamlElementGenerator.WritePropertyElements(xamlElement, hints, generator, propertyElementQueue, generatedElements);
			foreach (XamlElement child in xamlElement.Children)
			{
				generator.GenerateXamlElement(child, hints & ~XamlGeneratingHints.WriteDescendantNamespaces);
			}
			generator.XmlWriter.WriteEndElement();
			switch (frontPanelResizeMode)
			{
			case FrontPanelResizeMode.FixedSize:
			case FrontPanelResizeMode.ScaleToFit:
				generator.XmlWriter.WriteEndElement();
				generator.XmlWriter.WriteEndElement();
				break;
			case FrontPanelResizeMode.ResizeToParent:
				break;
			}
		}
		else
		{
			DefaultXamlElementGenerator.GenerateXamlElement(generator, xamlElement2, hints);
		}
	}
}
