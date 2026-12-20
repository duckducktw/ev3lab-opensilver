using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection.Emit;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class InRangeAndCoerce : Primitive
{
	private bool _compareAggregates;

	private bool _includeHigh;

	private bool _includeLow;

	public InRangeAndCoerce(Element parent, int id, bool compareAggregates, bool includeHigh, bool includeLow)
		: base(parent, id, "InRangeAndCoerce")
	{
		_compareAggregates = compareAggregates;
		_includeHigh = includeHigh;
		_includeLow = includeLow;
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "InRangeAndCoerce", Justification = "TODO")]
	internal override void Compile(ILGeneratorWrapper generator)
	{
		if (_compareAggregates)
		{
			throw new NotImplementedException("InRangeAndCoerce compare aggregates mode not implemented.");
		}
		LogicException.Assert(InputTerminals.Count() == 3);
		LogicException.Assert(OutputTerminals.Count() == 2);
		Terminal terminal = InputTerminals.ElementAt(0);
		Terminal terminal2 = InputTerminals.ElementAt(1);
		Terminal terminal3 = InputTerminals.ElementAt(2);
		Terminal terminal4 = OutputTerminals.ElementAt(0);
		Terminal terminal5 = OutputTerminals.ElementAt(1);
		if (!terminal5.IsOutputWired)
		{
			terminal5 = null;
		}
		if (!terminal4.IsOutputWired)
		{
			terminal4 = null;
		}
		if (terminal5 != null || terminal4 != null)
		{
			Label arg = generator.DefineLabel();
			Label arg2 = generator.DefineLabel();
			IStackObject stackObject = new LocalStackObject(terminal3.GetStackType());
			IStackObject stackObject2 = new LocalStackObject(terminal.GetStackType());
			terminal3.LoadOnStack(generator);
			terminal.LoadOnStack(generator);
			generator.EmitTypedOp(OpCodes.Bgt_S, arg, terminal2.GetStackType());
			generator.Emit(OpCodes.Ldc_I4_1);
			terminal.LoadOnStack(generator);
			terminal3.LoadOnStack(generator);
			generator.Emit(OpCodes.Br_S, arg2);
			generator.MarkLabel(arg);
			generator.Emit(OpCodes.Ldc_I4_0);
			terminal3.LoadOnStack(generator);
			terminal.LoadOnStack(generator);
			generator.MarkLabel(arg2);
			stackObject.StoreFromStack(generator);
			stackObject2.StoreFromStack(generator);
			if (_compareAggregates && terminal4 != null)
			{
				terminal2.LoadOnStack(generator);
				terminal4.StoreFromStack(generator);
				terminal4 = null;
			}
			TestInRange(generator, terminal2, stackObject, stackObject2, terminal5, terminal4);
		}
		Compiled = true;
	}

	internal void TestInRange(ILGeneratorWrapper generator, IStackObject inputX, IStackObject lowerLimit, IStackObject upperLimit, IStackObject inRange, IStackObject coercedX)
	{
		Label arg = generator.DefineLabel();
		lowerLimit.LoadOnStack(generator);
		inputX.LoadOnStack(generator);
		generator.EmitTypedOp(_includeLow ? OpCodes.Bgt_S : OpCodes.Bge_S, arg, inputX.GetStackType());
		Label arg2 = generator.DefineLabel();
		upperLimit.LoadOnStack(generator);
		inputX.LoadOnStack(generator);
		generator.EmitTypedOp(_includeHigh ? OpCodes.Blt_S : OpCodes.Ble_S, arg2, inputX.GetStackType());
		Label arg3 = generator.DefineLabel();
		if (coercedX != null)
		{
			inputX.LoadOnStack(generator);
			coercedX.StoreFromStack(generator);
		}
		generator.Emit(OpCodes.Br_S, arg3);
		generator.MarkLabel(arg);
		if (inRange != null)
		{
			generator.Emit(OpCodes.Pop);
			generator.Emit(OpCodes.Ldc_I4_0);
		}
		if (coercedX != null)
		{
			lowerLimit.LoadOnStack(generator);
			coercedX.StoreFromStack(generator);
		}
		generator.Emit(OpCodes.Br_S, arg3);
		generator.MarkLabel(arg2);
		if (inRange != null)
		{
			generator.Emit(OpCodes.Pop);
			generator.Emit(OpCodes.Ldc_I4_0);
		}
		if (coercedX != null)
		{
			upperLimit.LoadOnStack(generator);
			coercedX.StoreFromStack(generator);
		}
		generator.MarkLabel(arg3);
		inRange?.StoreFromStack(generator);
	}
}
