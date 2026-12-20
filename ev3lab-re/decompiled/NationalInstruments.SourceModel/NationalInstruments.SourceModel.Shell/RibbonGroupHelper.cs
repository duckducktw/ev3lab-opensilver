using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.SourceModel.Shell;

public static class RibbonGroupHelper
{
	public static PropertyIdentifierDataModel AttemptToGetDataModel(FrameworkElement ribbonInput, IEnumerable<XamlElement> models, PropertyIdentifier property, PropertyChangedEventHandler handler)
	{
		return (PropertyIdentifierDataModel)(ribbonInput.DataContext = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(models, property, handler));
	}

	public static PropertyIdentifierDataModel AttemptToGetDataModel(FrameworkElement ribbonInput, IEnumerable<XamlElement> models, PropertyIdentifier property)
	{
		return AttemptToGetDataModel(ribbonInput, models, property, null);
	}
}
