using System;

namespace NationalInstruments;

public static class ExceptionGenerator
{
	public static void ArgumentNull(string valueName)
	{
		valueName.VerifyArgumentIsNotNull("valueName");
		throw new ArgumentNullException(valueName);
	}

	public static void ArgumentNull(string valueName, string message)
	{
		valueName.VerifyArgumentIsNotNull("valueName");
		message.VerifyArgumentIsNotNullOrEmpty("message");
		throw new ArgumentNullException(valueName, message);
	}

	public static void Argument(string valueName)
	{
		valueName.VerifyArgumentIsNotNull("valueName");
		throw new ArgumentException(valueName);
	}

	public static void Argument(string valueName, string message)
	{
		valueName.VerifyArgumentIsNotNull("valueName");
		message.VerifyArgumentIsNotNullOrEmpty("message");
		throw new ArgumentException(message, valueName);
	}

	public static void ArgumentOutOfRange(string valueName)
	{
		valueName.VerifyArgumentIsNotNull("valueName");
		throw new ArgumentOutOfRangeException(valueName);
	}

	public static void ArgumentOutOfRange(string valueName, string message)
	{
		valueName.VerifyArgumentIsNotNull("valueName");
		message.VerifyArgumentIsNotNullOrEmpty("message");
		throw new ArgumentOutOfRangeException(valueName, message);
	}

	public static void InvalidOperation(string message)
	{
		message.VerifyArgumentIsNotNullOrEmpty("message");
		throw new InvalidOperationException(message);
	}

	public static void InvalidState(string message)
	{
		message.VerifyArgumentIsNotNullOrEmpty(message);
		throw new InvalidStateException(message);
	}

	public static void Logic(string message)
	{
		message.VerifyArgumentIsNotNullOrEmpty(message);
		throw new LogicException(message);
	}
}
