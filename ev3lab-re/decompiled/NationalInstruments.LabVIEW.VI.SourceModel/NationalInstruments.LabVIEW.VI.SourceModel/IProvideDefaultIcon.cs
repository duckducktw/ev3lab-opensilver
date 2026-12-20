using System.Diagnostics.CodeAnalysis;
using System.Windows.Controls;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public interface IProvideDefaultIcon
{
	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	Panel GetDefaultIconPanel();
}
