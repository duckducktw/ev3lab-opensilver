using System;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.Editor.Interfaces;

public interface IProvidePropertyBindingBehavior
{
	IPropertyTypeModerator CreateModerator();

	Type GetControlTypeInCategory(PropertyIdentifier propertyName, IDataType propertyType);
}
