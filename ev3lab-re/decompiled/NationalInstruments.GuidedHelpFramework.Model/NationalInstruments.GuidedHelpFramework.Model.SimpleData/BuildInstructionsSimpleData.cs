using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.GuidedHelpFramework.Model.SimpleData;

public class BuildInstructionsSimpleData : AbstractSimpleData, IParseGenerate, IUsesMediaDictionary
{
	public const string CurrentImageIndexPropertyName = "CurrentImageIndex";

	public const string WideControlPropertyName = "WideControl";

	public const string CurrentImageFileNamePropertyName = "CurrentImageFileName";

	public const string ImageFileNamesPropertyName = "ImageFileNames";

	private const string ImageKeyName = "ImageKey";

	private int _currentImageIndex;

	private bool _wideControl;

	private ObservableCollection<string> _imageFileNames;

	public override string Version => "0";

	public int CurrentImageIndex
	{
		get
		{
			return _currentImageIndex;
		}
		set
		{
			_currentImageIndex = value;
			RaisePropertyChanged("CurrentImageIndex");
			RaisePropertyChanged("CurrentImageFileName");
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

	public string CurrentImageFileName
	{
		get
		{
			if (ImageFileNames == null || _currentImageIndex < 0 || _currentImageIndex >= ImageFileNames.Count)
			{
				return null;
			}
			return new StringBuilder(string.Empty + ImageFileNames[_currentImageIndex]).ToString();
		}
	}

	public ObservableCollection<string> ImageFileNames
	{
		get
		{
			return _imageFileNames;
		}
		set
		{
			_imageFileNames = value;
			if (_imageFileNames != null && _imageFileNames.Count == 0)
			{
				CurrentImageIndex = -1;
			}
			else if (_imageFileNames != null && _imageFileNames.Count > 0 && CurrentImageIndex == -1)
			{
				CurrentImageIndex = 0;
			}
			RaiseSimpleDataChanged();
			RaisePropertyChanged("ImageFileNames");
		}
	}

	public BuildInstructionsSimpleData()
	{
		UniqueID = "BuildInstructions";
		_imageFileNames = new ObservableCollection<string>();
		_currentImageIndex = -1;
	}

	public void NullCurrentImage()
	{
		if (ImageFileNames != null && _currentImageIndex >= 0 && _currentImageIndex < ImageFileNames.Count)
		{
			ImageFileNames[_currentImageIndex] = null;
		}
	}

	public bool TryParse(Collection<AttributeValue> attributeValues)
	{
		int i = 0;
		while (true)
		{
			AttributeValue attributeValue = attributeValues.Find((AttributeValue a) => a.Attribute.Equals("ImageKey" + i));
			if (attributeValue == null)
			{
				break;
			}
			if (!string.IsNullOrEmpty(attributeValue.Value))
			{
				ImageFileNames.Add(attributeValue.Value);
			}
			i++;
		}
		if (ImageFileNames.Count > 0)
		{
			CurrentImageIndex = 0;
		}
		AttributeValue attributeValue2 = attributeValues.Find((AttributeValue a) => a.Attribute.Equals("WideControl"));
		if (attributeValue2 != null)
		{
			if (bool.TryParse(attributeValue2.Value, out var result))
			{
				WideControl = result;
			}
		}
		else
		{
			WideControl = false;
		}
		return true;
	}

	public Collection<AttributeValue> Generate()
	{
		Collection<AttributeValue> collection = new Collection<AttributeValue>();
		for (int i = 0; i < ImageFileNames.Count; i++)
		{
			collection.Add(new AttributeValue("ImageKey" + i, ImageFileNames[i]));
		}
		collection.Add(new AttributeValue("WideControl", WideControl.ToString()));
		return collection;
	}

	public IEnumerable<string> GetFileNameList()
	{
		foreach (string item in ImageFileNames.Where((string a) => a != null))
		{
			yield return item;
		}
	}
}
