using System;
using System.Collections.Generic;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class DatalogRangeCursor : DatalogGraphChild
{
	public const string RelativeHorizontalRangePropertyName = "RelativeHorizontalRange";

	private Tuple<double, double> _relativeHorizontalRange;

	public Dictionary<string, DatalogCurveFit> CurveFits { get; set; }

	public Tuple<double, double> RelativeHorizontalRange
	{
		get
		{
			return _relativeHorizontalRange;
		}
		set
		{
			if (value.Item1 != _relativeHorizontalRange.Item1 || value.Item2 != _relativeHorizontalRange.Item2)
			{
				Tuple<double, double> relativeHorizontalRange = _relativeHorizontalRange;
				_relativeHorizontalRange = value;
				TransactionRecruiter.EnlistPropertyItem(this, "RelativeHorizontalRange", relativeHorizontalRange, _relativeHorizontalRange, (Tuple<double, double> d, TransactionItemCallbackReason _) =>
				{
					_relativeHorizontalRange = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public DatalogRangeCursor()
		: base(1.0, 0.4)
	{
		GraphChildType = DatalogGraphChildType.RangeCursor;
		Title = Datalogging.SectionAnalysisTitleText;
		CurveFits = new Dictionary<string, DatalogCurveFit>();
		_relativeHorizontalRange = new Tuple<double, double>(double.NaN, double.NaN);
	}

	public void InitializeRelativeHorizontalRange(double minimum, double maximum)
	{
		_relativeHorizontalRange = new Tuple<double, double>(minimum, maximum);
	}

	public void SetRelativeHorizontalRange(double minimum, double maximum)
	{
		RelativeHorizontalRange = new Tuple<double, double>(minimum, maximum);
		IsNew = false;
	}
}
