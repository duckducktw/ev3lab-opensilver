using System;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Xml.Serialization;
using NationalInstruments.GuidedHelpFramework.Interfaces;
using NationalInstruments.GuidedHelpFramework.Model.Interfaces;

namespace NationalInstruments.GuidedHelpFramework.Model.SimpleData;

public class HtmlSimpleData : AbstractSimpleData, IParseGenerate, IPartImportsSatisfiedNotification
{
	private string _localWebPrefix;

	private string _webpage;

	public override string Version => "0";

	[XmlIgnore]
	[Import(typeof(IProductInfo))]
	public IProductInfo ProductResources { get; set; }

	[Import(typeof(IPseudoPaths))]
	[XmlIgnore]
	public IPseudoPaths PseudoPaths { get; set; }

	[Import(typeof(IClientWrapper))]
	[XmlIgnore]
	public IClientWrapper Client { get; set; }

	public string Webpage
	{
		get
		{
			return _webpage;
		}
		set
		{
			if (!(_webpage == value))
			{
				_webpage = value;
				RaiseSimpleDataChanged();
				RaisePropertyChanged("Webpage");
				RaisePropertyChanged("Uri");
			}
		}
	}

	public Uri Uri
	{
		get
		{
			if (_webpage != null)
			{
				string uriString = _webpage;
				if (_webpage.StartsWith(_localWebPrefix, StringComparison.OrdinalIgnoreCase))
				{
					if (PseudoPaths == null)
					{
						return null;
					}
					string absoluteUri = Client.GetUriForWebServer(PseudoPaths.WebServerDirectory).AbsoluteUri;
					uriString = absoluteUri + "/" + _webpage.Substring(_localWebPrefix.Length);
				}
				else if (!_webpage.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && !_webpage.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
				{
					uriString = "http://" + _webpage;
				}
				Uri uri = null;
				try
				{
					return new Uri(uriString, UriKind.Absolute);
				}
				catch (UriFormatException)
				{
					return null;
				}
			}
			return null;
		}
	}

	public HtmlSimpleData()
	{
		UniqueID = "HTML";
	}

	public bool TryParse(Collection<AttributeValue> attributeValues)
	{
		AttributeValue attributeValue = attributeValues.Find((AttributeValue a) => a.Attribute.Equals("Webpage"));
		if (attributeValue == null)
		{
			return false;
		}
		Webpage = attributeValue.Value;
		return true;
	}

	public Collection<AttributeValue> Generate()
	{
		Collection<AttributeValue> collection = new Collection<AttributeValue>();
		collection.Add(new AttributeValue("Webpage", Webpage));
		return collection;
	}

	public void OnImportsSatisfied()
	{
		string value = string.Empty;
		if (ProductResources != null)
		{
			if (ProductResources.ProductInfo.TryGetValue("Webpage", out value))
			{
				Webpage = value;
			}
			else
			{
				Webpage = "http://www.ni.com";
			}
			if (ProductResources.ProductInfo.TryGetValue("LocalWebPrefix", out value))
			{
				_localWebPrefix = value;
			}
			else
			{
				_localWebPrefix = "http://";
			}
		}
	}
}
