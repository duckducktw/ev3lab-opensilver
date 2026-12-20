using System;

namespace Microsoft.Silverlight.Testing.UnitTesting.Metadata;

public class StringEventArgs : EventArgs
{
	private string _value;

	public string Value => _value;

	public StringEventArgs()
	{
	}

	public StringEventArgs(string value)
		: this()
	{
		_value = value;
	}
}
