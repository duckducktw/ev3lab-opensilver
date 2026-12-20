using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.Math;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Vi", Justification = "TODO")]
public static class RandomVi
{
	[ThreadStatic]
	private static Random _random;

	public static double Invoke()
	{
		if (_random == null)
		{
			_random = new Random();
		}
		return _random.NextDouble();
	}
}
