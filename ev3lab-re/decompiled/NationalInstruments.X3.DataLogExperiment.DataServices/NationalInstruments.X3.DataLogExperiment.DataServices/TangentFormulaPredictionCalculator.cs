using System;
using System.Collections.Generic;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class TangentFormulaPredictionCalculator : FormulaPredictionCalculator
{
	public TangentFormulaPredictionCalculator(List<double> formulaArgs, double minClip, double maxClip)
		: base(4, formulaArgs, minClip, maxClip)
	{
	}

	public override double Calculate(double x)
	{
		return ClipValue(FormulaArgs[0] * Math.Tan(FormulaArgs[1] * x + FormulaArgs[2]) + FormulaArgs[3]);
	}
}
