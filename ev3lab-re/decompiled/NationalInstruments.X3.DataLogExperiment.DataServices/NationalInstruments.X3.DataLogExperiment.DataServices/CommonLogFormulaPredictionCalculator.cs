using System;
using System.Collections.Generic;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class CommonLogFormulaPredictionCalculator : FormulaPredictionCalculator
{
	public CommonLogFormulaPredictionCalculator(List<double> formulaArgs, double minClip, double maxClip)
		: base(3, formulaArgs, minClip, maxClip)
	{
	}

	public override double Calculate(double x)
	{
		return ClipValue(FormulaArgs[0] * Math.Log10(FormulaArgs[1] * x + FormulaArgs[2]));
	}
}
