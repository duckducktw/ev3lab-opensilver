using System.Collections.Generic;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.LabVIEW.VI.Designer;

public class PropertyCommandTarget
{
	private IEnumerable<IPropertyEdit> _inspectedObjects;

	private PropertyValue _propertyValue;

	public IEnumerable<IPropertyEdit> InspectedObjects => _inspectedObjects;

	public PropertyValue Property => _propertyValue;

	public PropertyCommandTarget(IEnumerable<IPropertyEdit> targets, PropertyValue propertyValue)
	{
		_inspectedObjects = targets;
		_propertyValue = propertyValue;
	}
}
