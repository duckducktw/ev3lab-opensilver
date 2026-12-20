using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Designer;

public class PaletteElementLeaf : PaletteElement
{
	public virtual string Target { get; set; }

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	public PaletteElementLeaf(string name, string image, string tooltip, string target, string uniqueId, double weight)
		: base(name, image, tooltip, uniqueId, weight)
	{
		Target = target;
		Enabled = true;
	}

	public PaletteElementLeaf()
	{
	}
}
