using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.InteropServices;
using NationalInstruments.SourceModel.Design;

namespace NationalInstruments.LabVIEW.CoreRuntime;

[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Error", Justification = "TODO")]
public class Error : IComparable, IComparable<Error>, IEquatable<Error>
{
	public bool Status { get; set; }

	public int Code { get; set; }

	public string Source { get; set; }

	public Error()
		: this(status: false, 0, string.Empty)
	{
	}

	public Error(bool status, int code, string source)
	{
		Status = status;
		Code = code;
		Source = source;
	}

	[VirtualInstrument("Bundle\\ Error")]
	public static Error SetError(bool status, int code, string source)
	{
		return new Error(status, code, source);
	}

	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "3#", Justification = "Have to")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "1#", Justification = "Have to")]
	[VirtualInstrument("Unbundle\\ Error")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "2#", Justification = "Have to")]
	public static void GetError([In] Error error, out bool status, out int code, out string source)
	{
		error = error ?? new Error();
		status = error.Status;
		code = error.Code;
		source = error.Source;
	}

	public static Error CreateErrorFromCode(RuntimeErrorCode code, string node, string vi)
	{
		if (code == RuntimeErrorCode.NoError)
		{
			return new Error(status: false, 0, string.Empty);
		}
		string text = code switch
		{
			RuntimeErrorCode.ArgumentError => "An input parameter is invalid.", 
			RuntimeErrorCode.BadClassCast => "Bad type cast.  The run-time value of this class cannot be treated as an instance of the given class.", 
			RuntimeErrorCode.FormatScanError => "Scan failed; the input string does not contain data in the expected format.", 
			RuntimeErrorCode.FormatTooFewSpecifiers => "Too few format specifiers", 
			RuntimeErrorCode.FormatTooManySpecifiers => "Too many format specifiers", 
			RuntimeErrorCode.FormatTypeMismatch => "Format specifier type mismatch", 
			RuntimeErrorCode.FormatUnknownConversion => "Unknown format specifier", 
			RuntimeErrorCode.FormatInvalidSpecifier => "The format string has an invalid specifier.", 
			_ => "Unknown error.", 
		};
		return new Error(status: true, (int)code, node + " in " + vi + ": " + text);
	}

	[SuppressMessage("Microsoft.Usage", "CA2225:OperatorOverloadsHaveNamedAlternates", Justification = "Implicit conversion is how our type prop and compiler work through reflection.")]
	public static implicit operator bool(Error error)
	{
		if (error != null)
		{
			return error.Status;
		}
		return false;
	}

	public bool Equals(Error other)
	{
		other = other ?? new Error();
		if (Status == other.Status && Code == other.Code)
		{
			return Source == other.Source;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator ==(Error lhs, Error rhs)
	{
		lhs = lhs ?? new Error();
		return lhs.Equals(rhs);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator !=(Error lhs, Error rhs)
	{
		return !(lhs == rhs);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public override bool Equals(object obj)
	{
		if (obj is Error)
		{
			return Equals(obj as Error);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Status.GetHashCode() + Code.GetHashCode() + Source.GetHashCode();
	}

	public int CompareTo(Error other)
	{
		other = other ?? new Error();
		if (Status == other.Status)
		{
			if (Code == other.Code)
			{
				return string.Compare(Source, other.Source, StringComparison.Ordinal);
			}
			return Code.CompareTo(other.Code);
		}
		return Status.CompareTo(other.Status);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public int CompareTo(object obj)
	{
		if (obj is Error)
		{
			return CompareTo(obj as Error);
		}
		throw new ArgumentException("An Error object is required for comparison");
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "e", Justification = "TODO")]
	public static bool operator <(Error e1, Error e2)
	{
		if (e1 == null)
		{
			if (e2 == null)
			{
				return false;
			}
			return e2.CompareTo(e1) > 0;
		}
		return e1.CompareTo(e2) < 0;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "e", Justification = "TODO")]
	public static bool operator >(Error e1, Error e2)
	{
		if (e1 == null)
		{
			if (e2 == null)
			{
				return false;
			}
			return e2.CompareTo(e1) < 0;
		}
		return e1.CompareTo(e2) > 0;
	}

	public Error Clone()
	{
		return new Error(Status, Code, Source);
	}

	public override string ToString()
	{
		return Status + ", " + Code.ToString(CultureInfo.CurrentCulture) + ", \"" + Source + "\"";
	}
}
