using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class ExponentialArgMinus1 : Primitive
{
	public ExponentialArgMinus1(Element parent, int id)
		: base(parent, id, "ExponentialArgMinus1")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 1);
		LogicException.Assert(OutputTerminals.Count() == 1);
		Terminal terminal = InputTerminals.First();
		Terminal terminal2 = OutputTerminals.First();
		if (terminal2.IsOutputWired)
		{
			MethodInfo method = typeof(System.Math).GetMethod("Exp", new Type[1] { typeof(double) });
			terminal.LoadOnStack(generator);
			generator.ConvertStackValue(terminal.GetStackType(), BuiltinDataType.Double);
			generator.EmitCall(method);
			generator.LoadConstantOnTheStack(1.0);
			generator.Emit(OpCodes.Sub);
			generator.ConvertStackValue(BuiltinDataType.Double, terminal2.GetStackType());
			terminal2.StoreFromStack(generator);
		}
		Compiled = true;
	}
}
