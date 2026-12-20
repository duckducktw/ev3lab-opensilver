using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.PropertyEditing;

public interface INameable
{
	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	string GetName();

	void SetName(string name);
}
