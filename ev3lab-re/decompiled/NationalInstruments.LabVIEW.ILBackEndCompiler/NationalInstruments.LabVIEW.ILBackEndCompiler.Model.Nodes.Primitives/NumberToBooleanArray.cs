using System.Linq;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class NumberToBooleanArray : Primitive
{
	public NumberToBooleanArray(Element parent, int id)
		: base(parent, id, "NumberToBooleanArray")
	{
	}

	internal override void Compile(ILGeneratorWrapper generator)
	{
		generator.VerifyArgumentIsNotNull("generator");
		LogicException.Assert(InputTerminals.Count() == 1);
		LogicException.Assert(OutputTerminals.Count() == 1);
		LogicException.Assert(ReturnTerminal != null);
		IDataType terminalType = InputTerminals.First().TerminalType;
		IDataType terminalType2 = OutputTerminals.First().TerminalType;
		LocalBuilder local = generator.DeclareLocal(terminalType.CompiledType);
		LocalBuilder local2 = generator.DeclareLocal(terminalType2.CompiledType);
		LocalBuilder local3 = generator.DeclareLocal(typeof(int));
		Label arg = generator.DefineLabel();
		Label arg2 = generator.DefineLabel();
		generator.Emit(OpCodes.Ldc_I4, terminalType.SizeOfNumericType() * 8);
		generator.Emit(OpCodes.Newarr, terminalType2.GetElementType().CompiledType);
		generator.StoreLocal(local2);
		InputTerminals.First().LoadOnStack(generator);
		generator.StoreLocal(local);
		generator.Emit(OpCodes.Ldc_I4_0);
		generator.StoreLocal(local3);
		generator.MarkLabel(arg);
		generator.LoadLocal(local2, isByReference: false);
		generator.LoadLocal(local3, isByReference: false);
		generator.LoadLocal(local, isByReference: false);
		generator.Emit(OpCodes.Ldc_I4_1);
		generator.Emit(OpCodes.And);
		generator.Emit(OpCodes.Stelem, terminalType2.GetElementType().CompiledType);
		generator.LoadLocal(local, isByReference: false);
		generator.Emit(OpCodes.Ldc_I4_1);
		generator.Emit(OpCodes.Shr_Un);
		generator.StoreLocal(local);
		generator.LoadLocal(local3, isByReference: false);
		generator.Emit(OpCodes.Ldc_I4_1);
		generator.Emit(OpCodes.Add);
		generator.StoreLocal(local3);
		generator.MarkLabel(arg2);
		generator.LoadLocal(local3, isByReference: false);
		generator.Emit(OpCodes.Ldc_I4, terminalType.SizeOfNumericType() * 8);
		generator.EmitTypedOp(OpCodes.Blt, arg, BuiltinDataType.Int32);
		generator.LoadLocal(local2, isByReference: false);
		OutputTerminals.First().StoreFromStack(generator);
		Compiled = true;
	}
}
