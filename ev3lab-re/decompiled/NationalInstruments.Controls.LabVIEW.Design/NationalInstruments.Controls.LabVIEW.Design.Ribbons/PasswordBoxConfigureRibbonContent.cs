using System.Collections.Generic;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideRibbonContent(typeof(XamlElement), typeof(LVPasswordBox))]
public class PasswordBoxConfigureRibbonContent : IProvideRibbonContent
{
	public IEnumerable<Control> CreateRibbonContent(IEnumerable<IDesignerItem> selection)
	{
		return null;
	}

	public IEnumerable<string> GetEditingContexts(IEnumerable<IDesignerItem> selection)
	{
		return new string[1] { "ControlSelectionContext" };
	}
}
