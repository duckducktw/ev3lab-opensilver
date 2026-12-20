using System;

namespace NationalInstruments.LabVIEW.FrontPanelRuntime;

public class PanelEventTableKey
{
	private string _keyName;

	private EventInfoEventType _keyType;

	public string KeyName
	{
		get
		{
			return _keyName;
		}
		set
		{
			_keyName = value;
		}
	}

	public EventInfoEventType KeyType
	{
		get
		{
			return _keyType;
		}
		set
		{
			if (!Enum.IsDefined(typeof(EventInfoEventType), value))
			{
				throw new ArgumentException("Bad value for enum EventInfoEventType");
			}
			_keyType = value;
		}
	}

	public PanelEventTableKey(string name, EventInfoEventType eventType)
	{
		KeyName = name;
		KeyType = eventType;
	}

	public override int GetHashCode()
	{
		string text = string.Concat(new object[4] { KeyName, "^", KeyType, "^" });
		return text.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		if (obj is PanelEventTableKey panelEventTableKey)
		{
			if (KeyName == panelEventTableKey.KeyName)
			{
				return KeyType == panelEventTableKey.KeyType;
			}
			return false;
		}
		return false;
	}
}
