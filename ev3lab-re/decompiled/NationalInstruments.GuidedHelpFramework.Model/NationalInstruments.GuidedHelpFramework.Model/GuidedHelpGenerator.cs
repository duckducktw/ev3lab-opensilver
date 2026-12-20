using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Xml.Serialization;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.GuidedHelpFramework.Model.Interfaces;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Persistence;

namespace NationalInstruments.GuidedHelpFramework.Model;

[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(GuidedHelpGenerator))]
public class GuidedHelpGenerator : XmlModelGenerator
{
	public const string SchemaUri = "http://www.ni.com/GuidedHelp.xsd";

	[Import]
	public MEFAndSerializationHelper MEFAndSerializationHelper { get; set; }

	[Import(typeof(IConfigTokens))]
	public IConfigTokens ConfigTokens { get; set; }

	[Import]
	public MediaDictionaryHelper MediaDictionaryHelper { get; set; }

	public override void Generate(Element model, PropertyContext propertyContext)
	{
		if (model is GuidedHelp)
		{
			GuidedHelp guidedHelp = (GuidedHelp)model;
			VisitGuidedHelp(guidedHelp);
		}
		XmlWriter.Flush();
	}

	public void VisitGuidedHelp(GuidedHelp guidedHelp)
	{
		GuidedHelpModel guidedHelpModel = (GuidedHelpModel)guidedHelp.Children[0];
		XmlWriter.WriteStartElement(GuidedHelpXmlNames.GuidedHelp, "http://www.ni.com/GuidedHelp.xsd");
		WriteGuidedHelpSlides(guidedHelpModel.Slides);
		WriteMediaDictionary(guidedHelpModel.MediaDictionary, GetSlidesMediaKeyList(guidedHelpModel.Slides));
		XmlWriter.WriteEndElement();
	}

	private void WriteMediaDictionary(MediaDictionary mediaDictionary, List<string> mediaKeyList)
	{
		XmlWriter.WriteStartElement(GuidedHelpXmlNames.MediaDictionary);
		foreach (string key in mediaDictionary.FileKeyDictionary.Keys)
		{
			if (mediaKeyList.Contains(key) && mediaDictionary.FileKeyDictionary[key].IsDiskPath)
			{
				WriteMediaKeyAndValue(key, mediaDictionary.FileKeyDictionary[key].FilePath);
			}
		}
		XmlWriter.WriteEndElement();
		MediaDictionaryHelper.WriteDictionaryToZip(mediaDictionary, mediaKeyList);
	}

	public static List<string> GetSlidesMediaKeyList(ObservableCollection<Slide> slides)
	{
		List<string> list = new List<string>();
		foreach (Slide slide in slides)
		{
			if (slide.ChildrenSlides != null && slide.ChildrenSlides.Count > 0)
			{
				list.AddRange(GetSlidesMediaKeyList(slide.ChildrenSlides));
			}
			if (slide.TemplateData == null)
			{
				continue;
			}
			foreach (AbstractSimpleData templatePart in slide.TemplateData.TemplateParts)
			{
				if (!(templatePart is IUsesMediaDictionary usesMediaDictionary))
				{
					continue;
				}
				foreach (string item in from a in usesMediaDictionary.GetFileNameList()
					where a != null
					select a)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private void WriteMediaKeyAndValue(string key, string filePath)
	{
		XmlWriter.WriteStartElement(GuidedHelpXmlNames.Media);
		XmlWriter.WriteAttributeString(GuidedHelpXmlNames.Key, key);
		XmlWriter.WriteAttributeString(GuidedHelpXmlNames.Value, filePath);
		XmlWriter.WriteEndElement();
	}

	private void WriteGuidedHelpSlides(ObservableCollection<Slide> slides)
	{
		XmlWriter.WriteStartElement(GuidedHelpXmlNames.Slides);
		foreach (Slide slide in slides)
		{
			VisitSlide(slide);
		}
		XmlWriter.WriteEndElement();
	}

	public void VisitSlide(Slide slide)
	{
		VisitSlide(slide, studentSlide: true);
	}

	public void VisitSlide(Slide slide, bool studentSlide)
	{
		XmlWriter.WriteStartElement(GuidedHelpXmlNames.Slide);
		WriteSlideProperties(slide.SlideProperties, studentSlide);
		XmlWriter.WriteAttributeString(GuidedHelpXmlNames.TemplateID, slide.TemplateData.UniqueID);
		foreach (AbstractSimpleData templatePart in slide.TemplateData.TemplateParts)
		{
			VisitSimpleData(templatePart);
		}
		if (slide.ChildrenSlides != null)
		{
			XmlWriter.WriteStartElement(GuidedHelpXmlNames.Children);
			foreach (Slide childrenSlide in slide.ChildrenSlides)
			{
				VisitSlide(childrenSlide, studentSlide: false);
			}
			XmlWriter.WriteEndElement();
		}
		XmlWriter.WriteEndElement();
	}

	internal void WriteSlidePropertiesForCopy(SlideProperties slideProperties)
	{
		XmlWriter.WriteStartElement(GuidedHelpXmlNames.SlideProperties);
		WriteSlideProperties(slideProperties, studentSlide: true);
		XmlWriter.WriteEndElement();
	}

	private void WriteSlideProperties(SlideProperties slideProperties, bool studentSlide)
	{
		XmlWriter.WriteAttributeString(GuidedHelpXmlNames.GuidedHelpSize, slideProperties.GuidedHelpSize.ToString());
		XmlWriter.WriteAttributeString(GuidedHelpXmlNames.SlideName, slideProperties.SlideName);
		if (studentSlide)
		{
			XmlWriter.WriteAttributeString(ActivityXMLNames.NextButtonEnabled, slideProperties.NextButtonEnabled.ToString());
		}
		XmlWriter.WriteAttributeString(GuidedHelpXmlNames.OnSlideChanged, slideProperties.OnSlideChangedCommand);
		if (slideProperties.Signature != null)
		{
			XmlWriter.WriteAttributeString(GuidedHelpXmlNames.Signature, slideProperties.Signature);
		}
	}

	public void VisitSimpleData(AbstractSimpleData templatePart)
	{
		if (templatePart is IParseGenerate)
		{
			XmlWriter.WriteStartElement(GuidedHelpXmlNames.SimpleData);
			XmlWriter.WriteAttributeString(GuidedHelpXmlNames.UniqueID, templatePart.UniqueID);
			XmlWriter.WriteAttributeString(GuidedHelpXmlNames.Version, templatePart.Version);
			Collection<AttributeValue> collection = ((IParseGenerate)templatePart).Generate();
			foreach (AttributeValue item in collection)
			{
				XmlWriter.WriteAttributeString(item.Attribute, item.Value);
			}
			XmlWriter.WriteEndElement();
		}
		else if (templatePart is IParseGenerateRaw)
		{
			XmlWriter.WriteStartElement(GuidedHelpXmlNames.SimpleData);
			XmlWriter.WriteAttributeString(GuidedHelpXmlNames.UniqueID, templatePart.UniqueID);
			XmlWriter.WriteAttributeString(GuidedHelpXmlNames.Version, templatePart.Version);
			((IParseGenerateRaw)templatePart).Generate(XmlWriter);
			XmlWriter.WriteEndElement();
		}
		else
		{
			XmlWriter.WriteStartElement(GuidedHelpXmlNames.AutoSerializedSimpleData);
			XmlSerializer xmlSimpleDataSerializerWithMEFTypes = MEFAndSerializationHelper.XmlSimpleDataSerializerWithMEFTypes;
			xmlSimpleDataSerializerWithMEFTypes.Serialize(XmlWriter, templatePart);
			XmlWriter.WriteEndElement();
		}
	}
}
