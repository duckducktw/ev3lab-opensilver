using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.SourceModel.Shell;

public abstract class PropertyIdentifierDataModelCreator
{
	public PropertyIdentifierDataModel AttemptToCreate(IEnumerable<XamlElement> models, PropertyIdentifier property, bool startTransaction)
	{
		return AttemptToCreate(models, property, null, startTransaction);
	}

	public PropertyIdentifierDataModel AttemptToCreate(IEnumerable<XamlElement> models, PropertyIdentifier property)
	{
		return AttemptToCreate(models, property, null, startTransaction: true);
	}

	public PropertyIdentifierDataModel AttemptToCreate(IEnumerable<XamlElement> models, PropertyIdentifier property, PropertyChangedEventHandler handler)
	{
		return AttemptToCreate(models, property, handler, startTransaction: true);
	}

	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Property", Justification = "TODO")]
	public virtual PropertyIdentifierDataModel AttemptToCreate(IEnumerable<XamlElement> models, PropertyIdentifier property, PropertyChangedEventHandler handler, bool startTransaction)
	{
		if (models == null || !models.Any())
		{
			return null;
		}
		Type type = IdentifyPropertyTypeOnAllModels(models, property);
		if ((object)type == null)
		{
			return null;
		}
		PropertyIdentifierDataModel propertyIdentifierDataModel = ConstructDataModel(models, property, type, startTransaction);
		if (handler != null)
		{
			propertyIdentifierDataModel.PropertyChanged += handler;
		}
		return propertyIdentifierDataModel;
	}

	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Property", Justification = "TODO")]
	protected virtual Type IdentifyPropertyTypeOnAllModels(IEnumerable<XamlElement> models, PropertyIdentifier property)
	{
		Type type = null;
		foreach (XamlElement model in models)
		{
			if (!model.PropertyExists(property))
			{
				type = null;
				break;
			}
			Type propertyType = model.GetPropertyType(property);
			if ((object)type == null)
			{
				type = propertyType;
			}
			else if ((object)type != propertyType)
			{
				type = null;
				break;
			}
		}
		return type;
	}

	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Property", Justification = "TODO")]
	protected abstract PropertyIdentifierDataModel ConstructDataModel(IEnumerable<XamlElement> models, PropertyIdentifier property, Type propertyType, bool startTransaction);
}
