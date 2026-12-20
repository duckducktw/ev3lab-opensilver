using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.Serialization;
using NationalInstruments.Internal;

namespace NationalInstruments.Restricted;

[EditorBrowsable(EditorBrowsableState.Never)]
public abstract class ExceptionBuilderBase
{
	protected const int StackFramesToSkip = 2;

	protected static Exception Trace(Exception e)
	{
		Log.Error(e);
		return e;
	}

	public static Exception ArgumentNull(string argumentName)
	{
		return Trace(new ArgumentNullException(argumentName));
	}

	public static Exception ArgumentNull(string argumentName, string message)
	{
		return Trace(new ArgumentNullException(argumentName, message));
	}

	public static Exception ArgumentOutOfRange(string argumentName, string message)
	{
		return Trace(new ArgumentOutOfRangeException(argumentName, message));
	}

	public static Exception ArgumentOutOfRange(string argumentName)
	{
		return Trace(new ArgumentOutOfRangeException(argumentName));
	}

	public static Exception ArgumentOutOfRangeNaNOrInfinity(string argumentName)
	{
		return ArgumentOutOfRange(argumentName, "The value cannot be NaN, NegativeInfinity, or PositiveInfinity.");
	}

	public static Exception ArgumentOutOfRangeInfinity(string argumentName)
	{
		return ArgumentOutOfRange(argumentName, "The value cannot be NegativeInfinity, or PositiveInfinity.");
	}

	public static Exception ArgumentOutOfRangeNaN(string argumentName)
	{
		return ArgumentOutOfRange(argumentName, "The value cannot be NaN.");
	}

	public static Exception EmptyString(string argumentName)
	{
		return Trace(new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The parameter '{0}' cannot be an empty string.", new object[1] { argumentName }), argumentName));
	}

	public static Exception InvalidEnumArgument(string argumentName, int invalidValue, Type enumType)
	{
		return Trace(new InvalidEnumArgumentException(argumentName, invalidValue, enumType));
	}

	public static Exception InvalidArgument(string argumentName, string message, Exception innerException)
	{
		return Trace(new ArgumentException(message, innerException));
	}

	public static Exception InvalidArgument(string argumentName, string message)
	{
		return Trace(new ArgumentException(message, argumentName));
	}

	public static Exception InvalidArgument(string message)
	{
		return Trace(new ArgumentException(message));
	}

	public static Exception IndexOutOfRange()
	{
		return IndexOutOfRange("Value must be non-negative and less than the size of the collection.");
	}

	public static Exception IndexOutOfRange(string message)
	{
		return Trace(new IndexOutOfRangeException(message));
	}

	public static Exception NotFiniteNumber(string message, double offendingNumber)
	{
		return Trace(new NotFiniteNumberException(message));
	}

	public static Exception ObjectDisposed(string typeName)
	{
		return Trace(new ObjectDisposedException(typeName));
	}

	public static Exception ObjectDisposed(object obj)
	{
		return Trace(new ObjectDisposedException((obj != null) ? obj.GetType().FullName : string.Empty));
	}

	public static Exception NotSupported(string message)
	{
		return Trace(new NotSupportedException(message));
	}

	public static Exception NotSupported()
	{
		return Trace(new NotSupportedException());
	}

	public static Exception InvalidOperation(string message, Exception innerException)
	{
		return Trace(new InvalidOperationException(message, innerException));
	}

	public static Exception InvalidOperation(string message)
	{
		return Trace(new InvalidOperationException(message));
	}

	public static Exception InvalidOperation()
	{
		return Trace(new InvalidOperationException());
	}

	public static Exception TypedCollectionDoesNotSupportType(Type collectionType, object invalidObject)
	{
		string message = string.Format(CultureInfo.InvariantCulture, "The strongly typed collection {0} does not support objects of type {1}.", new object[2]
		{
			((object)collectionType == null) ? "(Unknown)" : collectionType.Name,
			(invalidObject == null) ? "(Unknown)" : invalidObject.GetType().Name
		});
		return Trace(new NotSupportedException(message));
	}

	public static Exception Format()
	{
		return Trace(new FormatException());
	}

	public static Exception Format(string message)
	{
		return Trace(new FormatException(message));
	}

	public static Exception Format(string message, Exception innerException)
	{
		return Trace(new FormatException(message, innerException));
	}

	public static Exception Serialization()
	{
		return Trace(new SerializationException());
	}

	public static Exception Serialization(string message)
	{
		return Trace(new SerializationException(message));
	}

	public static Exception NotImplemented()
	{
		return Trace(new NotImplementedException());
	}

	public static Exception NotImplemented(string message)
	{
		return Trace(new NotImplementedException(message));
	}

	public static Exception DllNotFound(string message)
	{
		return Trace(new DllNotFoundException(message));
	}

	public static Exception EntryPointNotFound(string message)
	{
		return Trace(new EntryPointNotFoundException(message));
	}

	public static Exception InvalidCast(string argumentName, Type typeToCastFrom, Type typeToCastTo)
	{
		return Trace(new InvalidCastException(string.Format(CultureInfo.InvariantCulture, "Cannot cast {0} from {1} to {2}.", new object[3] { argumentName, typeToCastFrom.Name, typeToCastTo.Name })));
	}
}
