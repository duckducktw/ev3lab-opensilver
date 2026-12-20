using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public class WireDescriptionOperation
{
	private WireDescriptionOpcode _code;

	private double _x;

	private double _y;

	private string _wireableId;

	private string _terminalId;

	private int _branchIndex;

	public WireDescriptionOpcode Code => _code;

	public double RelativeX => _x;

	public double RelativeY => _y;

	public double AbsoluteX => _x;

	public double AbsoluteY => _y;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	public string WireableId => _wireableId;

	public string TerminalId
	{
		get
		{
			return _terminalId;
		}
		set
		{
			_terminalId = value;
		}
	}

	public int Branch => _branchIndex;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "y", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	public WireDescriptionOperation(WireDescriptionOpcode code, double x, double y)
	{
		_code = code;
		_x = x;
		_y = y;
	}

	public WireDescriptionOperation(WireDescriptionOpcode op, double value)
	{
		_code = op;
		if (op == WireDescriptionOpcode.RelativeHorizontalMove || _code == WireDescriptionOpcode.AbsoluteHorizontalMove)
		{
			_x = value;
		}
		else
		{
			_y = value;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "wireable", Justification = "TODO")]
	public WireDescriptionOperation(string wireableId, string terminalIdOrIndex)
	{
		_code = WireDescriptionOpcode.Terminate;
		_wireableId = wireableId;
		_terminalId = terminalIdOrIndex;
	}

	public WireDescriptionOperation(int branch)
	{
		_code = WireDescriptionOpcode.Branch;
		_branchIndex = branch;
	}
}
