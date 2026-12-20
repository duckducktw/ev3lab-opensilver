using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Xml;
using System.Xml.Serialization;
using NationalInstruments.Composition;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Persistence;

namespace NationalInstruments.GuidedHelpFramework.Model;

[Export(typeof(IModelParser))]
[Export(typeof(ActivityParser))]
[ExportMetadata("ParserNamespace", "http://www.ni.com/Activity.xsd")]
public class ActivityParser : XmlModelParser
{
	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public MEFAndSerializationHelper MEFAndSerializationHelper { get; set; }

	protected override bool OnParse()
	{
		if (XmlReader.NodeType == XmlNodeType.Element && XmlReader.LocalName == ActivityXMLNames.Activity)
		{
			Result.RootElement = ParseActivity();
			if (Result.RootElement != null)
			{
				return true;
			}
		}
		else if (XmlReader.NodeType == XmlNodeType.Element && XmlReader.LocalName == ActivityXMLNames.Slide)
		{
			if (TryParseSlide(out var slide))
			{
				Result.RootElement = slide;
				if (Result.RootElement != null)
				{
					return true;
				}
			}
		}
		else if (XmlReader.NodeType == XmlNodeType.Element && XmlReader.LocalName == ActivityXMLNames.SlideProperties)
		{
			Result.RootElement = ParseSlideProperties();
			if (Result.RootElement != null)
			{
				return true;
			}
		}
		return false;
	}

	private GuidedHelp ParseActivity()
	{
		GuidedHelp guidedHelp = Host.CreateInstance<GuidedHelp>();
		GuidedHelpModel guidedHelpModel = guidedHelp.GuidedHelpModel;
		if (!XmlReader.IsEmptyElement)
		{
			while (XmlReader.Read())
			{
				if (XmlReader.NodeType == XmlNodeType.Whitespace)
				{
					continue;
				}
				if (XmlReader.NodeType == XmlNodeType.EndElement)
				{
					if (!(XmlReader.LocalName != ActivityXMLNames.Activity))
					{
						break;
					}
					throw new XmlException("unexpected tag: " + XmlReader.Name + " expected: " + ActivityXMLNames.Activity);
				}
				if (XmlReader.NodeType == XmlNodeType.Element)
				{
					if (XmlReader.LocalName == ActivityXMLNames.Slides)
					{
						ObservableCollection<Slide> observableCollection = ParseSlides();
						if (observableCollection != null)
						{
							guidedHelpModel.Slides = observableCollection;
						}
						continue;
					}
					if (XmlReader.LocalName == ActivityXMLNames.MediaDictionary)
					{
						List<KeyValuePair<string, string>> list = ParseMediaDictionary();
						if (list == null)
						{
							continue;
						}
						foreach (KeyValuePair<string, string> item in list)
						{
							guidedHelpModel.MediaDictionary.AddAgnosticizedPath(item.Key, item.Value);
						}
						continue;
					}
					return null;
				}
				return null;
			}
		}
		return guidedHelp;
	}

	private List<KeyValuePair<string, string>> ParseMediaDictionary()
	{
		List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
		if (!XmlReader.IsEmptyElement)
		{
			while (XmlReader.Read())
			{
				if (XmlReader.NodeType == XmlNodeType.Whitespace)
				{
					continue;
				}
				if (XmlReader.NodeType == XmlNodeType.EndElement)
				{
					if (!(XmlReader.LocalName != ActivityXMLNames.MediaDictionary))
					{
						break;
					}
					throw new XmlException("unexpected tag: " + XmlReader.Name + " expected: " + ActivityXMLNames.MediaDictionary);
				}
				if (XmlReader.NodeType == XmlNodeType.Element)
				{
					if (XmlReader.LocalName == ActivityXMLNames.Media)
					{
						string attribute = XmlReader.GetAttribute(ActivityXMLNames.Key);
						string attribute2 = XmlReader.GetAttribute(ActivityXMLNames.Value);
						if (attribute != null && attribute2 != null)
						{
							list.Add(new KeyValuePair<string, string>(attribute, attribute2));
						}
						continue;
					}
					return null;
				}
				return null;
			}
		}
		return list;
	}

	private ObservableCollection<Slide> ParseSlides()
	{
		ObservableCollection<Slide> observableCollection = new ObservableCollection<Slide>();
		if (!XmlReader.IsEmptyElement)
		{
			while (XmlReader.Read())
			{
				if (XmlReader.NodeType == XmlNodeType.Whitespace)
				{
					continue;
				}
				if (XmlReader.NodeType == XmlNodeType.EndElement)
				{
					if (!(XmlReader.LocalName != ActivityXMLNames.Slides))
					{
						break;
					}
					throw new XmlException("unexpected tag: " + XmlReader.Name + " expected: " + ActivityXMLNames.Slides);
				}
				if (XmlReader.NodeType == XmlNodeType.Element)
				{
					if (XmlReader.LocalName == ActivityXMLNames.Slide)
					{
						if (TryParseSlide(out var slide))
						{
							observableCollection.Add(slide);
						}
						continue;
					}
					return null;
				}
				return null;
			}
		}
		return observableCollection;
	}

	private bool TryParseSlide(out Slide slide)
	{
		slide = new Slide();
		slide.SlideProperties = ParseSlideProperties();
		if (XmlReader.MoveToFirstAttribute())
		{
			do
			{
				if (XmlReader.LocalName == ActivityXMLNames.TemplateID)
				{
					slide.TemplateData = MEFAndSerializationHelper.GetMEFObject<TemplateData>(XmlReader.Value);
				}
			}
			while (XmlReader.MoveToNextAttribute());
		}
		XmlReader.MoveToElement();
		if (slide.TemplateData == null)
		{
			return false;
		}
		while (XmlReader.Read())
		{
			if (XmlReader.NodeType == XmlNodeType.Whitespace)
			{
				continue;
			}
			if (XmlReader.NodeType == XmlNodeType.EndElement)
			{
				if (!(XmlReader.LocalName != ActivityXMLNames.Slide))
				{
					break;
				}
				throw new XmlException("unexpected tag: " + XmlReader.Name + " expected: " + ActivityXMLNames.Slide);
			}
			if (XmlReader.NodeType == XmlNodeType.Element)
			{
				if (XmlReader.LocalName == ActivityXMLNames.SimpleData)
				{
					AbstractSimpleData abstractSimpleData = null;
					string attribute = XmlReader.GetAttribute(ActivityXMLNames.UniqueID);
					if (attribute == null)
					{
						throw new ModelParserException("Model SimpleData should have a UniqueID.");
					}
					abstractSimpleData = MEFAndSerializationHelper.GetMEFObject<AbstractSimpleData>(attribute);
					if (abstractSimpleData != null && abstractSimpleData is IParseGenerate)
					{
						string attribute2 = XmlReader.GetAttribute(ActivityXMLNames.Version);
						if (attribute2 != null)
						{
							_ = attribute2 != abstractSimpleData.Version;
						}
						Collection<AttributeValue> collection = new Collection<AttributeValue>();
						for (int i = 0; i < XmlReader.AttributeCount; i++)
						{
							XmlReader.MoveToAttribute(i);
							collection.Add(new AttributeValue(XmlReader.Name, XmlReader.Value));
						}
						if (((IParseGenerate)abstractSimpleData).TryParse(collection))
						{
							slide.TemplateData.TemplateParts.Add(abstractSimpleData);
							continue;
						}
						return false;
					}
					if (abstractSimpleData != null && abstractSimpleData is IParseGenerateRaw)
					{
						if (((IParseGenerateRaw)abstractSimpleData).TryParse(XmlReader))
						{
							slide.TemplateData.TemplateParts.Add(abstractSimpleData);
							continue;
						}
						return false;
					}
					if (abstractSimpleData != null)
					{
						return false;
					}
					abstractSimpleData = MEFAndSerializationHelper.GetMEFObject<AbstractSimpleData>("RichText");
					slide.TemplateData.TemplateParts.Add(abstractSimpleData);
					if (!XmlReader.IsEmptyElement)
					{
						while (XmlReader.Read() && (XmlReader.NodeType != XmlNodeType.EndElement || !(XmlReader.LocalName == ActivityXMLNames.SimpleData)))
						{
						}
					}
				}
				else if (XmlReader.LocalName == ActivityXMLNames.AutoSerializedSimpleData)
				{
					XmlReader.Read();
					XmlSerializer xmlSimpleDataSerializerWithMEFTypes = MEFAndSerializationHelper.XmlSimpleDataSerializerWithMEFTypes;
					AbstractSimpleData abstractSimpleData2;
					try
					{
						abstractSimpleData2 = xmlSimpleDataSerializerWithMEFTypes.Deserialize(XmlReader) as AbstractSimpleData;
					}
					catch (Exception)
					{
						return false;
					}
					if (abstractSimpleData2 == null)
					{
						return false;
					}
					slide.TemplateData.TemplateParts.Add(abstractSimpleData2);
				}
				else
				{
					if (!(XmlReader.LocalName == ActivityXMLNames.Children))
					{
						return false;
					}
					if (!TryParseChildren(slide.ChildrenSlides))
					{
						return false;
					}
				}
				continue;
			}
			return false;
		}
		return true;
	}

	private SlideProperties ParseSlideProperties()
	{
		SlideProperties slideProperties = new SlideProperties();
		if (XmlReader.MoveToFirstAttribute())
		{
			do
			{
				if (XmlReader.LocalName == ActivityXMLNames.ActivitySize)
				{
					if (Enum.TryParse<GuidedHelpSize>(XmlReader.Value, out var result))
					{
						slideProperties.GuidedHelpSize = result;
					}
					else if (XmlReader.Value.ToUpperInvariant() == "SMALL")
					{
						slideProperties.GuidedHelpSize = GuidedHelpSize.SmallHorizontal;
					}
					else if (XmlReader.Value.ToUpperInvariant() == "SKINNY")
					{
						slideProperties.GuidedHelpSize = GuidedHelpSize.SmallVertical;
					}
				}
				else if (XmlReader.LocalName == ActivityXMLNames.SlideName)
				{
					slideProperties.SlideName = XmlReader.Value;
				}
				else if (XmlReader.LocalName == ActivityXMLNames.NextButtonEnabled)
				{
					if (bool.TryParse(XmlReader.Value, out var result2))
					{
						slideProperties.NextButtonEnabled = result2;
					}
					else
					{
						slideProperties.NextButtonEnabled = true;
					}
				}
				else if (XmlReader.LocalName == ActivityXMLNames.OnSlideChanged)
				{
					slideProperties.OnSlideChangedCommand = XmlReader.Value;
				}
				else if (XmlReader.LocalName == ActivityXMLNames.Signature)
				{
					slideProperties.Signature = XmlReader.Value;
				}
			}
			while (XmlReader.MoveToNextAttribute());
		}
		XmlReader.MoveToElement();
		return slideProperties;
	}

	private bool TryParseChildren(ObservableCollection<Slide> children)
	{
		if (!XmlReader.IsEmptyElement)
		{
			while (XmlReader.Read())
			{
				if (XmlReader.NodeType == XmlNodeType.Whitespace)
				{
					continue;
				}
				if (XmlReader.NodeType == XmlNodeType.EndElement)
				{
					if (!(XmlReader.LocalName != ActivityXMLNames.Children))
					{
						break;
					}
					throw new XmlException("unexpected tag: " + XmlReader.Name + " expected: " + ActivityXMLNames.Children);
				}
				if (XmlReader.NodeType == XmlNodeType.Element)
				{
					if (XmlReader.LocalName == ActivityXMLNames.Slide)
					{
						if (TryParseSlide(out var slide))
						{
							children.Add(slide);
							continue;
						}
						return false;
					}
					return false;
				}
				return false;
			}
		}
		return true;
	}
}
