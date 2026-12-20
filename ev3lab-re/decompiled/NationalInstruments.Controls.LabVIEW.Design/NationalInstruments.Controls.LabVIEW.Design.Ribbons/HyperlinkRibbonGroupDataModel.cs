using System.Collections.Generic;
using System.ComponentModel;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public class HyperlinkRibbonGroupDataModel : INotifyPropertyChanged
{
	private static readonly PropertyIdentifier _navigateUriIdentifier = new PropertyIdentifier("TargetUrl");

	private static readonly PropertyIdentifier _targetNameIdentifier = new PropertyIdentifier("TargetName");

	private static readonly PropertyIdentifier _contentIdentifer = new PropertyIdentifier("Content");

	private PropertyIdentifierDataModel _navigateData;

	private PropertyIdentifierDataModel _targetNameData;

	private PropertyIdentifierDataModel _contentData;

	public string NavigateUri
	{
		get
		{
			if (_navigateData.Value != null)
			{
				return _navigateData.Value.ToString();
			}
			return string.Empty;
		}
		set
		{
			_navigateData.Value = value;
		}
	}

	public string TargetName
	{
		get
		{
			return (string)_targetNameData.Value;
		}
		set
		{
			_targetNameData.Value = value;
		}
	}

	public string Content
	{
		get
		{
			if (_contentData.Value != null)
			{
				return _contentData.Value.ToString();
			}
			return string.Empty;
		}
		set
		{
			_contentData.Value = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public HyperlinkRibbonGroupDataModel(IEnumerable<XamlElement> elements)
	{
		_navigateData = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(elements, _navigateUriIdentifier);
		_navigateData.PropertyChanged += OnNavigateDataChanged;
		_targetNameData = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(elements, _targetNameIdentifier);
		_targetNameData.PropertyChanged += OnTargetNameChanged;
		_contentData = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(elements, _contentIdentifer);
		_contentData.PropertyChanged += OnContentChanged;
	}

	private void OnContentChanged(object sender, PropertyChangedEventArgs e)
	{
		RaisePropertyChanged("Content");
	}

	private void OnTargetNameChanged(object sender, PropertyChangedEventArgs e)
	{
		RaisePropertyChanged("TargetName");
	}

	private void OnNavigateDataChanged(object sender, PropertyChangedEventArgs e)
	{
		RaisePropertyChanged("NavigateUri");
	}

	private void RaisePropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
