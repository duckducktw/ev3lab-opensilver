using System.Collections.Generic;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public abstract class FormulaPredictionCalculator
{
	private int _numberOfParameters;

	private double _minClip;

	private double _maxClip;

	internal List<double> FormulaArgs;

	public bool IsConfigured { get; set; }

	public FormulaPredictionCalculator(int numberOfParameters, List<double> formulaArgs, double minClip, double maxClip)
	{
		_numberOfParameters = numberOfParameters;
		FormulaArgs = formulaArgs;
		_minClip = minClip;
		_maxClip = maxClip;
		IsConfigured = FormulaArgs.Count >= _numberOfParameters;
	}

	public abstract double Calculate(double x);

	internal double ClipValue(double y)
	{
		if (y < _minClip)
		{
			return _minClip;
		}
		if (y > _maxClip)
		{
			return _maxClip;
		}
		return y;
	}
}
