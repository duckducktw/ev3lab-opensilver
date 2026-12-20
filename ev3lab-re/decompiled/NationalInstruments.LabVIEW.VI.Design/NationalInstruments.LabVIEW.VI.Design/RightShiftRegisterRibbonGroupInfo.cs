using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

[ExportProvideRibbonContent(typeof(RightShiftRegister), null)]
public class RightShiftRegisterRibbonGroupInfo : IProvideRibbonContent
{
	public IEnumerable<Control> CreateRibbonContent(IEnumerable<IDesignerItem> elements)
	{
		return null;
	}

	public IEnumerable<string> GetEditingContexts(IEnumerable<IDesignerItem> elements)
	{
		if (elements.Count() == 1)
		{
			return new string[1] { "ShiftRegisterEditingContext" };
		}
		return null;
	}
}
