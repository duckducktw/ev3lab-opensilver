using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Controls;

namespace NationalInstruments.ShellControls.Internal;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT009:PublicTypesAreNotInInternalNamespaces", Justification = "TODO")]
public interface INullableNumericTextBoxOperations<TData>
{
	TData DefaultInterval { get; }

	Range<TData> DefaultRange { get; }
}
