using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Interpolation.Algorithms;

public class CubicSplineInterpolation : IInterpolation
{
	private readonly CubicHermiteSplineInterpolation _spline;

	bool IInterpolation.SupportsDifferentiation => true;

	bool IInterpolation.SupportsIntegration => true;

	public CubicSplineInterpolation()
	{
		_spline = new CubicHermiteSplineInterpolation();
	}

	public CubicSplineInterpolation(IList<double> samplePoints, IList<double> sampleValues)
	{
		_spline = new CubicHermiteSplineInterpolation();
		Initialize(samplePoints, sampleValues);
	}

	public CubicSplineInterpolation(IList<double> samplePoints, IList<double> sampleValues, SplineBoundaryCondition leftBoundaryCondition, double leftBoundary, SplineBoundaryCondition rightBoundaryCondition, double rightBoundary)
	{
		_spline = new CubicHermiteSplineInterpolation();
		Initialize(samplePoints, sampleValues, leftBoundaryCondition, leftBoundary, rightBoundaryCondition, rightBoundary);
	}

	public void Initialize(IList<double> samplePoints, IList<double> sampleValues)
	{
		double[] sampleDerivatives = EvaluateSplineDerivatives(samplePoints, sampleValues, SplineBoundaryCondition.SecondDerivative, 0.0, SplineBoundaryCondition.SecondDerivative, 0.0);
		_spline.Initialize(samplePoints, sampleValues, sampleDerivatives);
	}

	public void Initialize(IList<double> samplePoints, IList<double> sampleValues, SplineBoundaryCondition leftBoundaryCondition, double leftBoundary, SplineBoundaryCondition rightBoundaryCondition, double rightBoundary)
	{
		double[] sampleDerivatives = EvaluateSplineDerivatives(samplePoints, sampleValues, leftBoundaryCondition, leftBoundary, rightBoundaryCondition, rightBoundary);
		_spline.Initialize(samplePoints, sampleValues, sampleDerivatives);
	}

	public static double[] EvaluateSplineDerivatives(IList<double> samplePoints, IList<double> sampleValues, SplineBoundaryCondition leftBoundaryCondition, double leftBoundary, SplineBoundaryCondition rightBoundaryCondition, double rightBoundary)
	{
		if (samplePoints == null)
		{
			throw new ArgumentNullException("samplePoints");
		}
		if (sampleValues == null)
		{
			throw new ArgumentNullException("sampleValues");
		}
		if (samplePoints.Count < 2)
		{
			throw new ArgumentOutOfRangeException("samplePoints");
		}
		if (samplePoints.Count != sampleValues.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		int count = samplePoints.Count;
		if (count == 2 && leftBoundaryCondition == SplineBoundaryCondition.ParabolicallyTerminated && rightBoundaryCondition == SplineBoundaryCondition.ParabolicallyTerminated)
		{
			leftBoundaryCondition = SplineBoundaryCondition.SecondDerivative;
			leftBoundary = 0.0;
			rightBoundaryCondition = SplineBoundaryCondition.SecondDerivative;
			rightBoundary = 0.0;
		}
		if (leftBoundaryCondition == SplineBoundaryCondition.Natural)
		{
			leftBoundaryCondition = SplineBoundaryCondition.SecondDerivative;
			leftBoundary = 0.0;
		}
		if (rightBoundaryCondition == SplineBoundaryCondition.Natural)
		{
			rightBoundaryCondition = SplineBoundaryCondition.SecondDerivative;
			rightBoundary = 0.0;
		}
		double[] array = new double[count];
		double[] array2 = new double[count];
		double[] array3 = new double[count];
		double[] array4 = new double[count];
		switch (leftBoundaryCondition)
		{
		case SplineBoundaryCondition.ParabolicallyTerminated:
			array[0] = 0.0;
			array2[0] = 1.0;
			array3[0] = 1.0;
			array4[0] = 2.0 * (sampleValues[1] - sampleValues[0]) / (samplePoints[1] - samplePoints[0]);
			break;
		case SplineBoundaryCondition.FirstDerivative:
			array[0] = 0.0;
			array2[0] = 1.0;
			array3[0] = 0.0;
			array4[0] = leftBoundary;
			break;
		case SplineBoundaryCondition.SecondDerivative:
			array[0] = 0.0;
			array2[0] = 2.0;
			array3[0] = 1.0;
			array4[0] = 3.0 * ((sampleValues[1] - sampleValues[0]) / (samplePoints[1] - samplePoints[0])) - 0.5 * leftBoundary * (samplePoints[1] - samplePoints[0]);
			break;
		default:
			throw new NotSupportedException(Resources.InvalidLeftBoundaryCondition);
		}
		for (int i = 1; i < samplePoints.Count - 1; i++)
		{
			array[i] = samplePoints[i + 1] - samplePoints[i];
			array2[i] = 2.0 * (samplePoints[i + 1] - samplePoints[i - 1]);
			array3[i] = samplePoints[i] - samplePoints[i - 1];
			array4[i] = 3.0 * (sampleValues[i] - sampleValues[i - 1]) / (samplePoints[i] - samplePoints[i - 1]) * (samplePoints[i + 1] - samplePoints[i]) + 3.0 * (sampleValues[i + 1] - sampleValues[i]) / (samplePoints[i + 1] - samplePoints[i]) * (samplePoints[i] - samplePoints[i - 1]);
		}
		switch (rightBoundaryCondition)
		{
		case SplineBoundaryCondition.ParabolicallyTerminated:
			array[count - 1] = 1.0;
			array2[count - 1] = 1.0;
			array3[count - 1] = 0.0;
			array4[count - 1] = 2.0 * (sampleValues[count - 1] - sampleValues[count - 2]) / (samplePoints[count - 1] - samplePoints[count - 2]);
			break;
		case SplineBoundaryCondition.FirstDerivative:
			array[count - 1] = 0.0;
			array2[count - 1] = 1.0;
			array3[count - 1] = 0.0;
			array4[count - 1] = rightBoundary;
			break;
		case SplineBoundaryCondition.SecondDerivative:
			array[count - 1] = 1.0;
			array2[count - 1] = 2.0;
			array3[count - 1] = 0.0;
			array4[count - 1] = 3.0 * (sampleValues[count - 1] - sampleValues[count - 2]) / (samplePoints[count - 1] - samplePoints[count - 2]) + 0.5 * rightBoundary * (samplePoints[count - 1] - samplePoints[count - 2]);
			break;
		default:
			throw new NotSupportedException(Resources.InvalidRightBoundaryCondition);
		}
		return SolveTridiagonal(array, array2, array3, array4);
	}

	public static double[] EvaluateSplineCoefficients(IList<double> samplePoints, IList<double> sampleValues, SplineBoundaryCondition leftBoundaryCondition, double leftBoundary, SplineBoundaryCondition rightBoundaryCondition, double rightBoundary)
	{
		double[] sampleDerivatives = EvaluateSplineDerivatives(samplePoints, sampleValues, leftBoundaryCondition, leftBoundary, rightBoundaryCondition, rightBoundary);
		return CubicHermiteSplineInterpolation.EvaluateSplineCoefficients(samplePoints, sampleValues, sampleDerivatives);
	}

	private static double[] SolveTridiagonal(double[] a, double[] b, double[] c, double[] d)
	{
		double[] array = new double[a.Length];
		for (int i = 1; i < a.Length; i++)
		{
			double num = a[i] / b[i - 1];
			b[i] -= num * c[i - 1];
			d[i] -= num * d[i - 1];
		}
		array[^1] = d[^1] / b[^1];
		for (int num2 = array.Length - 2; num2 >= 0; num2--)
		{
			array[num2] = (d[num2] - c[num2] * array[num2 + 1]) / b[num2];
		}
		return array;
	}

	public double Interpolate(double t)
	{
		return _spline.Interpolate(t);
	}

	public double Differentiate(double t)
	{
		return _spline.Differentiate(t);
	}

	public double Differentiate(double t, out double interpolatedValue, out double secondDerivative)
	{
		return _spline.Differentiate(t, out interpolatedValue, out secondDerivative);
	}

	public double Integrate(double t)
	{
		return _spline.Integrate(t);
	}
}
