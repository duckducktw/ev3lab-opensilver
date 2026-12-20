using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Target;

public class SymbolInfo
{
	public int Segment { get; set; }

	public int Offset { get; set; }

	public IDataType TargetDataType { get; set; }

	public string Comment { get; set; }

	public byte[] DefaultValue { get; set; }
}
