using System;
using System.ComponentModel;

namespace NationalInstruments.Restricted;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class GuardExceptions
{
	public const string BlankMessage = " ";

	public static readonly Func<object, string, string, Exception> CreateInvalidOperationException = (object value, string name, string message) => new InvalidOperationException(message);

	public static readonly Func<object, string, string, Exception> CreateArgumentException = (object value, string name, string message) => new ArgumentException(message, name);

	public static readonly Func<object, string, string, Exception> CreateArgumentNullException = (object value, string name, string message) => new ArgumentNullException(name);

	public static readonly Func<object, string, string, Exception> CreateArgumentOutOfRangeException = (object value, string name, string message) => new ArgumentOutOfRangeException(name, message);

	public static readonly Func<object, string, string, Exception> CreateInvalidEnumArgumentException = (object value, string name, string message) => new InvalidEnumArgumentException(name, Convert.ToInt32(value), value.GetType());

	public static readonly Func<object, string, string, Exception> CreateFormatException = (object value, string name, string message) => new FormatException(message);

	public static readonly Func<object, string, string, Exception> CreateObjectDisposedException = (object value, string name, string message) => new ObjectDisposedException(name);

	public static readonly Func<object, string, string, Exception> DefaultParamExceptionCreator = CreateArgumentException;

	public static readonly Func<object, string, string, Exception> DefaultValueExceptionCreator = CreateInvalidOperationException;
}
