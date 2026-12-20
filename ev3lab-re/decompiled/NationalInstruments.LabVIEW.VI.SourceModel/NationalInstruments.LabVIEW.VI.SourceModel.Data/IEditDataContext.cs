using System.Collections.Generic;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.VI.SourceModel.Data;

public interface IEditDataContext
{
	IEnumerable<string> PropertyNames { get; }

	IDataType GetPropertyType(string propertyName);

	object GetPropertyValue(string propertyName);

	void SetPropertyValue(string propertyName, object value);
}
