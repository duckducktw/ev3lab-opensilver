using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.LabVIEW.ExecutionFramework;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.DataItemStorage;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class LatchedDataItemStorage : BaseDataItemStorage
{
	public LatchedDataItemStorage(Type dataItemType)
		: base(dataItemType)
	{
		LogicException.Assert((object)dataItemType == typeof(bool));
		FieldType = typeof(LatchedBindableData);
	}

	public override void GenerateReadMethod(ILGeneratorWrapper generator)
	{
		generator.EmitCall(FieldType.GetMethod("DiagramRead"));
	}

	public override void GenerateWriteMethod(ILGeneratorWrapper generator)
	{
		throw new NotSupportedException("Writing to a latched boolean from the diagram is not supported");
	}

	public override void GenerateSpecificConstructor(ILGeneratorWrapper generator, LocalBuilder local, object defaultValue)
	{
		ConstructorInfo constructor = FieldType.GetConstructor(new Type[1] { typeof(bool) });
		defaultValue = defaultValue ?? ((object)false);
		generator.LoadConstantOnTheStack(defaultValue);
		generator.Emit(OpCodes.Newobj, constructor);
		generator.StoreLocal(local);
	}
}
