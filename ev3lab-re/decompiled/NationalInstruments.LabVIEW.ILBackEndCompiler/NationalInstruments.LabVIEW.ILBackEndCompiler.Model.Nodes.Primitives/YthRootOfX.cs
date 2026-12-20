using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Yth", Justification = "TODO")]
public class YthRootOfX : Primitive
{
	public YthRootOfX(Element parent, int id)
		: base(parent, id, "YthRootOfX")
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
			MethodInfo method = typeof(System.Math).GetMethod("Pow", new Type[2]
			{
				typeof(double),
				typeof(double)
			});
			terminal.LoadOnStack(generator);
			generator.ConvertStackValue(terminal.GetStackType(), BuiltinDataType.Double);
			generator.LoadConstantOnTheStack(1.0);
			terminal2.LoadOnStack(generator);
			generator.ConvertStackValue(terminal2.GetStackType(), BuiltinDataType.Double);
			generator.EmitTypedOp(OpCodes.Div, BuiltinDataType.Double);
			generator.EmitCall(method);
			generator.ConvertStackValue(BuiltinDataType.Double, terminal3.GetStackType());
			terminal3.StoreFromStack(generator);
		}
		Compiled = true;
	}
}
