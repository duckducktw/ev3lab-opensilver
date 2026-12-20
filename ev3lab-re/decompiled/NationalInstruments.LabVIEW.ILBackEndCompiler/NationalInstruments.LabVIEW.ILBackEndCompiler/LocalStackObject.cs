using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection.Emit;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class LocalStackObject : IStackObject
{
	private LocalBuilder _localBuilder;

	private ILGeneratorWrapper _ilgenerator;

	private IDataType _type;

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "generator", Justification = "TODO")]
	public LocalStackObject(Type type, ILGeneratorWrapper generator)
		: this(BuiltinDataType.FromType(type))
	{
	}

	public LocalStackObject(IDataType type)
	{
		_type = type;
	}

	public void LoadOnStack(ILGeneratorWrapper generator)
	{
		CreateLocal(generator);
		generator.LoadLocal(_localBuilder, isByReference: false);
	}

	public void LoadReferenceOnStack(ILGeneratorWrapper generator)
	{
		CreateLocal(generator);
		generator.LoadLocal(_localBuilder, isByReference: true);
	}

	public void StoreFromStack(ILGeneratorWrapper generator)
	{
		CreateLocal(generator);
		generator.StoreLocal(_localBuilder);
	}

	public IDataType GetStackType()
	{
		return _type;
	}

	private void CreateLocal(ILGeneratorWrapper generator)
	{
		if (_localBuilder == null)
		{
			_localBuilder = generator.DeclareLocal(_type.CompiledType);
			_ilgenerator = generator;
		}
		generator.Verify(generator == _ilgenerator, ExceptionGenerator.Argument, "generator");
	}
}
