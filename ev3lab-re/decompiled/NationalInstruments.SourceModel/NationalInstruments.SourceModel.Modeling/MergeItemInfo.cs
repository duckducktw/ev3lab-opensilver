using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

public class MergeItemInfo
{
	public string Path { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "MOC", Justification = "TODO")]
	public string MOCCode { get; set; }

	public bool Primary { get; set; }

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public Dictionary<string, string> CustomKeys { get; set; }

	public object Identifier { get; set; }

	protected MergeItemInfo()
	{
		Primary = true;
		Path = ".";
	}

	public MergeItemInfo(string code)
		: this()
	{
		MOCCode = code;
	}
}
