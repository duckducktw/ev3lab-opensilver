using System;

namespace NationalInstruments.Composition;

[AttributeUsage(AttributeTargets.Assembly)]
public sealed class ParticipatesInCompositionAttribute : Attribute
{
	public bool RootCatalog { get; private set; }

	public ParticipatesInCompositionAttribute()
	{
	}

	public ParticipatesInCompositionAttribute(bool rootCatalog)
	{
		RootCatalog = rootCatalog;
	}
}
