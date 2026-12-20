namespace MathNet.Numerics;

public interface IPrecisionSupport<T>
{
	double Norm();

	double NormOfDifference(T otherValue);
}
