using System.Collections.Generic;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class InverseFormulaPredictionCalculator : FormulaPredictionCalculator
{
	public InverseFormulaPredictionCalculator(List<double> formulaArgs, double minClip, double maxClip)
		: base(2, formulaArgs, minClip, maxClip)
	{
	}

	public override double Calculate(double x)
	{
		return ClipValue(FormulaArgs[0] / x + FormulaArgs[1]);
	}
}
