using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace NationalInstruments.LabVIEW.FrontPanelRuntime;

[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "This may be used in the future")]
public class EventInfo : INotifyPropertyChanged, IEquatable<EventInfo>
{
	private Canvas _topLevelCanvas;

	private string _eventName;

	private object _eventData;

	private EventInfoEventType _eventType;

	private EventInfoActionType _eventActionType;

	private EventAnimationActionInfo _eventAnimationActionInfo;

	private EventSetPropertyActionInfo _eventSetPropertyActionInfo;

	private EventScriptActionInfo _eventScriptActionInfo;

	private bool _hiddenEvent;

	private List<string> _propertyNameList;

	private bool _propertyChangedSelected;

	private bool _isButton;

	private static string[] _notButtonEventInfoEventTypeStrings = new string[8] { "MouseLeftButtonDown", "MouseLeftButtonUp", "MouseEnter", "MouseLeave", "MouseMove", "Loaded", "PropertyChanged", "VIStopped" };

	private static string[] _buttonEventInfoEventTypeStrings = new string[7] { "MouseEnter", "MouseLeave", "MouseMove", "Click", "Loaded", "PropertyChanged", "VIStopped" };

	public IPanelEventHelpers PanelEventHelpers
	{
		get
		{
			return _eventAnimationActionInfo.PanelEventHelpers;
		}
		set
		{
			if (_eventAnimationActionInfo != null)
			{
				_eventAnimationActionInfo.PanelEventHelpers = value;
			}
			if (_eventSetPropertyActionInfo != null)
			{
				_eventSetPropertyActionInfo.PanelEventHelpers = value;
			}
			if (_eventScriptActionInfo != null)
			{
				_eventScriptActionInfo.PanelEventHelpers = value;
			}
		}
	}

	public Canvas TopLevelCanvas
	{
		get
		{
			return _topLevelCanvas;
		}
		set
		{
			_topLevelCanvas = value;
			_eventAnimationActionInfo.TopLevelCanvas = value;
			_eventSetPropertyActionInfo.TopLevelCanvas = value;
			_eventScriptActionInfo.TopLevelCanvas = value;
		}
	}

	public string ControlName
	{
		get
		{
			if (_eventActionType == EventInfoActionType.RunAnimation)
			{
				return _eventAnimationActionInfo.ControlName;
			}
			if (_eventActionType == EventInfoActionType.SetPropertyValue)
			{
				return _eventSetPropertyActionInfo.ControlName;
			}
			return null;
		}
		set
		{
			_eventAnimationActionInfo.ControlName = value;
			_eventSetPropertyActionInfo.ControlName = value;
		}
	}

	public EventAnimationActionInfo EventAnimationActionInfo
	{
		get
		{
			return _eventAnimationActionInfo;
		}
		set
		{
			_eventAnimationActionInfo = value;
			NotifyPropertyChanged("EventAnimationActionInfo");
		}
	}

	public EventSetPropertyActionInfo EventSetPropertyActionInfo
	{
		get
		{
			return _eventSetPropertyActionInfo;
		}
		set
		{
			_eventSetPropertyActionInfo = value;
			NotifyPropertyChanged("EventSetPropertyActionInfo");
		}
	}

	public EventScriptActionInfo EventScriptActionInfo
	{
		get
		{
			return _eventScriptActionInfo;
		}
		set
		{
			_eventScriptActionInfo = value;
			NotifyPropertyChanged("EventSetPropertyActionInfo");
		}
	}

	public EventInfoActionType EventActionType
	{
		get
		{
			return _eventActionType;
		}
		set
		{
			if (!Enum.IsDefined(typeof(EventInfoActionType), value))
			{
				throw new ArgumentException("Bad value for enum EventInfoActionType");
			}
			if (_eventActionType != value)
			{
				_eventActionType = value;
				NotifyPropertyChanged("EventActionType");
			}
		}
	}

	public string EventName
	{
		get
		{
			return _eventName;
		}
		set
		{
			if (!NameValidator.IsValidName(value))
			{
				throw new ArgumentException("bad value for name");
			}
			if (_eventName != value)
			{
				_eventName = value;
				NotifyPropertyChanged("EventName");
			}
		}
	}

	public object EventData
	{
		get
		{
			return _eventData;
		}
		set
		{
			_eventData = value;
			NotifyPropertyChanged("EventData");
		}
	}

	public EventInfoEventType EventType
	{
		get
		{
			return _eventType;
		}
		set
		{
			if (!Enum.IsDefined(typeof(EventInfoEventType), value))
			{
				throw new ArgumentException("Bad value for enum EventInfoEventType");
			}
			if (_eventType != value)
			{
				_eventType = value;
				NotifyPropertyChanged("EventType");
				PropertyChangedSelected = _eventType == EventInfoEventType.PropertyChanged;
			}
		}
	}

	public string EventTypeString
	{
		get
		{
			return ConvertEventTypeToString(EventType);
		}
		set
		{
			EventType = ConvertEventStringToEventType(value);
			NotifyPropertyChanged("EventTypeString");
		}
	}

	public IEnumerable<string> EventTypeStrings
	{
		get
		{
			if (_isButton)
			{
				return _buttonEventInfoEventTypeStrings;
			}
			return _notButtonEventInfoEventTypeStrings;
		}
	}

	public bool HiddenEvent
	{
		get
		{
			return _hiddenEvent;
		}
		set
		{
			_hiddenEvent = value;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<string> PropertyNameList
	{
		get
		{
			return _propertyNameList;
		}
		set
		{
			_propertyNameList = value;
			NotifyPropertyChanged("PropertyNameList");
		}
	}

	public bool PropertyChangedSelected
	{
		get
		{
			return _propertyChangedSelected;
		}
		set
		{
			_propertyChangedSelected = value;
			NotifyPropertyChanged("PropertyChangedSelected");
		}
	}

	public bool IsButton
	{
		get
		{
			return _isButton;
		}
		set
		{
			_isButton = value;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public EventInfo()
	{
		_eventAnimationActionInfo = new EventAnimationActionInfo();
		_eventSetPropertyActionInfo = new EventSetPropertyActionInfo();
		_eventScriptActionInfo = new EventScriptActionInfo();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "orig", Justification = "TODO")]
	public EventInfo(EventInfo orig)
	{
		_eventAnimationActionInfo = new EventAnimationActionInfo(orig.EventAnimationActionInfo);
		_eventSetPropertyActionInfo = new EventSetPropertyActionInfo(orig.EventSetPropertyActionInfo);
		_eventScriptActionInfo = new EventScriptActionInfo(orig.EventScriptActionInfo);
		TopLevelCanvas = orig.TopLevelCanvas;
		ControlName = orig.ControlName;
		EventName = orig.EventName;
		EventData = orig.EventData;
		EventType = orig.EventType;
		PropertyChangedSelected = orig.PropertyChangedSelected;
		HiddenEvent = orig.HiddenEvent;
		EventActionType = orig.EventActionType;
		PanelEventHelpers = orig.PanelEventHelpers;
		IsButton = orig.IsButton;
		if (orig.PropertyNameList != null)
		{
			PropertyNameList = new List<string>(orig.PropertyNameList);
		}
	}

	public object Clone()
	{
		return new EventInfo(this);
	}

	public bool Equals(EventInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (EventName != other.EventName)
		{
			return false;
		}
		if (EventData != other.EventData)
		{
			return false;
		}
		if (EventType != other.EventType)
		{
			return false;
		}
		if (HiddenEvent != other.HiddenEvent)
		{
			return false;
		}
		if (IsButton != other.IsButton)
		{
			return false;
		}
		if (PropertyChangedSelected != other.PropertyChangedSelected)
		{
			return false;
		}
		if (EventActionType != other.EventActionType)
		{
			return false;
		}
		if (EventActionType == EventInfoActionType.RunAnimation && !_eventAnimationActionInfo.Equals(other._eventAnimationActionInfo))
		{
			return false;
		}
		if (EventActionType == EventInfoActionType.SetPropertyValue && !_eventSetPropertyActionInfo.Equals(other._eventSetPropertyActionInfo))
		{
			return false;
		}
		if (EventActionType == EventInfoActionType.Script && !_eventScriptActionInfo.Equals(other._eventScriptActionInfo))
		{
			return false;
		}
		return true;
	}

	public override string ToString()
	{
		return _eventName;
	}

	private void NotifyPropertyChanged(string propname)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propname));
		}
	}

	public static string ConvertEventTypeToString(EventInfoEventType eventType)
	{
		return eventType switch
		{
			EventInfoEventType.MouseLeftButtonDown => "MouseLeftButtonDown", 
			EventInfoEventType.MouseLeftButtonUp => "MouseLeftButtonUp", 
			EventInfoEventType.MouseEnter => "MouseEnter", 
			EventInfoEventType.MouseLeave => "MouseLeave", 
			EventInfoEventType.MouseMove => "MouseMove", 
			EventInfoEventType.Click => "Click", 
			EventInfoEventType.Loaded => "Loaded", 
			EventInfoEventType.PropertyChanged => "PropertyChanged", 
			EventInfoEventType.VIStopped => "VIStopped", 
			_ => "NoEvent", 
		};
	}

	public static EventInfoEventType ConvertEventStringToEventType(string eventName)
	{
		if (string.Compare(eventName, "MouseLeftButtonDown", StringComparison.Ordinal) == 0)
		{
			return EventInfoEventType.MouseLeftButtonDown;
		}
		if (string.Compare(eventName, "MouseLeftButtonUp", StringComparison.Ordinal) == 0)
		{
			return EventInfoEventType.MouseLeftButtonUp;
		}
		if (string.Compare(eventName, "MouseEnter", StringComparison.Ordinal) == 0)
		{
			return EventInfoEventType.MouseEnter;
		}
		if (string.Compare(eventName, "MouseLeave", StringComparison.Ordinal) == 0)
		{
			return EventInfoEventType.MouseLeave;
		}
		if (string.Compare(eventName, "MouseMove", StringComparison.Ordinal) == 0)
		{
			return EventInfoEventType.MouseMove;
		}
		if (string.Compare(eventName, "Click", StringComparison.Ordinal) == 0)
		{
			return EventInfoEventType.Click;
		}
		if (string.Compare(eventName, "Loaded", StringComparison.Ordinal) == 0)
		{
			return EventInfoEventType.Loaded;
		}
		if (string.Compare(eventName, "PropertyChanged", StringComparison.Ordinal) == 0)
		{
			return EventInfoEventType.PropertyChanged;
		}
		if (string.Compare(eventName, "VIStopped", StringComparison.Ordinal) == 0)
		{
			return EventInfoEventType.VIStopped;
		}
		return EventInfoEventType.NoEvent;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "t", Justification = "TODO")]
	public void FilterEventList(Type t)
	{
		IsButton = t.IsSubclassOf(typeof(ButtonBase));
	}
}
