using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class DatalogMultiPlotCursor : DatalogGraphChild
{
	public const string RelativePositionPropertyName = "RelativePosition";

	private double _relativePosition;

	public double RelativePosition
	{
		get
		{
			return _relativePosition;
		}
		set
		{
			if (value != _relativePosition)
			{
				double relativePosition = _relativePosition;
				_relativePosition = value;
				TransactionRecruiter.EnlistPropertyItem(this, "RelativePosition", relativePosition, _relativePosition, (double d, TransactionItemCallbackReason _) =>
				{
					_relativePosition = d;
				}, TransactionHints.Semantic);
			}
		}
	}

	public DatalogMultiPlotCursor()
		: base(1.0, 0.4)
	{
		GraphChildType = DatalogGraphChildType.MultiPlotCursor;
		Title = Datalogging.PointAnalysisTitleText;
		_relativePosition = 0.5;
	}
}
