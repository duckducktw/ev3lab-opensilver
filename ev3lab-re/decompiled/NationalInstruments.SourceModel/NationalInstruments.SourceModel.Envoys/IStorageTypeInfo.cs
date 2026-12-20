using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Envoys;

public interface IStorageTypeInfo
{
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	string UniqueID { get; }

	string Name { get; }

	[DefaultValue("")]
	string SmallImage { get; }

	[DefaultValue("")]
	string LargeImage { get; }

	[DefaultValue(0.1)]
	double Weight { get; }
}
