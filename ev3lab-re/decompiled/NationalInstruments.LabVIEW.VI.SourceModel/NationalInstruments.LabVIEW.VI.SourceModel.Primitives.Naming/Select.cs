using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.SourceModel.Primitives.Naming;

[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Select", Justification = "TODO")]
public sealed class Select
{
	public const string SelectInput = "s";

	public const string TrueValue = "t";

	public const string FalseValue = "f";

	public const string Result = "s? t:f";

	private Select()
	{
	}
}
