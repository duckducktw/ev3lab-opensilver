using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.ContextHelp;
using NationalInstruments.ContextHelp.HelpBroker;

namespace NationalInstruments.X3VIDesign.ContextHelp.HelpBrokers;

[ConfigurationItems("*,RichText")]
[DomainId("")]
[Export(typeof(IHelpBroker))]
[Name("X3HelpBroker")]
public class X3HelpBroker : DefaultHelpBroker
{
	[SuppressMessage("Microsoft.Performance", "CA1804:RemoveUnusedLocals", Justification = "Appropriate cases can be added easily.", MessageId = "annotationString")]
	public override string GetValueForAnnotation(Annotation annotation)
	{
		string annotationName = annotation.AnnotationName;
		return "###ANNOTATION: " + annotationName + "###";
	}
}
