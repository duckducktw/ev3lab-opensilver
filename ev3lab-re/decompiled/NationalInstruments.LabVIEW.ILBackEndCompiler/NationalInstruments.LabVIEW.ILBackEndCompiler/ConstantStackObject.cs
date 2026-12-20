using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class ConstantStackObject : IStackObject
{
	private object _data;

	public ConstantStackObject(object data)
	{
		_data = data;
	}

	public void LoadOnStack(ILGeneratorWrapper generator)
	{
		generator.LoadConstantOnTheStack(_data);
	}

	public void LoadReferenceOnStack(ILGeneratorWrapper generator)
	{
		throw new LogicException("Cannot load a reference to a constant.");
	}

	public void StoreFromStack(ILGeneratorWrapper generator)
	{
		throw new LogicException("Cannot store to a constant.");
	}

	public IDataType GetStackType()
	{
		return _data.GetDataType();
	}
}
