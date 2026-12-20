using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security;
using System.Text.RegularExpressions;
using System.Threading;
using NationalInstruments.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments;

[TypeConverter(typeof(ComplexDoubleConverter))]
public struct ComplexDouble : IFormattable, ISerializable
{
	private const string RealKey = "Real";

	private const string ImaginaryKey = "Imaginary";

	private const string OperationKey = "Operation";

	private const string SubtractionOperator = "-";

	private double _real;

	private double _imaginary;

	private static Regex DefaultMatcher;

	private static string ComplexDoublePatterns;

	private static string[] ComplexDoublePatternList;

	public double Real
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

	public double Imaginary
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

	public double Magnitude => Math.Sqrt(_real * _real + _imaginary * _imaginary);

	public double Phase => Math.Atan2(_imaginary, _real);

	public ComplexDouble ComplexConjugate => new ComplexDouble(Real, 0.0 - Imaginary);

	public static ComplexDouble Zero => new ComplexDouble(0.0, 0.0);

	public ComplexDouble(double real, double imaginary)
	{
		_real = real;
		_imaginary = imaginary;
	}

	private ComplexDouble(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
		_real = info.GetDouble("Real");
		_imaginary = info.GetDouble("Imaginary");
	}

	public static ComplexDouble FromDouble(double real)
	{
		return new ComplexDouble(real, 0.0);
	}

	public static ComplexDouble FromPolar(double magnitude, double phase)
	{
		return new ComplexDouble(magnitude * Math.Cos(phase), magnitude * Math.Sin(phase));
	}

	public ComplexDouble Plus()
	{
		return this;
	}

	public static ComplexDouble operator +(ComplexDouble c)
	{
		return c.Plus();
	}

	public ComplexDouble Negate()
	{
		return new ComplexDouble(0.0 - Real, 0.0 - Imaginary);
	}

	public static ComplexDouble operator -(ComplexDouble c)
	{
		return c.Negate();
	}

	public ComplexDouble Add(ComplexDouble c)
	{
		return new ComplexDouble(Real + c.Real, Imaginary + c.Imaginary);
	}

	public static ComplexDouble operator +(ComplexDouble c1, ComplexDouble c2)
	{
		return c1.Add(c2);
	}

	public ComplexDouble Subtract(ComplexDouble c)
	{
		return new ComplexDouble(Real - c.Real, Imaginary - c.Imaginary);
	}

	public static ComplexDouble operator -(ComplexDouble c1, ComplexDouble c2)
	{
		return c1.Subtract(c2);
	}

	public ComplexDouble Multiply(ComplexDouble c)
	{
		return new ComplexDouble(Real * c.Real - Imaginary * c.Imaginary, Real * c.Imaginary + Imaginary * c.Real);
	}

	public static ComplexDouble operator *(ComplexDouble c1, ComplexDouble c2)
	{
		return c1.Multiply(c2);
	}

	public ComplexDouble Divide(ComplexDouble c)
	{
		double num = c.Real * c.Real + c.Imaginary * c.Imaginary;
		return new ComplexDouble((Real * c.Real + Imaginary * c.Imaginary) / num, (Imaginary * c.Real - Real * c.Imaginary) / num);
	}

	public static ComplexDouble operator /(ComplexDouble c1, ComplexDouble c2)
	{
		return c1.Divide(c2);
	}

	public static explicit operator ComplexDouble(double real)
	{
		return FromDouble(real);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public static bool operator ==(ComplexDouble c1, ComplexDouble c2)
	{
		return c1.Equals(c2);
	}

	public static bool operator !=(ComplexDouble c1, ComplexDouble c2)
	{
		return !c1.Equals(c2);
	}

	public static bool Equals(ComplexDouble c1, ComplexDouble c2)
	{
		return c1.Equals(c2);
	}

	public override bool Equals(object obj)
	{
		if (!(obj is ComplexDouble))
		{
			return false;
		}
		return Equals((ComplexDouble)obj);
	}

	public bool Equals(ComplexDouble c)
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
			(_imaginary < 0.0) ? "-" : "+",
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

	[SecurityCritical]
	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
	}

	public static ComplexDouble[] ComposeArray(double[] realData, double[] imaginaryData)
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
		ComplexDouble[] array = new ComplexDouble[num];
		for (int i = 0; i < num; i++)
		{
			ref ComplexDouble reference = ref array[i];
			reference = new ComplexDouble(realData[i], imaginaryData[i]);
		}
		return array;
	}

	public static ComplexDouble[] ComposeArray(double[] realData, double[] imaginaryData, int startIndex, int length)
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
		ComplexDouble[] array = new ComplexDouble[length];
		int num2 = startIndex;
		int num3 = 0;
		while (num2 < startIndex + length)
		{
			ref ComplexDouble reference = ref array[num3];
			reference = new ComplexDouble(realData[num2], imaginaryData[num2]);
			num2++;
			num3++;
		}
		return array;
	}

	public static ComplexDouble[] ComposeArrayPolar(double[] magnitudes, double[] phases)
	{
		if (magnitudes == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("magnitudes");
		}
		if (phases == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("phases");
		}
		int num = magnitudes.Length;
		if (num != phases.Length)
		{
			throw ExceptionBuilder.ArrayLengthsNotEqual();
		}
		ComplexDouble[] array = new ComplexDouble[num];
		for (int i = 0; i < num; i++)
		{
			ref ComplexDouble reference = ref array[i];
			reference = FromPolar(magnitudes[i], phases[i]);
		}
		return array;
	}

	public static ComplexDouble[] ComposeArrayPolar(double[] magnitudes, double[] phases, int startIndex, int length)
	{
		if (magnitudes == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("magnitudes");
		}
		if (phases == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("phases");
		}
		int num = magnitudes.Length;
		if (num != phases.Length)
		{
			throw ExceptionBuilder.ArrayLengthsNotEqual();
		}
		if (startIndex < magnitudes.GetLowerBound(0) || startIndex >= num)
		{
			throw ExceptionBuilderBase.ArgumentOutOfRange("startIndex");
		}
		if (length < 0 || startIndex + length > num)
		{
			throw ExceptionBuilderBase.ArgumentOutOfRange("length");
		}
		ComplexDouble[] array = new ComplexDouble[length];
		int num2 = startIndex;
		int num3 = 0;
		while (num2 < startIndex + length)
		{
			ref ComplexDouble reference = ref array[num3];
			reference = FromPolar(magnitudes[num2], phases[num2]);
			num2++;
			num3++;
		}
		return array;
	}

	public static void DecomposeArray(ComplexDouble[] complexData, out double[] realData, out double[] imaginaryData)
	{
		if (complexData == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("complexData");
		}
		int length = complexData.Length;
		DecomposeArray(complexData, 0, length, out realData, out imaginaryData);
	}

	public static void DecomposeArray(ComplexDouble[] complexData, int startIndex, int length, out double[] realData, out double[] imaginaryData)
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
		realData = new double[length];
		imaginaryData = new double[length];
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

	public static void DecomposeArrayPolar(ComplexDouble[] complexData, out double[] magnitudes, out double[] phases)
	{
		if (complexData == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("complexData");
		}
		int length = complexData.Length;
		DecomposeArrayPolar(complexData, 0, length, out magnitudes, out phases);
	}

	public static void DecomposeArrayPolar(ComplexDouble[] complexData, int startIndex, int length, out double[] magnitudes, out double[] phases)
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
		magnitudes = new double[length];
		phases = new double[length];
		int num2 = startIndex;
		int num3 = 0;
		while (num2 < startIndex + length)
		{
			magnitudes[num3] = complexData[num2].Magnitude;
			phases[num3] = complexData[num2].Phase;
			num2++;
			num3++;
		}
	}

	public static double[] GetPhases(ComplexDouble[] complexData)
	{
		if (complexData == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("complexData");
		}
		int num = complexData.Length;
		double[] array = new double[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = complexData[i].Phase;
		}
		return array;
	}

	public static double[] GetMagnitudes(ComplexDouble[] complexData)
	{
		if (complexData == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("complexData");
		}
		int num = complexData.Length;
		double[] array = new double[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = complexData[i].Magnitude;
		}
		return array;
	}

	public static ComplexDouble Parse(string s)
	{
		return Parse(s, null);
	}

	public static ComplexDouble Parse(string s, IFormatProvider provider)
	{
		if (s == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("s");
		}
		Match match = GetMatcher(provider).Match(s);
		if (!match.Success)
		{
			throw ExceptionBuilder.InvalidComplexDoubleFormat(s);
		}
		NumberStyles style = NumberStyles.Float | NumberStyles.AllowThousands;
		double result = 0.0;
		if (!double.TryParse(match.Groups["Real"].Value, style, provider, out result))
		{
			throw ExceptionBuilder.InvalidComplexDoubleRealFormat(match.Groups["Real"].Value);
		}
		double result2 = 0.0;
		if (!double.TryParse(match.Groups["Imaginary"].Value, style, provider, out result2))
		{
			throw ExceptionBuilder.InvalidComplexDoubleImaginaryFormat(match.Groups["Imaginary"].Value);
		}
		string value = match.Groups["Operation"].Value;
		if (value == "-")
		{
			result2 = 0.0 - result2;
		}
		return new ComplexDouble(result, result2);
	}

	public static bool TryParse(string s, out ComplexDouble result)
	{
		return TryParse(s, null, out result);
	}

	public static bool TryParse(string s, IFormatProvider provider, out ComplexDouble result)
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
		InitializeMatcher();
		if (provider != null)
		{
			return CreateMatcher(provider);
		}
		return DefaultMatcher;
	}

	private static void InitializeMatcher()
	{
		if (ComplexDoublePatternList == null)
		{
			ComplexDoublePatternList = new string[5] { "(?<Real>{0})\\s*(?<Operation>[\\+-])\\s*(?<Imaginary>{0})[ij]", "(?<Real>{0})\\s*(?<Operation>[\\+-])\\s*[ij](?<Imaginary>{0})", "(?<Imaginary>{0})[ij]\\s*(?<Operation>[\\+-])\\s*(?<Real>{0})", "[ij](?<Imaginary>{0})\\s*(?<Operation>[\\+-])\\s*(?<Real>{0})", "\\((?<Real>{0})\\s*{1}\\s*(?<Imaginary>{0})\\)" };
			ComplexDoublePatterns = string.Join("|", ComplexDoublePatternList);
			DefaultMatcher = CreateMatcher(null);
		}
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
		string text = string.Format(CultureInfo.InvariantCulture, "[{0}{1}]?[\\d{2}]+(?:{3}\\d*)?(?:[eE][{0}{1}]?\\d+)?", new object[4]
		{
			Regex.Escape(numberFormatInfo.PositiveSign),
			Regex.Escape(numberFormatInfo.NegativeSign),
			Regex.Escape(numberFormatInfo.NumberGroupSeparator),
			Regex.Escape(numberFormatInfo.NumberDecimalSeparator)
		});
		string text2 = string.Format(CultureInfo.InvariantCulture, ComplexDoublePatterns, new object[2] { text, listSeparator });
		return new Regex(string.Format(CultureInfo.InvariantCulture, "^\\s*(?:{0})\\s*$", new object[1] { text2 }));
	}
}
