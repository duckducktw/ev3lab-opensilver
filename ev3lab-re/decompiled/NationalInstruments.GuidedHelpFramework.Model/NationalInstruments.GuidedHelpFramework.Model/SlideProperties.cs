using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.GuidedHelpFramework.Model;

public class SlideProperties : Content, INotifyPropertyChanged
{
	public const string IsSignedPropertyName = "IsSigned";

	public const string GuidedHelpEditorSizePropertyName = "GuidedHelpSize";

	public const string SlideNamePropertyName = "SlideName";

	public const string NextButtonEnabledPropertyName = "NextButtonEnabled";

	public const string OnSlideChangedCommandPropertyName = "OnSlideChangedCommand";

	private bool _isSigned;

	private GuidedHelpSize _guidedHelpSize;

	private string _slideName;

	private bool _nextButtonEnabled;

	private string _onSlideChangedCommand;

	public string Signature { get; set; }

	public bool IsSigned
	{
		get
		{
			return _isSigned;
		}
		set
		{
			if (_isSigned != value)
			{
				_isSigned = value;
				RaisePropertyChanged("IsSigned");
			}
		}
	}

	public GuidedHelpSize GuidedHelpSize
	{
		get
		{
			return _guidedHelpSize;
		}
		set
		{
			if (_guidedHelpSize != value)
			{
				_guidedHelpSize = value;
				RaisePropertyChanged("GuidedHelpSize");
			}
		}
	}

	public string SlideName
	{
		get
		{
			return _slideName;
		}
		set
		{
			if (!(_slideName == value))
			{
				_slideName = value;
				RaisePropertyChanged("SlideName");
			}
		}
	}

	public bool NextButtonEnabled
	{
		get
		{
			return _nextButtonEnabled;
		}
		set
		{
			if (_nextButtonEnabled != value)
			{
				_nextButtonEnabled = value;
				RaisePropertyChanged("NextButtonEnabled");
			}
		}
	}

	public string OnSlideChangedCommand
	{
		get
		{
			return _onSlideChangedCommand;
		}
		set
		{
			if (!(_onSlideChangedCommand == value))
			{
				_onSlideChangedCommand = value;
				RaisePropertyChanged("OnSlideChangedCommand");
			}
		}
	}

	public new event PropertyChangedEventHandler PropertyChanged;

	public event EventHandler<SlidePropertiesDataChangedEventArgs> SlidePropertiesDataChanged;

	public SlideProperties()
	{
		SlideName = string.Empty;
		NextButtonEnabled = true;
		PropertyChanged += SlideProperties_PropertyChanged;
	}

	private void SlideProperties_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		RaiseSlidePropertiesDataChanged(new SlidePropertiesDataChangedEventArgs(this));
	}

	public SlideProperties CreateCopy(GuidedHelpGenerator generator, GuidedHelpParser parser)
	{
		SlideProperties slideProperties = null;
		bool isSigned = IsSigned;
		if (generator != null && parser != null)
		{
			using MemoryStream memoryStream = new MemoryStream();
			using XmlWriter xmlWriter = XmlWriter.Create(memoryStream);
			generator.Initialize(xmlWriter, null);
			generator.WriteSlidePropertiesForCopy(this);
			xmlWriter.Flush();
			memoryStream.Position = 0L;
			using XmlReader xmlReader = XmlReader.Create(memoryStream);
			xmlReader.Read();
			xmlReader.Read();
			parser.Initialize(xmlReader, default);
			ModelParserResult modelParserResult = parser.Parse();
			slideProperties = (SlideProperties)modelParserResult.RootElement;
		}
		slideProperties.IsSigned = isSigned;
		return slideProperties;
	}

	public void RaisePropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	public void RaiseSlidePropertiesDataChanged(SlidePropertiesDataChangedEventArgs e)
	{
		if (SlidePropertiesDataChanged != null)
		{
			SlidePropertiesDataChanged(this, e);
		}
	}
}
