using NationalInstruments.Restricted;

namespace System.ComponentModel;

public sealed class InvalidEnumArgumentException : ArgumentException
{
	public InvalidEnumArgumentException()
		: this(null)
	{
	}

	public InvalidEnumArgumentException(string message)
		: base(message)
	{
	}

	public InvalidEnumArgumentException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public InvalidEnumArgumentException(string argumentName, int invalidValue, Type enumClass)
		: base("The value of argument '{0}' ({1}) is invalid for Enum type '{2}'.".FormatWithCurrentCulture(argumentName, invalidValue, enumClass.Name), argumentName)
	{
	}
}
