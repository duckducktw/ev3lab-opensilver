using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class MatrixToArray : VINode
{
	public MatrixToArray()
	{
		Width = 28.0;
		Height = 14.0;
		Terminals.Add(new NodeTerminal(Direction.Input, BuiltinDataType.DoubleArray2D, "matrix", string.Empty, PrimitiveGeometries.Input1TerminalGeometry));
		Terminals.Add(new NodeTerminal(Direction.Output, BuiltinDataType.DoubleArray2D, "array", string.Empty, PrimitiveGeometries.Output1TerminalGeometry));
	}
}
