using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using System.Text;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics;

[Serializable]
public struct Complex32(float real, float imaginary) : IFormattable, IEquatable<Complex32>, IPrecisionSupport<Complex32>
{
	private static readonly Complex32 _i = new Complex32(0f, 1f);

	private static readonly Complex32 _infinity = new Complex32(float.PositiveInfinity, float.PositiveInfinity);

	private static readonly Complex32 _nan = new Complex32(float.NaN, float.NaN);

	private static readonly Complex32 _one = new Complex32(1f, 0f);

	private static readonly Complex32 _zero = new Complex32(0f, 0f);

	private readonly float _real = real;

	private readonly float _imag = imaginary;

	public static Complex32 Infinity => _infinity;

	public static Complex32 NaN => _nan;

	public static Complex32 ImaginaryOne => _i;

	public static Complex32 Zero => new Complex32(0f, 0f);

	public static Complex32 One => _one;

	public float Real => _real;

	public float Imaginary => _imag;

	public float Magnitude => (float)Math.Sqrt(_real * _real + _imag * _imag);

	public float MagnitudeSquared => _real * _real + _imag * _imag;

	public float Phase
	{
		get
		{
			if (IsReal() && _real < 0f)
			{
				return (float)Math.PI;
			}
			if (!IsRealNonNegative())
			{
				return (float)Math.Atan2(_imag, _real);
			}
			return 0f;
		}
	}

	public Complex32 Sign
	{
		get
		{
			if (float.IsPositiveInfinity(_real) && float.IsPositiveInfinity(_imag))
			{
				return new Complex32(0.70710677f, 0.70710677f);
			}
			if (float.IsPositiveInfinity(_real) && float.IsNegativeInfinity(_imag))
			{
				return new Complex32(0.70710677f, -0.70710677f);
			}
			if (float.IsNegativeInfinity(_real) && float.IsPositiveInfinity(_imag))
			{
				return new Complex32(-0.70710677f, -0.70710677f);
			}
			if (float.IsNegativeInfinity(_real) && float.IsNegativeInfinity(_imag))
			{
				return new Complex32(-0.70710677f, 0.70710677f);
			}
			float num = SpecialFunctions.Hypotenuse(_real, _imag);
			if (num == 0f)
			{
				return Zero;
			}
			return new Complex32(_real / num, _imag / num);
		}
	}

	public bool IsZero()
	{
		if (_real == 0f)
		{
			return _imag == 0f;
		}
		return false;
	}

	public bool IsOne()
	{
		if (_real == 1f)
		{
			return _imag == 0f;
		}
		return false;
	}

	public bool IsImaginaryOne()
	{
		if (_real == 0f)
		{
			return _imag == 1f;
		}
		return false;
	}

	public bool IsNaN()
	{
		if (!float.IsNaN(_real))
		{
			return float.IsNaN(_imag);
		}
		return true;
	}

	public bool IsInfinity()
	{
		if (!float.IsInfinity(_real))
		{
			return float.IsInfinity(_imag);
		}
		return true;
	}

	public bool IsReal()
	{
		return _imag == 0f;
	}

	public bool IsRealNonNegative()
	{
		if (_imag == 0f)
		{
			return _real >= 0f;
		}
		return false;
	}

	public Complex32 Conjugate()
	{
		return new Complex32(_real, 0f - _imag);
	}

	public Complex32 Exponential()
	{
		float num = (float)Math.Exp(_real);
		if (IsReal())
		{
			return new Complex32(num, 0f);
		}
		return new Complex32(num * (float)Trig.Cosine(_imag), num * (float)Trig.Sine(_imag));
	}

	public Complex32 NaturalLogarithm()
	{
		if (IsRealNonNegative())
		{
			return new Complex32((float)Math.Log(_real), 0f);
		}
		return new Complex32(0.5f * (float)Math.Log(MagnitudeSquared), Phase);
	}

	public Complex32 Power(Complex32 exponent)
	{
		if (IsZero())
		{
			if (exponent.IsZero())
			{
				return One;
			}
			if (exponent.Real > 0f)
			{
				return Zero;
			}
			if (exponent.Real < 0f)
			{
				if (exponent.Imaginary == 0f)
				{
					return new Complex32(float.PositiveInfinity, 0f);
				}
				return new Complex32(float.PositiveInfinity, float.PositiveInfinity);
			}
			return NaN;
		}
		return (exponent * NaturalLogarithm()).Exponential();
	}

	public Complex32 Root(Complex32 rootExponent)
	{
		return Power(1f / rootExponent);
	}

	public Complex32 Square()
	{
		if (IsReal())
		{
			return new Complex32(_real * _real, 0f);
		}
		return new Complex32(_real * _real - _imag * _imag, 2f * _real * _imag);
	}

	public Complex32 SquareRoot()
	{
		if (IsRealNonNegative())
		{
			return new Complex32((float)Math.Sqrt(_real), 0f);
		}
		float num = Math.Abs(Real);
		float num2 = Math.Abs(Imaginary);
		double num4;
		if (num >= num2)
		{
			float num3 = Imaginary / Real;
			num4 = Math.Sqrt(num) * Math.Sqrt(0.5 * (1.0 + Math.Sqrt(1f + num3 * num3)));
		}
		else
		{
			float num5 = Real / Imaginary;
			num4 = Math.Sqrt(num2) * Math.Sqrt(0.5 * ((double)Math.Abs(num5) + Math.Sqrt(1f + num5 * num5)));
		}
		Complex32 result;
		if (Real >= 0f)
		{
			result = new Complex32((float)num4, (float)((double)Imaginary / (2.0 * num4)));
		}
		else
		{
			result = ((!(Imaginary >= 0f)) ? new Complex32((float)((double)num2 / (2.0 * num4)), (float)(0.0 - num4)) : new Complex32((float)((double)num2 / (2.0 * num4)), (float)num4));
		}
		return result;
	}

	public static Complex32 WithRealImaginary(float real, float imaginary)
	{
		return new Complex32(real, imaginary);
	}

	public static Complex32 WithModulusArgument(float modulus, float argument)
	{
		if (modulus < 0f)
		{
			throw new ArgumentOutOfRangeException("modulus", Resources.ArgumentNotNegative);
		}
		return new Complex32(modulus * (float)Math.Cos(argument), modulus * (float)Math.Sin(argument));
	}

	public override string ToString()
	{
		return ToString(null, null);
	}

	public string ToString(string format)
	{
		return ToString(format, null);
	}

	public string ToString(IFormatProvider formatProvider)
	{
		return ToString(null, formatProvider);
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder.Append("(");
		float real = _real;
		StringBuilder stringBuilder3 = stringBuilder2.Append(real.ToString(format, formatProvider)).Append(", ");
		float imag = _imag;
		stringBuilder3.Append(imag.ToString(format, formatProvider)).Append(")");
		return stringBuilder.ToString();
	}

	public bool Equals(Complex32 other)
	{
		if (IsNaN() || other.IsNaN())
		{
			return false;
		}
		if (IsInfinity() && other.IsInfinity())
		{
			return true;
		}
		if (_real.AlmostEqual(other._real))
		{
			return _imag.AlmostEqual(other._imag);
		}
		return false;
	}

	public override int GetHashCode()
	{
		float real = _real;
		int hashCode = real.GetHashCode();
		float imag = _imag;
		return hashCode ^ -imag.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		if (obj is Complex32)
		{
			return Equals((Complex32)obj);
		}
		return false;
	}

	public static bool operator ==(Complex32 complex1, Complex32 complex2)
	{
		return complex1.Equals(complex2);
	}

	public static bool operator !=(Complex32 complex1, Complex32 complex2)
	{
		return !complex1.Equals(complex2);
	}

	public static Complex32 operator +(Complex32 summand)
	{
		return summand;
	}

	public static Complex32 operator -(Complex32 subtrahend)
	{
		return new Complex32(0f - subtrahend._real, 0f - subtrahend._imag);
	}

	public static Complex32 operator +(Complex32 summand1, Complex32 summand2)
	{
		return new Complex32(summand1._real + summand2._real, summand1._imag + summand2._imag);
	}

	public static Complex32 operator -(Complex32 minuend, Complex32 subtrahend)
	{
		return new Complex32(minuend._real - subtrahend._real, minuend._imag - subtrahend._imag);
	}

	public static Complex32 operator +(Complex32 summand1, float summand2)
	{
		return new Complex32(summand1._real + summand2, summand1._imag);
	}

	public static Complex32 operator -(Complex32 minuend, float subtrahend)
	{
		return new Complex32(minuend._real - subtrahend, minuend._imag);
	}

	public static Complex32 operator +(float summand1, Complex32 summand2)
	{
		return new Complex32(summand2._real + summand1, summand2._imag);
	}

	public static Complex32 operator -(float minuend, Complex32 subtrahend)
	{
		return new Complex32(minuend - subtrahend._real, 0f - subtrahend._imag);
	}

	public static Complex32 operator *(Complex32 multiplicand, Complex32 multiplier)
	{
		return new Complex32(multiplicand._real * multiplier._real - multiplicand._imag * multiplier._imag, multiplicand._real * multiplier._imag + multiplicand._imag * multiplier._real);
	}

	public static Complex32 operator *(float multiplicand, Complex32 multiplier)
	{
		return new Complex32(multiplier._real * multiplicand, multiplier._imag * multiplicand);
	}

	public static Complex32 operator *(Complex32 multiplicand, float multiplier)
	{
		return new Complex32(multiplicand._real * multiplier, multiplicand._imag * multiplier);
	}

	public static Complex32 operator /(Complex32 dividend, Complex32 divisor)
	{
		if (dividend.IsZero() && divisor.IsZero())
		{
			return NaN;
		}
		if (divisor.IsZero())
		{
			return Infinity;
		}
		float magnitudeSquared = divisor.MagnitudeSquared;
		return new Complex32((dividend._real * divisor._real + dividend._imag * divisor._imag) / magnitudeSquared, (dividend._imag * divisor._real - dividend._real * divisor._imag) / magnitudeSquared);
	}

	public static Complex32 operator /(float dividend, Complex32 divisor)
	{
		if (dividend == 0f && divisor.IsZero())
		{
			return NaN;
		}
		if (divisor.IsZero())
		{
			return Infinity;
		}
		float magnitudeSquared = divisor.MagnitudeSquared;
		return new Complex32(dividend * divisor._real / magnitudeSquared, (0f - dividend) * divisor._imag / magnitudeSquared);
	}

	public static Complex32 operator /(Complex32 dividend, float divisor)
	{
		if (dividend.IsZero() && divisor == 0f)
		{
			return NaN;
		}
		if (divisor == 0f)
		{
			return Infinity;
		}
		return new Complex32(dividend._real / divisor, dividend._imag / divisor);
	}

	public Complex32 Plus()
	{
		return this;
	}

	public Complex32 Negate()
	{
		return -this;
	}

	public Complex32 Add(Complex32 other)
	{
		return this + other;
	}

	public Complex32 Subtract(Complex32 other)
	{
		return this - other;
	}

	public Complex32 Multiply(Complex32 multiplier)
	{
		return this * multiplier;
	}

	public Complex32 Divide(Complex32 divisor)
	{
		return this / divisor;
	}

	double IPrecisionSupport<Complex32>.Norm()
	{
		return MagnitudeSquared;
	}

	double IPrecisionSupport<Complex32>.NormOfDifference(Complex32 otherValue)
	{
		return (this - otherValue).MagnitudeSquared;
	}

	public static Complex32 Parse(string value)
	{
		return Parse(value, null);
	}

	public static Complex32 Parse(string value, IFormatProvider formatProvider)
	{
		if (value == null)
		{
			throw new ArgumentNullException(value);
		}
		value = value.Trim();
		if (value.Length == 0)
		{
			throw new FormatException();
		}
		if (value.StartsWith("(", StringComparison.Ordinal))
		{
			if (!value.EndsWith(")", StringComparison.Ordinal))
			{
				throw new FormatException();
			}
			value = value.Substring(1, value.Length - 2).Trim();
		}
		NumberFormatInfo numberFormatInfo = formatProvider.GetNumberFormatInfo();
		TextInfo textInfo = formatProvider.GetTextInfo();
		string[] keywords = new string[8] { textInfo.ListSeparator, numberFormatInfo.NaNSymbol, numberFormatInfo.NegativeInfinitySymbol, numberFormatInfo.PositiveInfinitySymbol, "+", "-", "i", "j" };
		LinkedList<string> linkedList = new LinkedList<string>();
		GlobalizationHelper.Tokenize(linkedList.AddFirst(value), keywords, 0);
		LinkedListNode<string> token = linkedList.First;
		float num = ParsePart(ref token, out var imaginary, formatProvider);
		if (token == null)
		{
			if (!imaginary)
			{
				return new Complex32(num, 0f);
			}
			return new Complex32(0f, num);
		}
		if (token.Value == textInfo.ListSeparator)
		{
			token = token.Next;
			if (imaginary)
			{
				throw new FormatException();
			}
			float imaginary2 = ParsePart(ref token, out var _, formatProvider);
			return new Complex32(num, imaginary2);
		}
		float num2 = ParsePart(ref token, out var imaginary4, formatProvider);
		if (!(imaginary ^ imaginary4))
		{
			throw new FormatException();
		}
		if (!imaginary)
		{
			return new Complex32(num, num2);
		}
		return new Complex32(num2, num);
	}

	private static float ParsePart(ref LinkedListNode<string> token, out bool imaginary, IFormatProvider format)
	{
		imaginary = false;
		if (token == null)
		{
			throw new FormatException();
		}
		if (token.Value == "+")
		{
			token = token.Next;
			if (token == null)
			{
				throw new FormatException();
			}
		}
		bool flag = false;
		if (token.Value == "-")
		{
			flag = true;
			token = token.Next;
			if (token == null)
			{
				throw new FormatException();
			}
		}
		if (string.Compare(token.Value, "i", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(token.Value, "j", StringComparison.OrdinalIgnoreCase) == 0)
		{
			imaginary = true;
			token = token.Next;
			if (token == null)
			{
				return (!flag) ? 1 : (-1);
			}
		}
		float num = GlobalizationHelper.ParseSingle(ref token);
		if (token != null && (string.Compare(token.Value, "i", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(token.Value, "j", StringComparison.OrdinalIgnoreCase) == 0))
		{
			if (imaginary)
			{
				throw new FormatException();
			}
			imaginary = true;
			token = token.Next;
		}
		if (!flag)
		{
			return num;
		}
		return 0f - num;
	}

	public static bool TryParse(string value, out Complex32 result)
	{
		return TryParse(value, null, out result);
	}

	public static bool TryParse(string value, IFormatProvider formatProvider, out Complex32 result)
	{
		try
		{
			result = Parse(value, formatProvider);
			return true;
		}
		catch (ArgumentNullException)
		{
			result = _zero;
			return false;
		}
		catch (FormatException)
		{
			result = _zero;
			return false;
		}
	}

	public static explicit operator Complex32(decimal value)
	{
		return new Complex32((float)value, 0f);
	}

	public static explicit operator Complex32(Complex value)
	{
		return new Complex32((float)value.Real, (float)value.Imaginary);
	}

	public static implicit operator Complex32(byte value)
	{
		return new Complex32((int)value, 0f);
	}

	public static implicit operator Complex32(short value)
	{
		return new Complex32(value, 0f);
	}

	[CLSCompliant(false)]
	public static implicit operator Complex32(sbyte value)
	{
		return new Complex32(value, 0f);
	}

	[CLSCompliant(false)]
	public static implicit operator Complex32(ushort value)
	{
		return new Complex32((int)value, 0f);
	}

	public static implicit operator Complex32(int value)
	{
		return new Complex32(value, 0f);
	}

	public static implicit operator Complex32(BigInteger value)
	{
		return new Complex32((long)value, 0f);
	}

	public static implicit operator Complex32(long value)
	{
		return new Complex32(value, 0f);
	}

	[CLSCompliant(false)]
	public static implicit operator Complex32(uint value)
	{
		return new Complex32(value, 0f);
	}

	[CLSCompliant(false)]
	public static implicit operator Complex32(ulong value)
	{
		return new Complex32(value, 0f);
	}

	public static implicit operator Complex32(float value)
	{
		return new Complex32(value, 0f);
	}

	public static explicit operator Complex32(double value)
	{
		return new Complex32((float)value, 0f);
	}

	public Complex ToComplex()
	{
		return new Complex(_real, _imag);
	}

	public static double Abs(Complex32 value)
	{
		return value.Magnitude;
	}

	public static Complex32 Acos(Complex32 value)
	{
		return (Complex32)value.ToComplex().InverseCosine();
	}

	public static Complex32 Asin(Complex32 value)
	{
		return (Complex32)value.ToComplex().InverseSine();
	}

	public static Complex32 Atan(Complex32 value)
	{
		return (Complex32)value.ToComplex().InverseTangent();
	}

	public static Complex32 Cos(Complex32 value)
	{
		return (Complex32)value.ToComplex().Cosine();
	}

	public static Complex32 Sin(Complex32 value)
	{
		return (Complex32)value.ToComplex().Sine();
	}

	public static Complex32 Tan(Complex32 value)
	{
		return (Complex32)value.ToComplex().Tangent();
	}

	public static Complex32 Cosh(Complex32 value)
	{
		return (Complex32)value.ToComplex().HyperbolicCosine();
	}

	public static Complex32 Sinh(Complex32 value)
	{
		return (Complex32)value.ToComplex().HyperbolicSine();
	}

	public static Complex32 Tanh(Complex32 value)
	{
		return (Complex32)value.ToComplex().HyperbolicTangent();
	}

	public static Complex32 Exp(Complex32 value)
	{
		return (Complex32)value.ToComplex().Exponential();
	}

	public static Complex32 FromPolarCoordinates(float magnitude, float phase)
	{
		return WithModulusArgument(magnitude, phase);
	}

	public static Complex32 Log(Complex32 value)
	{
		return (Complex32)value.ToComplex().NaturalLogarithm();
	}

	public static Complex32 Log(Complex32 value, float baseValue)
	{
		if ((double)baseValue == 1.0)
		{
			return float.NaN;
		}
		return (Complex32)(value.ToComplex().NaturalLogarithm() / Math.Log(baseValue, Math.E));
	}

	public static Complex32 Log10(Complex32 value)
	{
		return Log(value, 10f);
	}

	public static Complex32 Pow(Complex32 value, Complex32 power)
	{
		return value.Power(power);
	}

	public static Complex32 Pow(Complex32 value, float power)
	{
		return value.Power(power);
	}

	public static Complex32 Reciprocal(Complex32 value)
	{
		if (value.IsZero())
		{
			return _zero;
		}
		return 1f / value;
	}

	public static Complex32 Sqrt(Complex32 value)
	{
		return value.SquareRoot();
	}
}
