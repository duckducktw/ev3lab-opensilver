using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.SourceModel.Shell;

public interface IProvidePresentationResources
{
	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	ResourceDictionary GetResources();

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	ResourceDictionary GetApplicationResources();
}
