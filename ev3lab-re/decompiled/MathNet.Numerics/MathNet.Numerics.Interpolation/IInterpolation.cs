namespace MathNet.Numerics.Interpolation;

public interface IInterpolation
{
	bool SupportsDifferentiation { get; }

	bool SupportsIntegration { get; }

	double Interpolate(double t);

	double Differentiate(double t);

	double Differentiate(double t, out double interpolatedValue, out double secondDerivative);

	double Integrate(double t);
}
