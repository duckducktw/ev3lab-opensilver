using System.Collections.Generic;
using System.Linq;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportXamlElement("NationalInstruments.LabVIEW.FrontPanelRuntime.EventInfo")]
public class EventInfoModelElement : XamlElement
{
	public override IEnumerable<string> AdditionalXamlNamespaces(XamlGeneratingHints hints)
	{
		List<string> list = base.AdditionalXamlNamespaces(hints).ToList();
		if ((hints & XamlGeneratingHints.CompileTime) != 0)
		{
			list.Add("clr-namespace:NationalInstruments.LabVIEW.PythonSupport;assembly=NationalInstruments.LabVIEW.PythonSupport");
		}
		return list;
	}
}
