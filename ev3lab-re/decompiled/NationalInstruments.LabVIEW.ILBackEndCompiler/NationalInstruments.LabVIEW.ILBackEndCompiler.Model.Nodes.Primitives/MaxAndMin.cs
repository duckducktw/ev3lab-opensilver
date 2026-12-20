using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class MaxAndMin : Primitive
{
	private delegate void CodeEmitter(IStackObject minInput, IStackObject maxInput);

	private bool _compareAggregates;

	private bool _compareIgnoreNaN;

	public MaxAndMin(Element parent, int id, bool compareAggregates)
		: base(parent, id, "MaxAndMin")
	{
		_compareAggregates = compareAggregates;
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 2);
		LogicException.Assert(OutputTerminals.Count() == 2);
		Terminal terminal = InputTerminals.ElementAt(0);
		Terminal terminal2 = InputTerminals.ElementAt(1);
		Terminal maxOutput = OutputTerminals.ElementAt(0);
		Terminal minOutput = OutputTerminals.ElementAt(1);
		if (AnyOutputWired())
		{
			if (terminal.TerminalType.IsArray || terminal2.TerminalType.IsArray)
			{
				MinMaxArrays(generator, terminal, terminal2, maxOutput, minOutput);
			}
			else
			{
				CodeEmitter emitOutput = (IStackObject maxInput, IStackObject minInput) =>
				{
					if (maxOutput.IsOutputWired)
					{
						maxInput.LoadOnStack(generator);
						maxOutput.StoreFromStack(generator);
					}
					if (minOutput.IsOutputWired)
					{
						minInput.LoadOnStack(generator);
						minOutput.StoreFromStack(generator);
					}
				};
				CompareElement(generator, terminal, terminal2, emitOutput, safeToUseShortBranches: true);
			}
		}
		Compiled = true;
	}

	private void CompareElement(ILGeneratorWrapper generator, IStackObject firstInput, IStackObject secondInput, CodeEmitter emitOutput, bool safeToUseShortBranches)
	{
		Label arg = generator.DefineLabel();
		Label arg2 = generator.DefineLabel();
		if (firstInput.GetStackType().IsPrimitive)
		{
			if (firstInput.GetStackType().IsFloatingPoint())
			{
				_compareIgnoreNaN = _compareAggregates;
				MethodInfo method = firstInput.GetStackType().CompiledType.GetMethod("IsNaN");
				Label arg3 = generator.DefineLabel();
				Label arg4 = generator.DefineLabel();
				firstInput.LoadOnStack(generator);
				generator.EmitCall(method);
				generator.Emit(safeToUseShortBranches ? OpCodes.Brfalse_S : OpCodes.Brfalse, arg3);
				emitOutput(_compareIgnoreNaN ? firstInput : secondInput, secondInput);
				generator.Emit(safeToUseShortBranches ? OpCodes.Br_S : OpCodes.Br, arg2);
				generator.MarkLabel(arg3);
				secondInput.LoadOnStack(generator);
				generator.EmitCall(method);
				generator.Emit(safeToUseShortBranches ? OpCodes.Brfalse_S : OpCodes.Brfalse, arg4);
				emitOutput(firstInput, _compareIgnoreNaN ? secondInput : firstInput);
				generator.Emit(safeToUseShortBranches ? OpCodes.Br_S : OpCodes.Br, arg2);
				generator.MarkLabel(arg4);
			}
			firstInput.LoadOnStack(generator);
			secondInput.LoadOnStack(generator);
			generator.EmitTypedOp(safeToUseShortBranches ? OpCodes.Blt_S : OpCodes.Blt, arg, firstInput.GetStackType());
		}
		else
		{
			LocalStackObject localStackObject = generator.EmitCompare(firstInput, secondInput);
			localStackObject.LoadOnStack(generator);
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.EmitTypedOp(safeToUseShortBranches ? OpCodes.Blt_S : OpCodes.Blt, arg, BuiltinDataType.Int32);
		}
		emitOutput(firstInput, secondInput);
		generator.Emit(safeToUseShortBranches ? OpCodes.Br_S : OpCodes.Br, arg2);
		generator.MarkLabel(arg);
		emitOutput(secondInput, firstInput);
		generator.MarkLabel(arg2);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void CompareAggregateElement(ILGeneratorWrapper generator, IStackObject firstInput, IStackObject secondInput, Label firstIsMinLabel)
	{
		if (firstInput.GetStackType().IsPrimitive)
		{
			firstInput.LoadOnStack(generator);
			secondInput.LoadOnStack(generator);
			generator.EmitTypedOp(OpCodes.Blt, firstIsMinLabel, firstInput.GetStackType());
		}
		else
		{
			LocalStackObject localStackObject = generator.EmitCompare(firstInput, secondInput);
			localStackObject.LoadOnStack(generator);
			generator.Emit(OpCodes.Ldc_I4_0);
			generator.EmitTypedOp(OpCodes.Blt, firstIsMinLabel, BuiltinDataType.Int32);
		}
	}

	private void CompareAggregates(ILGeneratorWrapper generator, IStackObject firstInput, IStackObject secondInput, Label firstIsMinLabel, Label secondIsMinLabel)
	{
		if (firstInput.GetStackType().IsFloatingPoint())
		{
			MethodInfo method = firstInput.GetStackType().CompiledType.GetMethod("IsNaN");
			firstInput.LoadOnStack(generator);
			generator.EmitCall(method);
			generator.Emit(OpCodes.Brtrue, secondIsMinLabel);
			secondInput.LoadOnStack(generator);
			generator.EmitCall(method);
			generator.Emit(OpCodes.Brtrue, secondIsMinLabel);
		}
		CompareAggregateElement(generator, firstInput, secondInput, firstIsMinLabel);
		CompareAggregateElement(generator, secondInput, firstInput, secondIsMinLabel);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private void MinMaxArrays(ILGeneratorWrapper generator, Terminal firstInput, Terminal secondInput, Terminal maxOutput, Terminal minOutput)
	{
		Label arg = generator.DefineLabel();
		Label arg2 = generator.DefineLabel();
		Label arg3 = generator.DefineLabel();
		bool isArray = firstInput.TerminalType.IsArray;
		bool isArray2 = secondInput.TerminalType.IsArray;
		IDataType dataType = (isArray ? firstInput.GetStackType() : secondInput.GetStackType());
		IDataType elementType = dataType.GetElementType();
		int arrayRank = dataType.GetArrayRank();
		if (isArray)
		{
			firstInput.LoadOnStack(generator);
			generator.Emit(OpCodes.Brfalse, arg2);
		}
		if (isArray2)
		{
			secondInput.LoadOnStack(generator);
			generator.Emit(OpCodes.Brfalse, arg3);
		}
		MethodInfo method = typeof(System.Math).GetMethod("Min", new Type[2]
		{
			typeof(int),
			typeof(int)
		});
		LocalStackObject[] array = new LocalStackObject[arrayRank];
		LocalStackObject[] firstDimLengths = new LocalStackObject[arrayRank];
		LocalStackObject[] secondDimLengths = new LocalStackObject[arrayRank];
		for (int i = 0; i < arrayRank; i++)
		{
			array[i] = new LocalStackObject(BuiltinDataType.Int32);
			firstDimLengths[i] = new LocalStackObject(BuiltinDataType.Int32);
			secondDimLengths[i] = new LocalStackObject(BuiltinDataType.Int32);
			if (isArray)
			{
				generator.EmitGetLength(firstInput, i, checkForNull: false);
				if (_compareAggregates)
				{
					firstDimLengths[i].StoreFromStack(generator);
					firstDimLengths[i].LoadOnStack(generator);
				}
			}
			if (isArray2)
			{
				generator.EmitGetLength(secondInput, i, checkForNull: false);
				if (_compareAggregates)
				{
					secondDimLengths[i].StoreFromStack(generator);
					secondDimLengths[i].LoadOnStack(generator);
				}
			}
			if (isArray && isArray2)
			{
				generator.EmitCall(method);
			}
			array[i].StoreFromStack(generator);
		}
		if (!_compareAggregates)
		{
			if (maxOutput.IsOutputWired)
			{
				generator.EmitAllocateArray(maxOutput, array);
			}
			if (minOutput.IsOutputWired)
			{
				generator.EmitAllocateArray(minOutput, array);
			}
		}
		Label firstAggregateInputIsMinimum = generator.DefineLabel();
		Label secondAggregateInputIsMinimum = generator.DefineLabel();
		generator.EmitArrayLoopBegin(dataType, out var loopBeginLabels, out var loopEndLabels, out var loopCounts);
		IStackObject stackObject;
		if (isArray)
		{
			stackObject = new LocalStackObject(elementType);
			EmitArrayLoadAndIndex(generator, firstInput, loopCounts);
			stackObject.StoreFromStack(generator);
		}
		else
		{
			stackObject = firstInput;
		}
		IStackObject stackObject2;
		if (isArray2)
		{
			stackObject2 = new LocalStackObject(elementType);
			EmitArrayLoadAndIndex(generator, secondInput, loopCounts);
			stackObject2.StoreFromStack(generator);
		}
		else
		{
			stackObject2 = secondInput;
		}
		if (_compareAggregates)
		{
			CompareAggregates(generator, stackObject, stackObject2, firstAggregateInputIsMinimum, secondAggregateInputIsMinimum);
		}
		else
		{
			CodeEmitter emitOutput = (IStackObject maxInput, IStackObject minInput) =>
			{
				if (maxOutput.IsOutputWired)
				{
					EmitArrayLoadAndStore(generator, maxOutput, loopCounts, maxInput);
				}
				if (minOutput.IsOutputWired)
				{
					EmitArrayLoadAndStore(generator, minOutput, loopCounts, minInput);
				}
			};
			CompareElement(generator, stackObject, stackObject2, emitOutput, safeToUseShortBranches: false);
		}
		generator.EmitArrayLoopEnd(dataType, array, loopBeginLabels, loopEndLabels, loopCounts, (int rank) =>
		{
			if (_compareAggregates)
			{
				CompareAggregates(generator, firstDimLengths[rank], secondDimLengths[rank], firstAggregateInputIsMinimum, secondAggregateInputIsMinimum);
			}
		});
		if (_compareAggregates)
		{
			generator.MarkLabel(secondAggregateInputIsMinimum);
			if (maxOutput.IsOutputWired)
			{
				generator.EmitArrayClone(firstInput);
				maxOutput.StoreFromStack(generator);
			}
			if (minOutput.IsOutputWired)
			{
				generator.EmitArrayClone(secondInput);
				minOutput.StoreFromStack(generator);
			}
			generator.Emit(OpCodes.Br, arg);
			generator.MarkLabel(firstAggregateInputIsMinimum);
			if (maxOutput.IsOutputWired)
			{
				generator.EmitArrayClone(secondInput);
				maxOutput.StoreFromStack(generator);
			}
			if (minOutput.IsOutputWired)
			{
				generator.EmitArrayClone(firstInput);
				minOutput.StoreFromStack(generator);
			}
		}
		generator.Emit(OpCodes.Br, arg);
		generator.MarkLabel(arg2);
		if (_compareAggregates)
		{
			if (maxOutput.IsOutputWired)
			{
				Label arg4 = generator.DefineLabel();
				secondInput.LoadOnStack(generator);
				generator.Emit(OpCodes.Brfalse, arg4);
				generator.EmitArrayClone(secondInput);
				maxOutput.StoreFromStack(generator);
				generator.MarkLabel(arg4);
			}
			if (minOutput.IsOutputWired)
			{
				generator.Emit(OpCodes.Ldnull);
				minOutput.StoreFromStack(generator);
			}
			generator.Emit(OpCodes.Br_S, arg);
		}
		generator.MarkLabel(arg3);
		if (_compareAggregates)
		{
			if (maxOutput.IsOutputWired)
			{
				generator.EmitArrayClone(firstInput);
				maxOutput.StoreFromStack(generator);
			}
			if (minOutput.IsOutputWired)
			{
				generator.Emit(OpCodes.Ldnull);
				minOutput.StoreFromStack(generator);
			}
		}
		else
		{
			if (maxOutput.IsOutputWired)
			{
				generator.Emit(OpCodes.Ldnull);
				maxOutput.StoreFromStack(generator);
			}
			if (minOutput.IsOutputWired)
			{
				generator.Emit(OpCodes.Ldnull);
				minOutput.StoreFromStack(generator);
			}
		}
		generator.MarkLabel(arg);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void LoadArrayAndIndices(ILGeneratorWrapper generator, IStackObject array, IStackObject[] indices)
	{
		array.LoadOnStack(generator);
		foreach (IStackObject stackObject in indices)
		{
			stackObject.LoadOnStack(generator);
		}
	}

	private void EmitArrayLoadAndIndex(ILGeneratorWrapper generator, IStackObject array, IStackObject[] indices)
	{
		LoadArrayAndIndices(generator, array, indices);
		generator.EmitArrayIndex(array.GetStackType());
	}

	private void EmitArrayLoadAndStore(ILGeneratorWrapper generator, IStackObject array, IStackObject[] indices, IStackObject element)
	{
		LoadArrayAndIndices(generator, array, indices);
		element.LoadOnStack(generator);
		generator.EmitArrayStore(array.GetStackType());
	}
}
