using System.Diagnostics.CodeAnalysis;
using System.Resources;

namespace NationalInstruments.SourceModel.ResourceManager;

public interface IAssemblyResources
{
	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	System.Resources.ResourceManager GetResources();
}
