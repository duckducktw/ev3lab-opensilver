using System.Collections.Generic;
using System.Collections.ObjectModel;
using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.GuidedHelpFramework.Model.SimpleData;

public class WebcamSimpleData : AbstractSimpleData, IParseGenerate, IMediaSimpleData, IUsesMediaDictionary
{
	public const string ImageFileNamePropertyName = "ImageFileName";

	public const string UserEditablePropertyName = "UserEditable";

	public const string CreatedByMediaControlPropertyName = "CreatedByMediaControl";

	private string _imageFileName;

	private bool _userEditable;

	private bool _createdByMediaControl;

	public override string Version => "0";

	public string ImageFileName
	{
		get
		{
			return _imageFileName;
		}
		set
		{
			_imageFileName = value;
			RaiseSimpleDataChanged();
			RaisePropertyChanged("ImageFileName");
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

	public bool CreatedByMediaControl => _createdByMediaControl;

	public WebcamSimpleData()
	{
		UniqueID = "Webcam";
	}

	public bool TryParse(Collection<AttributeValue> attributeValues)
	{
		AttributeValue attributeValue = attributeValues.Find((AttributeValue a) => a.Attribute.Equals("ImageFileName"));
		if (attributeValue == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(attributeValue.Value))
		{
			ImageFileName = null;
		}
		else
		{
			ImageFileName = attributeValue.Value;
		}
		AttributeValue attributeValue2 = attributeValues.Find((AttributeValue a) => a.Attribute.Equals("UserEditable"));
		if (attributeValue2 != null)
		{
			if (bool.TryParse(attributeValue2.Value, out var result))
			{
				UserEditable = result;
			}
		}
		else
		{
			UserEditable = false;
		}
		AttributeValue attributeValue3 = attributeValues.Find((AttributeValue a) => a.Attribute.Equals("CreatedByMediaControl"));
		if (attributeValue3 != null && bool.TryParse(attributeValue3.Value, out var result2) && result2)
		{
			SetToCreatedByMediaControl();
		}
		return true;
	}

	public Collection<AttributeValue> Generate()
	{
		Collection<AttributeValue> collection = new Collection<AttributeValue>();
		collection.Add(new AttributeValue("ImageFileName", ImageFileName));
		collection.Add(new AttributeValue("UserEditable", UserEditable.ToString()));
		collection.Add(new AttributeValue("CreatedByMediaControl", CreatedByMediaControl.ToString()));
		return collection;
	}

	public void SetToCreatedByMediaControl()
	{
		_createdByMediaControl = true;
	}

	public IEnumerable<string> GetFileNameList()
	{
		List<string> list = new List<string>();
		if (ImageFileName != null)
		{
			list.Add(ImageFileName);
		}
		return list;
	}
}
