using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Controls;

namespace NationalInstruments.LabVIEW.FrontPanelRuntime;

public class EventScriptActionInfo : INotifyPropertyChanged, IEquatable<EventScriptActionInfo>
{
	private Canvas _topLevelCanvas;

	private string _script;

	public IPanelEventHelpers PanelEventHelpers { get; set; }

	public Canvas TopLevelCanvas
	{
		get
		{
			return _topLevelCanvas;
		}
		set
		{
			if (value != _topLevelCanvas)
			{
				_topLevelCanvas = value;
			}
		}
	}

	public string Script
	{
		get
		{
			return _script;
		}
		set
		{
			string text = FrontPanelRunTimeSupport.XamlEscapeChars(value);
			if (_script != text)
			{
				_script = text;
				NotifyPropertyChanged("Script");
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public EventScriptActionInfo()
	{
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "orig", Justification = "TODO")]
	public EventScriptActionInfo(EventScriptActionInfo orig)
	{
		PanelEventHelpers = orig.PanelEventHelpers;
		TopLevelCanvas = orig.TopLevelCanvas;
		Script = orig.Script;
	}

	private void NotifyPropertyChanged(string propname)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propname));
		}
	}

	public bool Equals(EventScriptActionInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (Script != other.Script)
		{
			return false;
		}
		return true;
	}
}
