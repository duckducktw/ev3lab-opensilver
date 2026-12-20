using System.ComponentModel.Composition;
using NationalInstruments.ContextHelp;
using NationalInstruments.ContextHelp.HelpBroker;
using NationalInstruments.X3.X3VI.Design;

namespace NationalInstruments.X3VIDesign.ContextHelp.HelpBrokers;

[Name("Wire")]
[ConfigurationItems("Wire")]
[Export(typeof(IHelpBroker))]
public class X3WireHelpBroker : DefaultHelpBroker
{
	public override string GetValueForAnnotation(Annotation annotation)
	{
		string result = string.Empty;
		string annotationName;
		if ((annotationName = annotation.AnnotationName) != null && annotationName == "WireDataType")
		{
			result = (ElementReference as X3WireControl).ViewModel.DataType.ToString();
		}
		return result;
	}
}
