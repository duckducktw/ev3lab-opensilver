using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Shell;

public class DesignerItemCollection : Collection<DesignerItem>
{
	public IEnumerable<FrameworkElement> Visuals => this.Select((DesignerItem pair) => pair.View);

	public IEnumerable<Element> Models => this.Select((DesignerItem pair) => pair.Model);

	public DesignerItem Find(FrameworkElement visual)
	{
		return this.FirstOrDefault((DesignerItem pair) => pair.View == visual || pair.ContentPresenter == visual);
	}

	public DesignerItem Find(Element element)
	{
		return this.FirstOrDefault((DesignerItem pair) => pair.Model == element);
	}
}
