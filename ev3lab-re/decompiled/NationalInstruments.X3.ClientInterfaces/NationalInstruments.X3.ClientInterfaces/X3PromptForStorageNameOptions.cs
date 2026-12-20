using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.X3.ClientInterfaces;

public class X3PromptForStorageNameOptions
{
	public string DefaultFileName { get; set; }

	public string InitialDirectory { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multiselect", Justification = "No")]
	public bool Multiselect { get; set; }

	public string Filter { get; set; }

	public bool PromptForOpen { get; set; }

	public string Title { get; set; }
}
