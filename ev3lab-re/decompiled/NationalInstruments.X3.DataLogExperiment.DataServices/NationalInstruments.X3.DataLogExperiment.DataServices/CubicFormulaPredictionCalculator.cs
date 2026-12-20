using System;
using System.Collections.Generic;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class CubicFormulaPredictionCalculator : FormulaPredictionCalculator
{
	public CubicFormulaPredictionCalculator(List<double> formulaArgs, double minClip, double maxClip)
		: base(4, formulaArgs, minClip, maxClip)
	{
	}

	public override double Calculate(double x)
	{
		return ClipValue(FormulaArgs[0] * Math.Pow(x, 3.0) + FormulaArgs[1] * Math.Pow(x, 2.0) + FormulaArgs[2] * x + FormulaArgs[3]);
	}
}
