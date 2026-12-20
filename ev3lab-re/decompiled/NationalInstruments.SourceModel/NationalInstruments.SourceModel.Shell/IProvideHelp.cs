using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.SourceModel.Shell;

public interface IProvideHelp
{
	bool IsHelpAvailable { get; }

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "TOC", Justification = "TODO")]
	string TOCFolder { get; }

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "TOC", Justification = "TODO")]
	string TOCFile { get; }

	string IndexFolder { get; }

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "TOC", Justification = "TODO")]
	void ShowTOC(DependencyObject owner);

	void ShowTopic(DependencyObject owner, string topic);
}
