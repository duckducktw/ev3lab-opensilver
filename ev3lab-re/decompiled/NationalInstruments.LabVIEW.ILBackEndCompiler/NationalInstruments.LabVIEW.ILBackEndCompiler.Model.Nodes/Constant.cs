using System;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes;

public class Constant : Node
{
	internal IDataType Type { get; private set; }

	internal object Value { get; private set; }

	public Constant(Element parent, int id, IDataType type)
		: base(parent, id, "Constant")
	{
		type.VerifyArgumentIsNotNull("type");
		Type = type;
		Value = Default(type);
	}

	public Constant(Element parent, int id, IDataType type, object value)
		: base(parent, id, "Constant")
	{
		type.VerifyArgumentIsNotNull("type");
		Type = type;
		Value = value;
	}

	public static object Default(IDataType type)
	{
		type.VerifyArgumentIsNotNull("type");
		if (type.IsCompiled)
		{
			return type.CreateDefaultValue();
		}
		throw new ArgumentException("Unknown default for type " + type.FullName);
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(ReturnTerminal != null);
		LogicException.Assert(ReturnTerminal.OutputWire != null);
		if (ReturnTerminal.IsOutputWired)
		{
			generator.LoadConstantOnTheStack(Value, Type);
			ReturnTerminal.OutputWire.StoreFromStack(generator);
		}
		Compiled = true;
	}
}
