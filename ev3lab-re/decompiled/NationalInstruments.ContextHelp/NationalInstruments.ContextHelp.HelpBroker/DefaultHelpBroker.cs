using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.ContextHelp.HelpContent;
using NationalInstruments.ContextHelp.HelpDataSource;

namespace NationalInstruments.ContextHelp.HelpBroker;

[Export(typeof(IHelpBroker))]
[Name("DefaultHelpBroker")]
[DomainId("")]
[ConfigurationItems("*,Html")]
public class DefaultHelpBroker : BaseHelpBroker
{
	public override void ProcessElement(Point mousePositionWithinElement)
	{
	}

	public override IHelpContent GetAndProcessHelp()
	{
		IHelpDataSource dataSource = GetDataSource(SourceInfo);
		IHelpContent helpContent = dataSource.RetrieveHelpContent(SourceInfo, new object[0]);
		DoWorkInUIThread((Action)(() =>
		{
			ProcessHelpContent(helpContent);
		}));
		return helpContent;
	}

	[SuppressMessage("Microsoft.Performance", "CA1804:RemoveUnusedLocals", Justification = "Appropriate cases can be added easily.", MessageId = "annotationString")]
	public override string GetValueForAnnotation(Annotation annotation)
	{
		string annotationName = annotation.AnnotationName;
		return string.Empty;
	}

	public override bool IsNewHelpNeeded(Point oldMousePosition, Point newMousePosition)
	{
		return false;
	}
}
