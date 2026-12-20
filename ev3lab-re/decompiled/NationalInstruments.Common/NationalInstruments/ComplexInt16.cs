using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Threading;
using NationalInstruments.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments;

[TypeConverter(typeof(ComplexInt16Converter))]
public struct ComplexInt16 : IFormattable, ISerializable
{
	private const string RealKey = "Real";

	private const string ImaginaryKey = "Imaginary";

	private const string OperationKey = "Operation";

	private const string SubtractionOperator = "-";

	private short _real;

	private short _imaginary;

	private static readonly Regex DefaultMatcher;

	private static readonly string ComplexInt16Patterns;

	private static readonly string[] ComplexInt16PatternList;

	public short Real
	{
		get
		{
			return _real;
		}
		set
		{
			_real = value;
		}
	}

	public short Imaginary
	{
		get
		{
			return _imaginary;
		}
		set
		{
			_imaginary = value;
		}
	}

	public ComplexInt16 ComplexConjugate => new ComplexInt16(Real, (short)(-Imaginary));

	public static ComplexInt16 Zero => new ComplexInt16(0, 0);

	static ComplexInt16()
	{
		ComplexInt16PatternList = new string[5] { "(?<Real>{0})\\s*(?<Operation>[\\+-])\\s*(?<Imaginary>{0})[ij]", "(?<Real>{0})\\s*(?<Operation>[\\+-])\\s*[ij](?<Imaginary>{0})", "(?<Imaginary>{0})[ij]\\s*(?<Operation>[\\+-])\\s*(?<Real>{0})", "[ij](?<Imaginary>{0})\\s*(?<Operation>[\\+-])\\s*(?<Real>{0})", "\\((?<Real>{0})\\s*{1}\\s*(?<Imaginary>{0})\\)" };
		ComplexInt16Patterns = string.Join("|", ComplexInt16PatternList);
		DefaultMatcher = CreateMatcher(null);
	}

	public ComplexInt16(short real, short imaginary)
	{
		_real = real;
		_imaginary = imaginary;
	}

	private ComplexInt16(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
		_real = info.GetInt16("Real");
		_imaginary = info.GetInt16("Imaginary");
	}

	public static ComplexInt16 FromInt16(short real)
	{
		return new ComplexInt16(real, 0);
	}

	public ComplexInt16 Plus()
	{
		return this;
	}

	public static ComplexInt16 operator +(ComplexInt16 c)
	{
		return c.Plus();
	}

	public ComplexInt16 Negate()
	{
		return new ComplexInt16((short)(-Real), (short)(-Imaginary));
	}

	public static ComplexInt16 operator -(ComplexInt16 c)
	{
		return c.Negate();
	}

	public ComplexInt16 Add(ComplexInt16 c)
	{
		return checked(new ComplexInt16((short)(Real + c.Real), (short)(Imaginary + c.Imaginary)));
	}

	public static ComplexInt16 operator +(ComplexInt16 c1, ComplexInt16 c2)
	{
		return c1.Add(c2);
	}

	public ComplexInt16 Subtract(ComplexInt16 c)
	{
		return checked(new ComplexInt16((short)(Real - c.Real), (short)(Imaginary - c.Imaginary)));
	}

	public static ComplexInt16 operator -(ComplexInt16 c1, ComplexInt16 c2)
	{
		return c1.Subtract(c2);
	}

	public ComplexInt16 Multiply(ComplexInt16 c)
	{
		return checked(new ComplexInt16((short)(Real * c.Real - Imaginary * c.Imaginary), (short)(Real * c.Imaginary + Imaginary * c.Real)));
	}

	public static ComplexInt16 operator *(ComplexInt16 c1, ComplexInt16 c2)
	{
		return c1.Multiply(c2);
	}

	public ComplexInt16 Divide(ComplexInt16 c)
	{
		double num = c.Real * c.Real + c.Imaginary * c.Imaginary;
		return checked(new ComplexInt16((short)(((double)Real * (double)c.Real + (double)Imaginary * (double)c.Imaginary) / num), (short)(((double)Imaginary * (double)c.Real - (double)Real * (double)c.Imaginary) / num)));
	}

	public static ComplexInt16 operator /(ComplexInt16 c1, ComplexInt16 c2)
	{
		return c1.Divide(c2);
	}

	public static explicit operator ComplexInt16(short real)
	{
		return FromInt16(real);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public static bool operator ==(ComplexInt16 c1, ComplexInt16 c2)
	{
		return c1.Equals(c2);
	}

	public static bool operator !=(ComplexInt16 c1, ComplexInt16 c2)
	{
		return !c1.Equals(c2);
	}

	public static bool Equals(ComplexInt16 c1, ComplexInt16 c2)
	{
		return c1.Equals(c2);
	}

	public override bool Equals(object obj)
	{
		if (!(obj is ComplexInt16))
		{
			return false;
		}
		return Equals((ComplexInt16)obj);
	}

	public bool Equals(ComplexInt16 c)
	{
		if (Real == c.Real)
		{
			return Imaginary == c.Imaginary;
		}
		return false;
	}

	public override string ToString()
	{
		return ToString(null, null);
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0} {1} {2}i", new object[3]
		{
			_real.ToString(format, formatProvider),
			(_imaginary < 0) ? "-" : "+",
			Math.Abs(_imaginary).ToString(format, formatProvider)
		});
	}

	public string ToString(string format)
	{
		return ToString(format, null);
	}

	public string ToString(IFormatProvider formatProvider)
	{
		return ToString(null, formatProvider);
	}

	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
	}

	public static ComplexInt16[] ComposeArray(short[] realData, short[] imaginaryData)
	{
		if (realData == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("realData");
		}
		if (imaginaryData == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("imaginaryData");
		}
		int num = realData.Length;
		if (num != imaginaryData.Length)
		{
			throw ExceptionBuilder.ArrayLengthsNotEqual();
		}
		ComplexInt16[] array = new ComplexInt16[num];
		for (int i = 0; i < num; i++)
		{
			ref ComplexInt16 reference = ref array[i];
			reference = new ComplexInt16(realData[i], imaginaryData[i]);
		}
		return array;
	}

	public static ComplexInt16[] ComposeArray(short[] realData, short[] imaginaryData, int startIndex, int length)
	{
		if (realData == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("realData");
		}
		if (imaginaryData == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("imaginaryData");
		}
		int num = realData.Length;
		if (num != imaginaryData.Length)
		{
			throw ExceptionBuilder.ArrayLengthsNotEqual();
		}
		if (startIndex < realData.GetLowerBound(0) || startIndex >= num)
		{
			throw ExceptionBuilderBase.ArgumentOutOfRange("startIndex");
		}
		if (length < 0 || startIndex + length > num)
		{
			throw ExceptionBuilderBase.ArgumentOutOfRange("length");
		}
		ComplexInt16[] array = new ComplexInt16[length];
		int num2 = startIndex;
		int num3 = 0;
		while (num2 < startIndex + length)
		{
			ref ComplexInt16 reference = ref array[num3];
			reference = new ComplexInt16(realData[num2], imaginaryData[num2]);
			num2++;
			num3++;
		}
		return array;
	}

	public static void DecomposeArray(ComplexInt16[] complexData, out short[] realData, out short[] imaginaryData)
	{
		if (complexData == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("complexData");
		}
		int length = complexData.Length;
		DecomposeArray(complexData, 0, length, out realData, out imaginaryData);
	}

	public static void DecomposeArray(ComplexInt16[] complexData, int startIndex, int length, out short[] realData, out short[] imaginaryData)
	{
		if (complexData == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("complexData");
		}
		int num = complexData.Length;
		if (startIndex < complexData.GetLowerBound(0) || (startIndex != 0 && startIndex >= num))
		{
			throw ExceptionBuilderBase.ArgumentOutOfRange("startIndex");
		}
		if (length < 0 || startIndex + length > num)
		{
			throw ExceptionBuilderBase.ArgumentOutOfRange("length");
		}
		realData = new short[length];
		imaginaryData = new short[length];
		int num2 = startIndex;
		int num3 = 0;
		while (num2 < startIndex + length)
		{
			realData[num3] = complexData[num2].Real;
			imaginaryData[num3] = complexData[num2].Imaginary;
			num2++;
			num3++;
		}
	}

	public static ComplexInt16 Parse(string s)
	{
		return Parse(s, null);
	}

	public static ComplexInt16 Parse(string s, IFormatProvider provider)
	{
		if (s == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("s");
		}
		Match match = GetMatcher(provider).Match(s);
		if (!match.Success)
		{
			throw ExceptionBuilder.InvalidComplexInt16Format(s);
		}
		NumberStyles style = NumberStyles.Integer | NumberStyles.AllowThousands;
		short result = 0;
		if (!short.TryParse(match.Groups["Real"].Value, style, provider, out result))
		{
			throw ExceptionBuilder.InvalidComplexInt16RealFormat(match.Groups["Real"].Value);
		}
		short result2 = 0;
		if (!short.TryParse(match.Groups["Imaginary"].Value, style, provider, out result2))
		{
			throw ExceptionBuilder.InvalidComplexInt16ImaginaryFormat(match.Groups["Imaginary"].Value);
		}
		string value = match.Groups["Operation"].Value;
		if (value == "-")
		{
			result2 = (short)(-result2);
		}
		return new ComplexInt16(result, result2);
	}

	public static bool TryParse(string s, out ComplexInt16 result)
	{
		return TryParse(s, null, out result);
	}

	public static bool TryParse(string s, IFormatProvider provider, out ComplexInt16 result)
	{
		bool result2 = false;
		try
		{
			result = Parse(s, provider);
			result2 = true;
		}
		catch (Exception)
		{
			result = Zero;
		}
		return result2;
	}

	private static Regex GetMatcher(IFormatProvider provider)
	{
		if (provider != null)
		{
			return CreateMatcher(provider);
		}
		return DefaultMatcher;
	}

	private static Regex CreateMatcher(IFormatProvider provider)
	{
		CultureInfo cultureInfo = provider as CultureInfo;
		if (cultureInfo == null)
		{
			cultureInfo = Thread.CurrentThread.CurrentCulture;
		}
		NumberFormatInfo numberFormatInfo = ((cultureInfo.NumberFormat != null) ? cultureInfo.NumberFormat : NumberFormatInfo.CurrentInfo);
		string listSeparator = cultureInfo.TextInfo.ListSeparator;
		string text = string.Format(CultureInfo.InvariantCulture, "[{0}{1}]?[\\d{2}]+(?:[eE][{0}{1}]?\\d+)?", new object[3]
		{
			Regex.Escape(numberFormatInfo.PositiveSign),
			Regex.Escape(numberFormatInfo.NegativeSign),
			Regex.Escape(numberFormatInfo.NumberGroupSeparator)
		});
		string text2 = string.Format(CultureInfo.InvariantCulture, ComplexInt16Patterns, new object[2] { text, listSeparator });
		return new Regex(string.Format(CultureInfo.InvariantCulture, "^\\s*(?:{0})\\s*$", new object[1] { text2 }));
	}
}
