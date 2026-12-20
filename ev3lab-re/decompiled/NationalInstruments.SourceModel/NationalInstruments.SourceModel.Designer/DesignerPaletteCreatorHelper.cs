using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Designer;

[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(DesignerPaletteCreatorHelper))]
public class DesignerPaletteCreatorHelper
{
	[ImportMany]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IEnumerable<Lazy<DesignerPalette, IPaletteTypeInfo>> PaletteTypes { get; set; }

	internal DesignerPaletteCreatorHelper()
	{
	}
}
