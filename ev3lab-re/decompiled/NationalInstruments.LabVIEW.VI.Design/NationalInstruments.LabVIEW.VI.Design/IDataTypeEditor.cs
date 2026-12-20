using System;
using System.Collections.Generic;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.VI.Design;

public interface IDataTypeEditor
{
	HashSet<Type> SelectedDataTypes { get; }

	PropertyTypeCompatibility IsCompatibleType(Type type);

	void SetElementDataType(IDataType elementType);

	void SetArrayRank(int rank);

	void SetArrayMinimumRank1();
}
