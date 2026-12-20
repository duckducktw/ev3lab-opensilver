using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.LabVIEW.ExecutionFramework;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.DataItemStorage;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class AssignableDataItemStorage : BaseDataItemStorage
{
	public AssignableDataItemStorage(Type dataItemType)
		: base(dataItemType)
	{
		FieldType = typeof(AssignableBindableData<>).MakeGenericType(dataItemType);
	}

	public override void GenerateReadMethod(ILGeneratorWrapper generator)
	{
		generator.EmitCall(FieldType.GetMethod("DiagramReadAlways"));
	}

	public override void GenerateWriteMethod(ILGeneratorWrapper generator)
	{
		generator.EmitCall(FieldType.GetMethod("DiagramWrite"));
	}

	public override void GenerateSpecificConstructor(ILGeneratorWrapper generator, LocalBuilder local, object defaultValue)
	{
		ConstructorInfo constructor = FieldType.GetConstructor(new Type[0]);
		generator.Emit(OpCodes.Newobj, constructor);
		generator.StoreLocal(local);
		GenerateDefaultValueInitialization(generator, local, defaultValue);
	}
}
