using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.LabVIEW.ExecutionFramework;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.DataItemStorage;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class BufferedDataItemStorage : IDataItemStorage
{
	private int BufferSize { get; set; }

	private int TerminalRank { get; set; }

	public Type FieldType { get; private set; }

	public Type PropertyType { get; private set; }

	public BufferedDataItemStorage(Type dataItemType, int bufferSize)
	{
		BufferSize = bufferSize;
		TerminalRank = (dataItemType.IsArray ? dataItemType.GetArrayRank() : 0);
		if (TerminalRank == 2)
		{
			FieldType = typeof(Buffered2DBindableData<>).MakeGenericType(dataItemType.GetElementType());
			PropertyType = typeof(I2DHistoryBuffer<>).MakeGenericType(dataItemType.GetElementType());
		}
		else if (TerminalRank == 1)
		{
			FieldType = typeof(BufferedBindableData<>).MakeGenericType(dataItemType.GetElementType());
			PropertyType = typeof(IHistoryBuffer<>).MakeGenericType(dataItemType.GetElementType());
		}
		else
		{
			FieldType = typeof(BufferedBindableData<>).MakeGenericType(dataItemType);
			PropertyType = typeof(IHistoryBuffer<>).MakeGenericType(dataItemType);
		}
	}

	public void GenerateReadMethod(ILGeneratorWrapper generator)
	{
		if (TerminalRank == 2)
		{
			generator.EmitCall(FieldType.GetMethod("Diagram2DRead"));
		}
		else if (TerminalRank == 1)
		{
			generator.EmitCall(FieldType.GetMethod("DiagramArrayRead"));
		}
		else
		{
			generator.EmitCall(FieldType.GetMethod("DiagramRead"));
		}
	}

	public void GenerateWriteMethod(ILGeneratorWrapper generator)
	{
		if (TerminalRank == 2)
		{
			generator.EmitCall(FieldType.GetMethod("Diagram2DWrite"));
		}
		else if (TerminalRank == 1)
		{
			generator.EmitCall(FieldType.GetMethod("DiagramArrayWrite"));
		}
		else
		{
			generator.EmitCall(FieldType.GetMethod("DiagramWrite"));
		}
	}

	public void GenerateSpecificConstructor(ILGeneratorWrapper generator, LocalBuilder local, object defaultValue)
	{
		ConstructorInfo constructor = FieldType.GetConstructor(new Type[1] { typeof(int) });
		generator.Emit(OpCodes.Ldc_I4, BufferSize);
		generator.Emit(OpCodes.Newobj, constructor);
		generator.StoreLocal(local);
	}
}
