using System;

namespace NationalInstruments.LabVIEW.FrontPanelRuntime;

public class PanelEventTableEntry
{
	private object _eventData;

	private EventInfoEventType _eventType;

	private EventInfoActionType _actionType;

	public string ControlName { get; set; }

	public object EventData
	{
		get
		{
			return _eventData;
		}
		set
		{
			_eventData = value;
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
			_eventType = value;
		}
	}

	public EventInfoActionType ActionType
	{
		get
		{
			return _actionType;
		}
		set
		{
			if (!Enum.IsDefined(typeof(EventInfoActionType), value))
			{
				throw new ArgumentException("Bad value for enum EventInfoActionType");
			}
			_actionType = value;
		}
	}

	public EventAnimationActionInfo EventAnimationActionInfo { get; set; }

	public EventSetPropertyActionInfo EventSetPropertyActionInfo { get; set; }

	public EventScriptActionInfo EventScriptActionInfo { get; set; }

	public PanelEventTableEntry(string name, object eventData, EventInfoEventType eventType, EventInfoActionType actionType, EventAnimationActionInfo eventAnimationActionInfo, EventSetPropertyActionInfo eventSetPropertyActionInfo, EventScriptActionInfo eventScriptActionInfo)
	{
		ControlName = name;
		EventType = eventType;
		EventData = eventData;
		ActionType = actionType;
		EventAnimationActionInfo = eventAnimationActionInfo;
		EventSetPropertyActionInfo = eventSetPropertyActionInfo;
		EventScriptActionInfo = eventScriptActionInfo;
	}
}
