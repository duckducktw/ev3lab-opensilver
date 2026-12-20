using System.Diagnostics.CodeAnalysis;
using System.Windows.Controls;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("Microsoft.Design", "CA1040:AvoidEmptyInterfaces", Justification = "Nope")]
public interface IGetContextHelpWindow
{
	ChildWindow ContextHelpWindow { get; }
}
