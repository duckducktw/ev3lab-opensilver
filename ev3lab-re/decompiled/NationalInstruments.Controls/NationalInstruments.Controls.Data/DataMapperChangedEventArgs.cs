using System;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data;

public sealed class DataMapperChangedEventArgs : EventArgs
{
	private readonly string _source;

	public string Source => _source;

	public DataMapperChangedEventArgs(string source)
	{
		source.GuardParam("source").NotNull().NotEmpty();
		_source = source;
	}

	public override string ToString()
	{
		return "{0}: Source={1}".FormatWithCurrentCulture(GetType().GetDisplayName(), Source);
	}
}
