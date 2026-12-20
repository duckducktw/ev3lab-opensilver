using System;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.Editor.Interfaces;

public class PropertyInfoAndModelValueEntry : StyleInfoValueEntry
{
	private PropertyIdentifierDataModelCreator _modelCreator;

	public PropertyIdentifierDataModelCreator ModelCreator
	{
		get
		{
			if (_modelCreator == null)
			{
				_modelCreator = PropertyIdentifierDataModel.GetCreator();
			}
			return _modelCreator;
		}
		protected set
		{
			_modelCreator = value;
		}
	}

	public PropertyInfoAndModelValueEntry(PropertyIdentifier id, string name, Type type)
		: base(id, name, type)
	{
	}
}
