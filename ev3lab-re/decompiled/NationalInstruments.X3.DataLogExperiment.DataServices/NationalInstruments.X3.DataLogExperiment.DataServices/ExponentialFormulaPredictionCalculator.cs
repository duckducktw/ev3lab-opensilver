using System;
using System.Collections.Generic;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class ExponentialFormulaPredictionCalculator : FormulaPredictionCalculator
{
	public ExponentialFormulaPredictionCalculator(List<double> formulaArgs, double minClip, double maxClip)
		: base(2, formulaArgs, minClip, maxClip)
	{
	}

	public override double Calculate(double x)
	{
		return ClipValue(FormulaArgs[0] * Math.Pow(FormulaArgs[1], x));
	}
}
