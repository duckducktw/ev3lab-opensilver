using System.Collections.ObjectModel;

namespace NationalInstruments.GuidedHelpFramework.Model;

public interface IRichTextButton
{
	string Text { get; set; }

	string ContextHelpKey { get; set; }

	string DefaultText { get; set; }

	string BaseTag { get; set; }

	ReadOnlyCollection<string> ArgumentNames { get; }

	ReadOnlyCollection<string> Watermarks { get; }
}
