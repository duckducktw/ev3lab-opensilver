using System;
using System.ComponentModel;
using NationalInstruments.GuidedHelpFramework.Interfaces;

namespace NationalInstruments.GuidedHelpFramework.Model;

public abstract class InternalGuidedHelpAPI : IGuidedHelpAPI, INavigateGuidedHelp, IGuidedHelpJavascript, IGuidedHelpStateChanged, INotifyPropertyChanged
{
	public const string CurrentModePropertyName = "CurrentMode";

	public const string CurrentGuidedHelpSizePropertyName = "CurrentGuidedHelpSize";

	public const string CurrentSectionPropertyName = "CurrentSection";

	public const string CurrentDataPropertyName = "CurrentData";

	private GuidedHelpStateMode _currentMode;

	private GuidedHelpSize _currentGuidedHelpSize;

	private GuidedHelpSlideSection _currentSection;

	private string _currentData;

	public abstract IMediaDictionary MediaDictionary { get; }

	public GuidedHelpStateMode CurrentMode
	{
		get
		{
			return _currentMode;
		}
		set
		{
			if (_currentMode != value)
			{
				_currentMode = value;
				RaisePropertyChanged("CurrentMode");
			}
		}
	}

	public GuidedHelpSize CurrentGuidedHelpSize
	{
		get
		{
			return _currentGuidedHelpSize;
		}
		set
		{
			if (_currentGuidedHelpSize != value)
			{
				_currentGuidedHelpSize = value;
				RaisePropertyChanged("CurrentGuidedHelpSize");
			}
		}
	}

	public GuidedHelpSlideSection CurrentSection
	{
		get
		{
			return _currentSection;
		}
		set
		{
			if (_currentSection != value)
			{
				_currentSection = value;
				RaisePropertyChanged("CurrentSection");
			}
		}
	}

	public string CurrentData
	{
		get
		{
			return _currentData;
		}
		set
		{
			if (!(_currentData == value))
			{
				_currentData = value;
				RaisePropertyChanged("CurrentData");
			}
		}
	}

	public event EventHandler<GuidedHelpJavascriptEventArgs> GuidedHelpJavascript;

	public event EventHandler<NavigateGuidedHelpEventArgs> NavigateGuidedHelp;

	public event EventHandler<GuidedHelpStateChangedEventArgs> GuidedHelpStateChanged;

	public event PropertyChangedEventHandler PropertyChanged;

	public abstract void JavascriptFunction(string p);

	protected InternalGuidedHelpAPI()
	{
		GuidedHelpStateChanged += GuidedHelpAPI_GuidedHelpStateChanged;
	}

	private void GuidedHelpAPI_GuidedHelpStateChanged(object sender, GuidedHelpStateChangedEventArgs e)
	{
		CurrentMode = e.Mode;
		CurrentGuidedHelpSize = e.Size;
		CurrentSection = e.Section;
		CurrentData = e.Data;
	}

	protected void OnGuidedHelpJavascript(GuidedHelpJavascriptEventArgs guidedHelpJavascriptArgs)
	{
		GuidedHelpJavascript?.Invoke(this, guidedHelpJavascriptArgs);
	}

	protected void OnNavigateGuidedHelp(NavigateGuidedHelpEventArgs navigateGuidedHelpArgs)
	{
		NavigateGuidedHelp?.Invoke(this, navigateGuidedHelpArgs);
	}

	public void ChangeGuidedHelpState(GuidedHelpStateChangedEventArgs e)
	{
		GuidedHelpStateChanged?.Invoke(this, e);
	}

	public void RaisePropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
