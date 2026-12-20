using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Markup;

namespace NationalInstruments.LabVIEW.FrontPanelRuntime;

[ContentProperty("Animations")]
public class AnimationsContainer
{
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public List<GenericAnimation> Animations { get; set; }

	public AnimationsContainer()
	{
		Animations = new List<GenericAnimation>();
	}
}
