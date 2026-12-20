using System;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.Editor.Interfaces;

public interface IAdaptableControlsRegistry
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "t", Justification = "TODO")]
	Collection<Type> GetAdaptableTypes(Type t);

	Type[] GetGenericArgsUsedToConstructType(Type type);
}
