using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.LabVIEW.VI.SourceModel.Data;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class VICurrentDataSet : IEditDataContext
{
	private VirtualInstrument _vi;

	public IEnumerable<string> PropertyNames => _vi.DataItems.Select((DataItem dataItem) => dataItem.CompiledName);

	public VICurrentDataSet(VirtualInstrument vi)
	{
		_vi = vi;
	}

	public IDataType GetPropertyType(string propertyName)
	{
		return _vi.DataItems.Find((DataItem d) => d.CompiledName == propertyName)?.GetBindingType();
	}

	public object GetPropertyValue(string propertyName)
	{
		return _vi.DataItems.Find((DataItem d) => d.CompiledName == propertyName)?.CurrentValue;
	}

	public void SetPropertyValue(string propertyName, object value)
	{
		DataItem dataItem = _vi.DataItems.Find((DataItem d) => d.CompiledName == propertyName);
		if (dataItem != null)
		{
			dataItem.CurrentValue = DataServices.ConvertData(value, dataItem.GetBindingType());
		}
	}
}
