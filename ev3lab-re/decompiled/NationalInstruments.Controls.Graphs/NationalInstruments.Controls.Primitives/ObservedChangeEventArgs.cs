using System;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public sealed class ObservedChangeEventArgs : EventArgs
{
	private readonly string _memberName;

	private readonly ObservedChangeSource _source;

	private readonly EventArgs _eventArgs;

	public string MemberName => _memberName;

	public ObservedChangeSource Source => _source;

	public EventArgs EventArgs => _eventArgs;

	public ObservedChangeEventArgs(string propertyName, bool isObserverProperty)
		: this(propertyName, (!isObserverProperty) ? ObservedChangeSource.ComponentProperty : ObservedChangeSource.ObserverProperty, null)
	{
	}

	public ObservedChangeEventArgs(string memberName, EventArgs eventArgs)
		: this(memberName, ObservedChangeSource.Event, eventArgs)
	{
		eventArgs.GuardParam("eventArgs").NotNull();
	}

	private ObservedChangeEventArgs(string memberName, ObservedChangeSource source, EventArgs eventArgs)
	{
		memberName.GuardParam("memberName").NotNull();
		_memberName = memberName;
		_source = source;
		_eventArgs = eventArgs;
	}

	public override string ToString()
	{
		string format = ((Source == ObservedChangeSource.Event) ? "{0}: MemberName={1}, EventArgs={3}" : "{0}: MemberName={1}, Source={2}");
		return format.FormatWithCurrentCulture(GetType().GetDisplayName(), MemberName, Source, EventArgs);
	}
}
