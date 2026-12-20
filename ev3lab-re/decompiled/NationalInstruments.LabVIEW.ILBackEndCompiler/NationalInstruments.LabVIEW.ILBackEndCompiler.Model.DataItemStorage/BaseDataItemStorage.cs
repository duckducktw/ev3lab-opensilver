using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler.Model.DataItemStorage;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal abstract class BaseDataItemStorage : IDataItemStorage
{
	protected Type DataItemType { get; private set; }

	public Type FieldType { get; protected set; }

	public Type PropertyType => DataItemType;

	public BaseDataItemStorage(Type dataItemType)
	{
		DataItemType = dataItemType;
	}

	protected void GenerateDefaultValueInitialization(ILGeneratorWrapper generator, LocalBuilder bindableDataLocal, object defaultValue)
	{
		if (defaultValue != null && !ILGeneratorWrapper.IsCLRDefaultData(defaultValue, DataItemType))
		{
			generator.LoadLocal(bindableDataLocal, isByReference: false);
			generator.LoadConstantOnTheStack(defaultValue, BuiltinDataType.FromType(DataItemType));
			generator.EmitCall(FieldType.GetProperty("PropertyValue").GetSetMethod());
		}
	}

	public abstract void GenerateReadMethod(ILGeneratorWrapper generator);

	public abstract void GenerateWriteMethod(ILGeneratorWrapper generator);

	public abstract void GenerateSpecificConstructor(ILGeneratorWrapper generator, LocalBuilder local, object defaultValue);
}
