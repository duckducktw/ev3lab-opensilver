using System;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class IsLess : ComparisonPrimitive
{
	public IsLess(Element parent, int id)
		: base(parent, id, "IsLess", compareAggregates: true)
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
			generator.EmitTypedOp(OpCodes.Clt, stackType);
		}
		else
		{
			localStackObject = generator.EmitCompare(firstInput, secondInput);
			localStackObject.LoadOnStack(generator);
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.EmitTypedOp(OpCodes.Clt, BuiltinDataType.Int32);
		}
		output.StoreFromStack(generator);
		return localStackObject;
	}
}
