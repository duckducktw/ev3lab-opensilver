using System;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class IsGreater : ComparisonPrimitive
{
	public IsGreater(Element parent, int id)
		: base(parent, id, "IsGreater", compareAggregates: true)
	{
	}

	internal override IStackObject EmitCompareScalar(ILGeneratorWrapper generator, IStackObject firstInput, IStackObject secondInput, IStackObject output, bool needNotEqual)
	{
		LocalStackObject localStackObject = null;
		IDataType stackType = firstInput.GetStackType();
		if (stackType.IsPrimitive)
		{
			if (needNotEqual)
			{
				throw new NotImplementedException("Not Equal check skipped on primitive types");
			}
			firstInput.LoadOnStack(generator);
			generator.EnforceRangeIfFloatingPoint(stackType);
			secondInput.LoadOnStack(generator);
			generator.EnforceRangeIfFloatingPoint(stackType);
			generator.EmitTypedOp(OpCodes.Cgt, stackType);
		}
		else
		{
			localStackObject = generator.EmitCompare(firstInput, secondInput);
			localStackObject.LoadOnStack(generator);
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.EmitTypedOp(OpCodes.Cgt, BuiltinDataType.Int32);
		}
		output.StoreFromStack(generator);
		return localStackObject;
	}
}
