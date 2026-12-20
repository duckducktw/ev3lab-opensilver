using System;
using System.Linq;
using System.Reflection;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class RoundTowardPlusInfinity : Primitive
{
	public RoundTowardPlusInfinity(Element parent, int id)
		: base(parent, id, "RoundTowardPlusInfinity")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 1);
		LogicException.Assert(OutputTerminals.Count() == 1);
		LogicException.Assert(ReturnTerminal != null);
		Terminal terminal = InputTerminals.ElementAt(0);
		IDataType terminalType = terminal.TerminalType;
		if (terminalType.IsFloatingPoint())
		{
			MethodInfo method = typeof(System.Math).GetMethod("Ceiling", new Type[1] { typeof(double) });
			terminal.LoadOnStack(generator);
			generator.ConvertStackValue(terminalType, BuiltinDataType.Double);
			generator.EmitCall(method);
			generator.ConvertStackValue(BuiltinDataType.Double, terminalType);
			ReturnTerminal.OutputWire.StoreFromStack(generator);
		}
		else
		{
			terminal.LoadOnStack(generator);
			ReturnTerminal.OutputWire.StoreFromStack(generator);
		}
		Compiled = true;
	}
}
