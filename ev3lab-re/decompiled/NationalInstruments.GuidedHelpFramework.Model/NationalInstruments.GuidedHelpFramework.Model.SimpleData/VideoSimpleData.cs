using System.Collections.Generic;
using System.Collections.ObjectModel;
using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.GuidedHelpFramework.Model.SimpleData;

public class VideoSimpleData : AbstractSimpleData, IParseGenerate, IUsesMediaDictionary, IMediaSimpleData
{
	public const string ImageOverlayFileNamePropertyName = "ImageOverlayFileName";

	public const string VideoFileNamePropertyName = "VideoFileName";

	public const string UserEditablePropertyName = "UserEditable";

	public const string CreatedByMediaControlPropertyName = "CreatedByMediaControl";

	private string _imageOverlayFileName;

	private string _videoFileName;

	private bool _userEditable;

	private bool _createdByMediaControl;

	public override string Version => "0";

	public string ImageOverlayFileName
	{
		get
		{
			return _imageOverlayFileName;
		}
		set
		{
			_imageOverlayFileName = value;
			RaiseSimpleDataChanged();
			RaisePropertyChanged("ImageOverlayFileName");
		}
	}

	public string VideoFileName
	{
		get
		{
			return _videoFileName;
		}
		set
		{
			_videoFileName = value;
			RaiseSimpleDataChanged();
			RaisePropertyChanged("VideoFileName");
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

	public VideoSimpleData()
	{
		UniqueID = "Video";
	}

	public bool TryParse(Collection<AttributeValue> attributeValues)
	{
		AttributeValue attributeValue = attributeValues.Find((AttributeValue a) => a.Attribute.Equals("VideoFileName"));
		if (attributeValue == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(attributeValue.Value))
		{
			VideoFileName = null;
		}
		else
		{
			VideoFileName = attributeValue.Value;
		}
		AttributeValue attributeValue2 = attributeValues.Find((AttributeValue a) => a.Attribute.Equals("ImageOverlayFileName"));
		if (attributeValue2 != null)
		{
			if (string.IsNullOrEmpty(attributeValue2.Value))
			{
				ImageOverlayFileName = null;
			}
			else
			{
				ImageOverlayFileName = attributeValue2.Value;
			}
		}
		AttributeValue attributeValue3 = attributeValues.Find((AttributeValue a) => a.Attribute.Equals("UserEditable"));
		if (attributeValue3 != null)
		{
			if (bool.TryParse(attributeValue3.Value, out var result))
			{
				UserEditable = result;
			}
		}
		else
		{
			UserEditable = false;
		}
		AttributeValue attributeValue4 = attributeValues.Find((AttributeValue a) => a.Attribute.Equals("CreatedByMediaControl"));
		if (attributeValue4 != null && bool.TryParse(attributeValue4.Value, out var result2) && result2)
		{
			SetToCreatedByMediaControl();
		}
		return true;
	}

	public Collection<AttributeValue> Generate()
	{
		Collection<AttributeValue> collection = new Collection<AttributeValue>();
		collection.Add(new AttributeValue("ImageOverlayFileName", ImageOverlayFileName));
		collection.Add(new AttributeValue("VideoFileName", VideoFileName));
		collection.Add(new AttributeValue("UserEditable", UserEditable.ToString()));
		collection.Add(new AttributeValue("CreatedByMediaControl", CreatedByMediaControl.ToString()));
		return collection;
	}

	public IEnumerable<string> GetFileNameList()
	{
		List<string> list = new List<string>();
		if (VideoFileName != null)
		{
			list.Add(VideoFileName);
		}
		if (ImageOverlayFileName != null)
		{
			list.Add(ImageOverlayFileName);
		}
		return list;
	}

	public void SetToCreatedByMediaControl()
	{
		_createdByMediaControl = true;
	}
}
