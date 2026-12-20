using System;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public abstract class ComparisonPrimitive : Primitive
{
	private bool _compareAggregates;

	protected ComparisonPrimitive(Element parent, int id, string name, bool compareAggregates)
		: base(parent, id, name)
	{
		_compareAggregates = compareAggregates;
	}

	internal sealed override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 2);
		LogicException.Assert(OutputTerminals.Count() == 1);
		Terminal terminal = InputTerminals.ElementAt(0);
		Terminal terminal2 = InputTerminals.ElementAt(1);
		bool isArray = terminal.TerminalType.IsArray;
		bool isArray2 = terminal2.TerminalType.IsArray;
		Terminal terminal3 = OutputTerminals.First();
		if (terminal3.IsOutputWired)
		{
			if (isArray || isArray2)
			{
				Label arg = generator.DefineLabel();
				Label arg2 = generator.DefineLabel();
				LocalStackObject localStackObject = new LocalStackObject(BuiltinDataType.Int32);
				LocalStackObject localStackObject2 = new LocalStackObject(BuiltinDataType.Int32);
				int num = 0;
				IDataType dataType = null;
				if (isArray)
				{
					dataType = terminal.GetStackType();
					InitializeArrayLength(generator, terminal, localStackObject);
				}
				if (isArray2)
				{
					dataType = terminal2.GetStackType();
					InitializeArrayLength(generator, terminal2, localStackObject2);
				}
				num = dataType.GetArrayRank();
				if (isArray)
				{
					localStackObject.LoadOnStack(generator);
					generator.Emit(OpCodes.Brfalse, arg2);
				}
				if (isArray2)
				{
					localStackObject2.LoadOnStack(generator);
					generator.Emit(OpCodes.Brfalse, arg2);
				}
				MethodInfo method = typeof(System.Math).GetMethod("Min", new Type[2]
				{
					typeof(int),
					typeof(int)
				});
				LocalStackObject[] array = new LocalStackObject[num];
				for (int i = 0; i < num; i++)
				{
					array[i] = new LocalStackObject(BuiltinDataType.Int32);
					if (isArray)
					{
						generator.EmitGetLength(terminal, i, checkForNull: false);
					}
					if (isArray2)
					{
						generator.EmitGetLength(terminal2, i, checkForNull: false);
					}
					if (isArray && isArray2)
					{
						generator.EmitCall(method);
					}
					array[i].StoreFromStack(generator);
				}
				if (!_compareAggregates)
				{
					generator.EmitAllocateArray(terminal3, array);
				}
				generator.EmitArrayLoopBegin(dataType, out var loopBeginLabels, out var loopEndLabels, out var loopCounts);
				IStackObject stackObject;
				if (isArray)
				{
					stackObject = new LocalStackObject(terminal.TerminalType.GetElementType());
					generator.EmitArrayLoadAndIndex(terminal, loopCounts);
					stackObject.StoreFromStack(generator);
				}
				else
				{
					stackObject = terminal;
				}
				IStackObject stackObject2;
				if (isArray2)
				{
					stackObject2 = new LocalStackObject(terminal2.TerminalType.GetElementType());
					generator.EmitArrayLoadAndIndex(terminal2, loopCounts);
					stackObject2.StoreFromStack(generator);
				}
				else
				{
					stackObject2 = terminal2;
				}
				if (!_compareAggregates)
				{
					throw new NotImplementedException("Comparing elements not implemented.");
				}
				IStackObject stackObject3 = EmitCompareScalar(generator, stackObject, stackObject2, terminal3, !stackObject.GetStackType().IsPrimitive);
				if (stackObject.GetStackType().IsPrimitive)
				{
					stackObject.LoadOnStack(generator);
					stackObject2.LoadOnStack(generator);
					generator.Emit(OpCodes.Bne_Un, arg);
				}
				else
				{
					stackObject3.LoadOnStack(generator);
					generator.Emit(OpCodes.Brtrue, arg);
				}
				generator.EmitArrayLoopEnd(dataType, array, loopBeginLabels, loopEndLabels, loopCounts);
				if (_compareAggregates)
				{
					EmitCompareScalar(generator, localStackObject, localStackObject2, terminal3, needNotEqual: false);
				}
				generator.Emit(OpCodes.Br, arg);
				generator.MarkLabel(arg2);
				if (_compareAggregates)
				{
					EmitCompareScalar(generator, localStackObject, localStackObject2, terminal3, needNotEqual: false);
				}
				else
				{
					generator.Emit(OpCodes.Ldnull);
					terminal3.StoreFromStack(generator);
				}
				generator.MarkLabel(arg);
			}
			else
			{
				EmitCompareScalar(generator, terminal, terminal2, terminal3, needNotEqual: false);
			}
		}
		Compiled = true;
	}

	private static void InitializeArrayLength(ILGeneratorWrapper ilGenerator, IStackObject arrayInput, IStackObject arrayLength)
	{
		Label label = ilGenerator.DefineLabel();
		ilGenerator.Emit(OpCodes.Ldc_I4_0);
		arrayLength.StoreFromStack(ilGenerator);
		ilGenerator.EmitArrayLength(arrayInput, label);
		arrayLength.StoreFromStack(ilGenerator);
		ilGenerator.MarkLabel(label);
	}

	internal abstract IStackObject EmitCompareScalar(ILGeneratorWrapper generator, IStackObject firstInput, IStackObject secondInput, IStackObject output, bool needNotEqual);
}
