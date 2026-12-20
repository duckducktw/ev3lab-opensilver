using System;
using System.Linq;
using System.Reflection;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class LogarithmBaseX : Primitive
{
	public LogarithmBaseX(Element parent, int id)
		: base(parent, id, "LogarithmBaseX")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 2);
		LogicException.Assert(OutputTerminals.Count() == 1);
		Terminal terminal = InputTerminals.Last();
		Terminal terminal2 = InputTerminals.First();
		Terminal terminal3 = OutputTerminals.First();
		if (terminal3.IsOutputWired)
		{
			MethodInfo method = typeof(System.Math).GetMethod("Log", new Type[2]
			{
				typeof(double),
				typeof(double)
			});
			terminal2.LoadOnStack(generator);
			generator.ConvertStackValue(terminal2.GetStackType(), BuiltinDataType.Double);
			terminal.LoadOnStack(generator);
			generator.ConvertStackValue(terminal.GetStackType(), BuiltinDataType.Double);
			generator.EmitCall(method);
			generator.ConvertStackValue(BuiltinDataType.Double, terminal3.GetStackType());
			terminal3.StoreFromStack(generator);
		}
		Compiled = true;
	}
}
