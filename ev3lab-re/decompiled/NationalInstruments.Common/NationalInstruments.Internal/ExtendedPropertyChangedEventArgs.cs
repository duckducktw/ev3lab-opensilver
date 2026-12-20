using System;

namespace NationalInstruments.Internal;

internal class ExtendedPropertyChangedEventArgs : EventArgs
{
	private string _key;

	public string Key => _key;

	public ExtendedPropertyChangedEventArgs(string key)
	{
		_key = key;
	}
}
