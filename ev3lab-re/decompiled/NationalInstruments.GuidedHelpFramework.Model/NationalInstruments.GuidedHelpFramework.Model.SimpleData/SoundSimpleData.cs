using System.Collections.Generic;
using System.Collections.ObjectModel;
using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.GuidedHelpFramework.Model.SimpleData;

public class SoundSimpleData : AbstractSimpleData, IParseGenerate, IUsesMediaDictionary, IMediaSimpleData
{
	public const string SoundFileNamePropertyName = "SoundFileName";

	public const string UserEditablePropertyName = "UserEditable";

	public const string CreatedByMediaControlPropertyName = "CreatedByMediaControl";

	private string _soundFileName;

	private bool _userEditable;

	private bool _createdByMediaControl;

	public override string Version => "0";

	public string SoundFileName
	{
		get
		{
			return _soundFileName;
		}
		set
		{
			_soundFileName = value;
			RaiseSimpleDataChanged();
			RaisePropertyChanged("SoundFileName");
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

	public SoundSimpleData()
	{
		UniqueID = "Sound";
	}

	public bool TryParse(Collection<AttributeValue> attributeValues)
	{
		AttributeValue attributeValue = attributeValues.Find((AttributeValue a) => a.Attribute.Equals("SoundFileName"));
		if (attributeValue == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(attributeValue.Value))
		{
			SoundFileName = null;
		}
		else
		{
			SoundFileName = attributeValue.Value;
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
		collection.Add(new AttributeValue("SoundFileName", SoundFileName));
		collection.Add(new AttributeValue("UserEditable", UserEditable.ToString()));
		collection.Add(new AttributeValue("CreatedByMediaControl", CreatedByMediaControl.ToString()));
		return collection;
	}

	public IEnumerable<string> GetFileNameList()
	{
		List<string> list = new List<string>();
		if (SoundFileName != null)
		{
			list.Add(SoundFileName);
		}
		return list;
	}

	public void SetToCreatedByMediaControl()
	{
		_createdByMediaControl = true;
	}
}
