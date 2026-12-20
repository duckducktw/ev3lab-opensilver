using System.Linq;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.Nodes.Primitives;

public class BooleanArrayToNumber : Primitive
{
	public BooleanArrayToNumber(Element parent, int id)
		: base(parent, id, "BooleanArrayToNumber")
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
		LocalBuilder local = generator.DeclareLocal(terminalType2.CompiledType);
		LocalBuilder local2 = generator.DeclareLocal(typeof(int));
		Label arg = generator.DefineLabel();
		Label arg2 = generator.DefineLabel();
		Label label = generator.DefineLabel();
		generator.Emit(OpCodes.Ldc_I4_0);
		generator.StoreLocal(local);
		generator.EmitArrayLength(InputTerminals.ElementAt(0), label);
		generator.StoreLocal(local2);
		generator.Emit(OpCodes.Br, arg2);
		generator.MarkLabel(arg);
		generator.LoadLocal(local2, isByReference: false);
		generator.Emit(OpCodes.Ldc_I4_1);
		generator.Emit(OpCodes.Sub);
		generator.StoreLocal(local2);
		InputTerminals.ElementAt(0).LoadOnStack(generator);
		generator.LoadLocal(local2, isByReference: false);
		generator.Emit(OpCodes.Ldelem, terminalType.GetElementType().CompiledType);
		generator.LoadLocal(local, isByReference: false);
		generator.Emit(OpCodes.Ldc_I4_1);
		generator.Emit(OpCodes.Shl);
		generator.Emit(OpCodes.Or);
		generator.StoreLocal(local);
		generator.MarkLabel(arg2);
		generator.LoadLocal(local2, isByReference: false);
		generator.Emit(OpCodes.Ldc_I4_0);
		generator.EmitTypedOp(OpCodes.Bgt, arg, BuiltinDataType.Int32);
		generator.MarkLabel(label);
		generator.LoadLocal(local, isByReference: false);
		OutputTerminals.ElementAt(0).OutputWire.StoreFromStack(generator);
		Compiled = true;
	}
}
