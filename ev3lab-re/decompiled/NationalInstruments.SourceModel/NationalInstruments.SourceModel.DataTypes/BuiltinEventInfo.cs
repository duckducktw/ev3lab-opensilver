using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace NationalInstruments.SourceModel.DataTypes;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class BuiltinEventInfo : IEventInfo, IMemberInfo
{
	private EventInfo _eventInfo;

	private static Dictionary<EventInfo, BuiltinEventInfo> _events = new Dictionary<EventInfo, BuiltinEventInfo>();

	public EventAttributes Attributes => _eventInfo.Attributes;

	public EventInfo CompiledEvent => _eventInfo;

	public IDataType EventHandlerType => BuiltinDataType.FromType(_eventInfo.EventHandlerType);

	public bool IsCompiled => true;

	public bool IsMulticast => _eventInfo.IsMulticast;

	public bool IsSpecialName => _eventInfo.IsSpecialName;

	public IDataType DeclaringType => BuiltinDataType.FromType(_eventInfo.DeclaringType);

	public MemberTypes MemberType => _eventInfo.MemberType;

	public string MemberName => _eventInfo.Name;

	public IDataType ReflectedType => BuiltinDataType.FromType(_eventInfo.ReflectedType);

	private BuiltinEventInfo(EventInfo eventInfo)
	{
		_eventInfo = eventInfo;
	}

	public static IEventInfo FromEventInfo(EventInfo eventInfo)
	{
		if ((object)eventInfo == null)
		{
			return null;
		}
		if (_events.TryGetValue(eventInfo, out var value))
		{
			return value;
		}
		value = new BuiltinEventInfo(eventInfo);
		_events[eventInfo] = value;
		return value;
	}

	public IMethodInfo GetAddMethod()
	{
		return BuiltinMethodInfo.FromMethodInfo(_eventInfo.GetAddMethod());
	}

	public IMethodInfo GetAddMethod(bool nonPublic)
	{
		return BuiltinMethodInfo.FromMethodInfo(_eventInfo.GetAddMethod(nonPublic));
	}

	public IMethodInfo GetRaiseMethod()
	{
		return BuiltinMethodInfo.FromMethodInfo(_eventInfo.GetRaiseMethod());
	}

	public IMethodInfo GetRaiseMethod(bool nonPublic)
	{
		return BuiltinMethodInfo.FromMethodInfo(_eventInfo.GetRaiseMethod(nonPublic));
	}

	public IMethodInfo GetRemoveMethod()
	{
		return BuiltinMethodInfo.FromMethodInfo(_eventInfo.GetRemoveMethod());
	}

	public IMethodInfo GetRemoveMethod(bool nonPublic)
	{
		return BuiltinMethodInfo.FromMethodInfo(_eventInfo.GetRemoveMethod(nonPublic));
	}

	public object[] GetCustomAttributes(bool inherit)
	{
		return _eventInfo.GetCustomAttributes(inherit);
	}

	public object[] GetCustomAttributes(Type attributeType, bool inherit)
	{
		return _eventInfo.GetCustomAttributes(attributeType, inherit);
	}

	public bool IsDefined(Type attributeType, bool inherit)
	{
		return _eventInfo.IsDefined(attributeType, inherit);
	}
}
