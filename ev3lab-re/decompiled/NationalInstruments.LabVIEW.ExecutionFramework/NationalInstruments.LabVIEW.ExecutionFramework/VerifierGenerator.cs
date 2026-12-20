using System;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

internal class VerifierGenerator
{
	private static Random _randomGen = new Random();

	private VerifierGenerator()
	{
	}

	public static int Next()
	{
		return _randomGen.Next();
	}
}
