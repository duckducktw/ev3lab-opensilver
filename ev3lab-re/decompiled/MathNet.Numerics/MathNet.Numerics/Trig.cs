using System;
using System.Numerics;

namespace MathNet.Numerics;

public static class Trig
{
	private const double DegreeToGradConstant = 1.1111111111111112;

	public static double Cosecant(double radian)
	{
		return 1.0 / Math.Sin(radian);
	}

	public static Complex Cosecant(this Complex value)
	{
		if (value.IsReal())
		{
			return new Complex(Cosecant(value.Real), 0.0);
		}
		double num = Sine(value.Real);
		double num2 = HyperbolicSine(value.Imaginary);
		double num3 = num * num + num2 * num2;
		return new Complex(num * HyperbolicCosine(value.Imaginary) / num3, (0.0 - Cosine(value.Real)) * num2 / num3);
	}

	public static double Cosine(double radian)
	{
		return Math.Cos(radian);
	}

	public static Complex Cosine(this Complex value)
	{
		if (value.IsReal())
		{
			return new Complex(Cosine(value.Real), 0.0);
		}
		return new Complex(Cosine(value.Real) * HyperbolicCosine(value.Imaginary), (0.0 - Sine(value.Real)) * HyperbolicSine(value.Imaginary));
	}

	public static double Cotangent(double radian)
	{
		return 1.0 / Math.Tan(radian);
	}

	public static Complex Cotangent(this Complex value)
	{
		if (value.IsReal())
		{
			return new Complex(Cotangent(value.Real), 0.0);
		}
		double num = Sine(value.Real);
		double num2 = HyperbolicSine(value.Imaginary);
		double num3 = num * num + num2 * num2;
		return new Complex(num * Cosine(value.Real) / num3, (0.0 - num2) * HyperbolicCosine(value.Imaginary) / num3);
	}

	public static double DegreeToGrad(double degree)
	{
		return degree * 1.1111111111111112;
	}

	public static double DegreeToRadian(double degree)
	{
		return degree * (Math.PI / 180.0);
	}

	public static double GradToDegree(double grad)
	{
		return grad * 0.9;
	}

	public static double GradToRadian(double grad)
	{
		return grad * (Math.PI / 200.0);
	}

	public static double HyperbolicCosecant(double radian)
	{
		return 1.0 / HyperbolicSine(radian);
	}

	public static Complex HyperbolicCosecant(this Complex value)
	{
		if (value.IsReal())
		{
			return new Complex(HyperbolicCosecant(value.Real), 0.0);
		}
		Complex complex = value.Exponential();
		if (complex.IsInfinity())
		{
			return Complex.Zero;
		}
		return 2 * complex / (complex.Square() - 1);
	}

	public static double HyperbolicCosine(double radian)
	{
		return (Math.Exp(radian) + Math.Exp(0.0 - radian)) / 2.0;
	}

	public static Complex HyperbolicCosine(this Complex value)
	{
		if (value.IsReal())
		{
			return new Complex(HyperbolicCosine(value.Real), 0.0);
		}
		return new Complex(HyperbolicCosine(value.Real) * Cosine(value.Imaginary), HyperbolicSine(value.Real) * Sine(value.Imaginary));
	}

	public static double HyperbolicCotangent(double radian)
	{
		if (radian > 19.115)
		{
			return 1.0;
		}
		if (radian < -19.115)
		{
			return -1.0;
		}
		double num = Math.Exp(radian);
		double num2 = Math.Exp(0.0 - radian);
		return (num + num2) / (num - num2);
	}

	public static Complex HyperbolicCotangent(this Complex value)
	{
		if (value.IsReal())
		{
			return new Complex(HyperbolicCotangent(value.Real), 0.0);
		}
		double num = Sine(value.Imaginary);
		double num2 = HyperbolicSine(value.Real);
		if (double.IsInfinity(num2))
		{
			return new Complex(double.IsPositiveInfinity(num2) ? 1 : (-1), 0.0);
		}
		double num3 = num * num + num2 * num2;
		return new Complex(num2 * HyperbolicCosine(value.Real) / num3, num * Cosine(value.Imaginary) / num3);
	}

	public static double HyperbolicSecant(double radian)
	{
		return 1.0 / HyperbolicCosine(radian);
	}

	public static Complex HyperbolicSecant(this Complex value)
	{
		if (value.IsReal())
		{
			return new Complex(HyperbolicSecant(value.Real), 0.0);
		}
		Complex complex = value.Exponential();
		if (complex.IsInfinity())
		{
			return Complex.Zero;
		}
		return 2 * complex / (complex.Square() + 1);
	}

	public static double HyperbolicSine(double radian)
	{
		return (Math.Exp(radian) - Math.Exp(0.0 - radian)) / 2.0;
	}

	public static Complex HyperbolicSine(this Complex value)
	{
		if (value.IsReal())
		{
			return new Complex(HyperbolicSine(value.Real), 0.0);
		}
		return new Complex(HyperbolicSine(value.Real) * Cosine(value.Imaginary), HyperbolicCosine(value.Real) * Sine(value.Imaginary));
	}

	public static double HyperbolicTangent(double radian)
	{
		if (radian > 19.1)
		{
			return 1.0;
		}
		if (radian < -19.1)
		{
			return -1.0;
		}
		double num = Math.Exp(radian);
		double num2 = Math.Exp(0.0 - radian);
		return (num - num2) / (num + num2);
	}

	public static Complex HyperbolicTangent(this Complex value)
	{
		if (value.IsReal())
		{
			return new Complex(HyperbolicTangent(value.Real), 0.0);
		}
		double num = Cosine(value.Imaginary);
		double num2 = HyperbolicSine(value.Real);
		if (double.IsInfinity(num2))
		{
			return new Complex(double.IsPositiveInfinity(num2) ? 1 : (-1), 0.0);
		}
		double num3 = num * num + num2 * num2;
		return new Complex(HyperbolicCosine(value.Real) * num2 / num3, num * Sine(value.Imaginary) / num3);
	}

	public static double InverseCosecant(double radian)
	{
		return Math.Asin(1.0 / radian);
	}

	public static Complex InverseCosecant(this Complex value)
	{
		Complex complex = 1 / value;
		return -Complex.ImaginaryOne * (Complex.ImaginaryOne * complex + (1 - complex.Square()).SquareRoot()).NaturalLogarithm();
	}

	public static double InverseCosine(double radian)
	{
		return Math.Acos(radian);
	}

	public static Complex InverseCosine(this Complex value)
	{
		return -Complex.ImaginaryOne * (value + Complex.ImaginaryOne * (1 - value.Square()).SquareRoot()).NaturalLogarithm();
	}

	public static double InverseCotangent(double radian)
	{
		return Math.Atan(1.0 / radian);
	}

	public static Complex InverseCotangent(this Complex value)
	{
		if (value.IsZero())
		{
			return Math.PI / 2.0;
		}
		Complex complex = Complex.ImaginaryOne / value;
		return Complex.ImaginaryOne * 0.5 * ((1.0 - complex).NaturalLogarithm() - (1.0 + complex).NaturalLogarithm());
	}

	public static double InverseHyperbolicCosecant(double radian)
	{
		return InverseHyperbolicSine(1.0 / radian);
	}

	public static Complex InverseHyperbolicCosecant(this Complex value)
	{
		Complex complex = 1 / value;
		return (complex + (complex.Square() + 1).SquareRoot()).NaturalLogarithm();
	}

	public static double InverseHyperbolicCosine(double radian)
	{
		return Math.Log(radian + Math.Sqrt(radian - 1.0) * Math.Sqrt(radian + 1.0), Math.E);
	}

	public static Complex InverseHyperbolicCosine(this Complex value)
	{
		return (value + (value - 1).SquareRoot() * (value + 1).SquareRoot()).NaturalLogarithm();
	}

	public static double InverseHyperbolicCotangent(double radian)
	{
		return 0.5 * Math.Log((radian + 1.0) / (radian - 1.0), Math.E);
	}

	public static Complex InverseHyperbolicCotangent(this Complex value)
	{
		Complex complex = 1.0 / value;
		return 0.5 * ((1.0 + complex).NaturalLogarithm() - (1.0 - complex).NaturalLogarithm());
	}

	public static double InverseHyperbolicSecant(double radian)
	{
		return InverseHyperbolicCosine(1.0 / radian);
	}

	public static Complex InverseHyperbolicSecant(this Complex value)
	{
		Complex complex = 1 / value;
		return (complex + (complex - 1).SquareRoot() * (complex + 1).SquareRoot()).NaturalLogarithm();
	}

	public static double InverseHyperbolicSine(double radian)
	{
		return Math.Log(radian + Math.Sqrt(radian * radian + 1.0), Math.E);
	}

	public static Complex InverseHyperbolicSine(this Complex value)
	{
		return (value + (value.Square() + 1).SquareRoot()).NaturalLogarithm();
	}

	public static double InverseHyperbolicTangent(double radian)
	{
		return 0.5 * Math.Log((1.0 + radian) / (1.0 - radian), Math.E);
	}

	public static Complex InverseHyperbolicTangent(this Complex value)
	{
		return 0.5 * ((1 + value).NaturalLogarithm() - (1 - value).NaturalLogarithm());
	}

	public static double InverseSecant(double radian)
	{
		return Math.Acos(1.0 / radian);
	}

	public static Complex InverseSecant(this Complex value)
	{
		Complex complex = 1 / value;
		return -Complex.ImaginaryOne * (complex + Complex.ImaginaryOne * (1 - complex.Square()).SquareRoot()).NaturalLogarithm();
	}

	public static double InverseSine(double radian)
	{
		return Math.Asin(radian);
	}

	public static Complex InverseSine(this Complex value)
	{
		return -Complex.ImaginaryOne * ((1 - value.Square()).SquareRoot() + Complex.ImaginaryOne * value).NaturalLogarithm();
	}

	public static double InverseTangent(double radian)
	{
		return Math.Atan(radian);
	}

	public static Complex InverseTangent(this Complex value)
	{
		Complex complex = new Complex(0.0 - value.Imaginary, value.Real);
		return new Complex(0.0, 0.5) * ((1 - complex).NaturalLogarithm() - (1 + complex).NaturalLogarithm());
	}

	public static double RadianToDegree(double radian)
	{
		return radian / (Math.PI / 180.0);
	}

	public static double RadianToGrad(double radian)
	{
		return radian / (Math.PI / 200.0);
	}

	public static double Secant(double radian)
	{
		return 1.0 / Math.Cos(radian);
	}

	public static Complex Secant(this Complex value)
	{
		if (value.IsReal())
		{
			return new Complex(Secant(value.Real), 0.0);
		}
		double num = Cosine(value.Real);
		double num2 = HyperbolicSine(value.Imaginary);
		double num3 = num * num + num2 * num2;
		return new Complex(num * HyperbolicCosine(value.Imaginary) / num3, Sine(value.Real) * num2 / num3);
	}

	public static double Sine(double radian)
	{
		return Math.Sin(radian);
	}

	public static Complex Sine(this Complex value)
	{
		if (value.IsReal())
		{
			return new Complex(Sine(value.Real), 0.0);
		}
		return new Complex(Sine(value.Real) * HyperbolicCosine(value.Imaginary), Cosine(value.Real) * HyperbolicSine(value.Imaginary));
	}

	public static double Tangent(double radian)
	{
		return Math.Tan(radian);
	}

	public static Complex Tangent(this Complex value)
	{
		if (value.IsReal())
		{
			return new Complex(Tangent(value.Real), 0.0);
		}
		double num = Cosine(value.Real);
		double num2 = HyperbolicSine(value.Imaginary);
		double num3 = num * num + num2 * num2;
		return new Complex(Sine(value.Real) * num / num3, num2 * HyperbolicCosine(value.Imaginary) / num3);
	}
}
