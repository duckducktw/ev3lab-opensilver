using System;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class MethodCallParameterSignature
{
	public string Name { get; internal set; }

	public string Description { get; internal set; }

	public Type DataType { get; internal set; }

	public Direction Direction { get; internal set; }

	public TerminalUsage Usage { get; internal set; }

	public MethodCallParameterSignature(string name, string description, Type dataType, Direction direction, TerminalUsage usage)
	{
		Name = name;
		Description = description;
		DataType = dataType;
		Direction = direction;
		Usage = usage;
	}
}
