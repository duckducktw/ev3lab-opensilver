using System;
using System.Collections.Generic;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class InverseTangentFormulaPredictionCalculator : FormulaPredictionCalculator
{
	public InverseTangentFormulaPredictionCalculator(List<double> formulaArgs, double minClip, double maxClip)
		: base(3, formulaArgs, minClip, maxClip)
	{
	}

	public override double Calculate(double x)
	{
		return ClipValue(Math.Atan(FormulaArgs[0] * x + FormulaArgs[1]) + FormulaArgs[2]);
	}
}
