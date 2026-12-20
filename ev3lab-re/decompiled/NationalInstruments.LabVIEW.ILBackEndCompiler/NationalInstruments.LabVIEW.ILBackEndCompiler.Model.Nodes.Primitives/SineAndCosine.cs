using System;
using System.Linq;
using System.Reflection;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class SineAndCosine : Primitive
{
	public SineAndCosine(Element parent, int id)
		: base(parent, id, "SineAndCosine")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 1);
		LogicException.Assert(OutputTerminals.Count() == 2);
		Terminal terminal = InputTerminals.First();
		Terminal terminal2 = OutputTerminals.ElementAt(1);
		Terminal terminal3 = OutputTerminals.ElementAt(0);
		if (terminal2.IsOutputWired)
		{
			MethodInfo method = typeof(System.Math).GetMethod("Sin", new Type[1] { typeof(double) });
			terminal.LoadOnStack(generator);
			generator.ConvertStackValue(terminal.GetStackType(), BuiltinDataType.Double);
			generator.EmitCall(method);
			generator.ConvertStackValue(BuiltinDataType.Double, terminal2.GetStackType());
			terminal2.StoreFromStack(generator);
		}
		if (terminal3.IsOutputWired)
		{
			MethodInfo method2 = typeof(System.Math).GetMethod("Cos", new Type[1] { typeof(double) });
			terminal.LoadOnStack(generator);
			generator.ConvertStackValue(terminal.GetStackType(), BuiltinDataType.Double);
			generator.EmitCall(method2);
			generator.ConvertStackValue(BuiltinDataType.Double, terminal3.GetStackType());
			terminal3.StoreFromStack(generator);
		}
		Compiled = true;
	}
}
