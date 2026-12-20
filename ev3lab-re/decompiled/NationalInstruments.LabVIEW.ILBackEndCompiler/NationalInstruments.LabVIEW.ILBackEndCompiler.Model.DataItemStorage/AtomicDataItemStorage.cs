using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.LabVIEW.ExecutionFramework;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.DataItemStorage;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class AtomicDataItemStorage : BaseDataItemStorage
{
	public AtomicDataItemStorage(Type dataItemType)
		: base(dataItemType)
	{
		FieldType = typeof(AtomicBindableData<>).MakeGenericType(dataItemType);
	}

	public override void GenerateReadMethod(ILGeneratorWrapper generator)
	{
		generator.EmitCall(FieldType.GetProperty("DiagramValue").GetGetMethod());
	}

	public override void GenerateWriteMethod(ILGeneratorWrapper generator)
	{
		generator.EmitCall(FieldType.GetProperty("DiagramValue").GetSetMethod());
	}

	public override void GenerateSpecificConstructor(ILGeneratorWrapper generator, LocalBuilder local, object defaultValue)
	{
		if (DataItemType.IsPrimitive)
		{
			Type type = typeof(ComparableValueEqualityComparer<>).MakeGenericType(DataItemType);
			ConstructorInfo constructor = type.GetConstructor(new Type[0]);
			generator.Emit(OpCodes.Newobj, constructor);
		}
		else if ((object)DataItemType == typeof(string))
		{
			PropertyInfo property = typeof(StringComparer).GetProperty("Ordinal", typeof(StringComparer));
			generator.EmitCall(property.GetGetMethod());
		}
		else
		{
			Type type2 = typeof(ReferenceEqualityComparer<>).MakeGenericType(DataItemType);
			ConstructorInfo constructor2 = type2.GetConstructor(new Type[0]);
			generator.Emit(OpCodes.Newobj, constructor2);
		}
		ConstructorInfo constructor3 = FieldType.GetConstructor(new Type[1] { typeof(IEqualityComparer<>).MakeGenericType(DataItemType) });
		generator.Emit(OpCodes.Newobj, constructor3);
		generator.StoreLocal(local);
		GenerateDefaultValueInitialization(generator, local, defaultValue);
	}
}
