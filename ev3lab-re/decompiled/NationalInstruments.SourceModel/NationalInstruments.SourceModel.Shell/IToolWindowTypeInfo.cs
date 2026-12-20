using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Shell;

public interface IToolWindowTypeInfo
{
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	string UniqueID { get; }

	string Name { get; }

	string SmallImagePath { get; }

	string LargeImagePath { get; }

	ToolWindowCreationTime DefaultCreationTime { get; }

	ToolWindowCreationMode DefaultCreationMode { get; }

	ToolWindowLocation DefaultLocation { get; }

	string AssociatedDocumentType { get; }

	double Weight { get; }

	[DefaultValue(false)]
	bool ForceOpenPinned { get; }
}
