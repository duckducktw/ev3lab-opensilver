using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class CaseSelectorRange
{
	private DataRange _dataRange;

	private int _diagramIndex;

	public DataRange Range
	{
		get
		{
			return _dataRange;
		}
		private set
		{
			value.VerifyArgumentIsNotNull("value");
			_dataRange = value;
		}
	}

	public int DiagramIndex
	{
		get
		{
			return _diagramIndex;
		}
		private set
		{
			value.Verify(value >= 0, ExceptionGenerator.ArgumentOutOfRange, "value");
			_diagramIndex = value;
		}
	}

	internal CaseSelectorRange(DataRange dataRange, int diagramIndex)
	{
		Range = dataRange;
		DiagramIndex = diagramIndex;
	}
}
