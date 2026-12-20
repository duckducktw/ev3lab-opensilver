using System;
using System.Linq;
using System.Reflection;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class PowerOf10 : Primitive
{
	public PowerOf10(Element parent, int id)
		: base(parent, id, "PowerOf10")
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
			MethodInfo method = typeof(System.Math).GetMethod("Pow", new Type[2]
			{
				typeof(double),
				typeof(double)
			});
			generator.LoadConstantOnTheStack(10.0);
			terminal.LoadOnStack(generator);
			generator.ConvertStackValue(terminal.GetStackType(), BuiltinDataType.Double);
			generator.EmitCall(method);
			generator.ConvertStackValue(BuiltinDataType.Double, terminal2.GetStackType());
			terminal2.StoreFromStack(generator);
		}
		Compiled = true;
	}
}
