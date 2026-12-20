using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

public interface IBuiltPackage
{
	IBuiltPackageIdentity BuiltPackageIdentity { get; }

	byte[] GetBinary();

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	IEnumerable<IBuiltPackageIdentity> GetDependencies();
}
