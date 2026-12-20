using System.Reflection.Emit;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class IsNotEqual : ComparisonPrimitive
{
	public IsNotEqual(Element parent, int id)
		: base(parent, id, "IsNotEqual", compareAggregates: true)
	{
	}

	internal override IStackObject EmitCompareScalar(ILGeneratorWrapper generator, IStackObject firstInput, IStackObject secondInput, IStackObject output, bool needNotEqual)
	{
		IStackObject result = null;
		IsEqual.EmitIsEqual(generator, firstInput, secondInput);
		generator.Emit(OpCodes.Ldc_I4_0);
		generator.Emit(OpCodes.Ceq);
		output.StoreFromStack(generator);
		if (needNotEqual)
		{
			result = output;
		}
		return result;
	}
}
