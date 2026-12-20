using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Resources;

namespace NationalInstruments.SourceModel.Envoys;

public class PromptForStorageNameOptions
{
	public Element ForWho { get; set; }

	public bool PromptForOpen { get; set; }

	public string Title { get; set; }

	public string Pattern { get; set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi", Justification = "TODO")]
	public bool MultiSelect { get; set; }

	public bool OpenStream { get; set; }

	public bool ForProject { get; set; }

	public string InitialDirectory { get; set; }

	public bool AllowImport { get; set; }

	public IStorageManager TargetStorageManager { get; set; }

	public PromptForStorageNameOptions(Element forWho)
	{
		ForWho = forWho;
		PromptForOpen = forWho == null;
		Pattern = NationalInstruments.SourceModel.Resources.Project.AllFiles.MakeFilenameFilter(".*");
		OpenStream = true;
	}
}
