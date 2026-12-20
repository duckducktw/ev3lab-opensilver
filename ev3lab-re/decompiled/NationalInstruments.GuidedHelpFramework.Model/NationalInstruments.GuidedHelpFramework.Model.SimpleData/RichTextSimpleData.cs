using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.GuidedHelpFramework.Model.SimpleData;

public class RichTextSimpleData : AbstractSimpleData, IParseGenerateRaw, IUsesMediaDictionary, IMediaSimpleData
{
	public const string CreatedByMediaControlPropertyName = "CreatedByMediaControl";

	private string _text;

	private bool _userEditable;

	private bool _wideControl;

	private bool _createdByMediaControl;

	public override string Version => "0";

	public string Text
	{
		get
		{
			return _text;
		}
		set
		{
			if ((_text != null || value != null) && (_text == null || value == null || !_text.Equals(value)))
			{
				_text = value;
				RaiseSimpleDataChanged();
				RaisePropertyChanged("Text");
			}
		}
	}

	public bool UserEditable
	{
		get
		{
			return _userEditable;
		}
		set
		{
			if (_userEditable != value)
			{
				_userEditable = value;
				RaiseSimpleDataChanged();
				RaisePropertyChanged("UserEditable");
			}
		}
	}

	public bool WideControl
	{
		get
		{
			return _wideControl;
		}
		set
		{
			if (_wideControl != value)
			{
				_wideControl = value;
				RaiseSimpleDataChanged();
				RaisePropertyChanged("WideControl");
			}
		}
	}

	public bool CreatedByMediaControl => _createdByMediaControl;

	public RichTextSimpleData()
	{
		UniqueID = "RichText";
		Text = null;
		UserEditable = false;
	}

	internal void SetUserEditableWithoutSimpleDataChanged(bool value)
	{
		if (_userEditable != value)
		{
			_userEditable = value;
			RaisePropertyChanged("UserEditable");
		}
	}

	public bool TryParse(XmlReader xmlReader)
	{
		if (xmlReader.MoveToFirstAttribute())
		{
			while (xmlReader.NodeType != XmlNodeType.EndElement)
			{
				bool result2;
				if (xmlReader.LocalName == "UserEditable" || xmlReader.LocalName == "IsTextEditable")
				{
					if (bool.TryParse(xmlReader.Value, out var result))
					{
						UserEditable = result;
					}
				}
				else if (xmlReader.LocalName == "WideControl" && bool.TryParse(xmlReader.Value, out result2))
				{
					WideControl = result2;
				}
				if (!xmlReader.MoveToNextAttribute())
				{
					break;
				}
			}
		}
		xmlReader.MoveToElement();
		xmlReader.Read();
		if (xmlReader.NodeType == XmlNodeType.Whitespace)
		{
			xmlReader.Read();
		}
		if (!xmlReader.IsEmptyElement)
		{
			Text = "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + xmlReader.ReadInnerXml();
		}
		else
		{
			xmlReader.Read();
		}
		if (xmlReader.NodeType == XmlNodeType.Whitespace)
		{
			xmlReader.Read();
		}
		return true;
	}

	public void Generate(XmlWriter xmlWriter)
	{
		xmlWriter.WriteAttributeString("UserEditable", UserEditable.ToString());
		xmlWriter.WriteAttributeString("WideControl", WideControl.ToString());
		xmlWriter.WriteStartElement("Text");
		if (Text != null)
		{
			int num = Text.IndexOf("?>", StringComparison.OrdinalIgnoreCase);
			xmlWriter.WriteRaw(Text.Substring(num + 2));
		}
		xmlWriter.WriteEndElement();
	}

	public IEnumerable<string> GetFileNameList()
	{
		if (Text == null)
		{
			return new List<string>();
		}
		XDocument xDocument;
		using (StringReader textReader = new StringReader(Text))
		{
			xDocument = XDocument.Load(textReader, LoadOptions.None);
		}
		IEnumerable<string> first = from e in xDocument.Descendants()
			where e.Name.LocalName.ToUpperInvariant() == "IMG"
			select (from a in e.Attributes()
				where a.Name.LocalName.ToUpperInvariant() == "SRC"
				select a.Value).FirstOrDefault();
		IEnumerable<string> second = from e in xDocument.Descendants()
			where e.Name.LocalName.ToUpperInvariant() == "BUTTONIMAGE"
			select (from a in e.Attributes()
				where a.Name.LocalName.ToUpperInvariant() == "IMAGE"
				select a.Value).FirstOrDefault();
		IEnumerable<string> second2 = from e in xDocument.Descendants()
			where e.Name.LocalName.ToUpperInvariant() == "BUTTONIMAGE"
			select (from a in e.Attributes()
				where a.Name.LocalName.ToUpperInvariant() == "SCROLLOVERIMAGE"
				select a.Value).FirstOrDefault();
		return from a in first.Concat(second).Concat(second2)
			where a != null
			select a;
	}

	public void SetToCreatedByMediaControl()
	{
		_createdByMediaControl = true;
	}
}
