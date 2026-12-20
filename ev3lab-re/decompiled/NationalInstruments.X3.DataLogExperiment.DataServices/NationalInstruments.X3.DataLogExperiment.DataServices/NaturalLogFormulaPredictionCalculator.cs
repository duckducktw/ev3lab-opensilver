using System;
using System.Collections.Generic;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class NaturalLogFormulaPredictionCalculator : FormulaPredictionCalculator
{
	public NaturalLogFormulaPredictionCalculator(List<double> formulaArgs, double minClip, double maxClip)
		: base(3, formulaArgs, minClip, maxClip)
	{
	}

	public override double Calculate(double x)
	{
		return ClipValue(FormulaArgs[0] * Math.Log(FormulaArgs[1] * x + FormulaArgs[2], Math.E));
	}
}
