using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

[SuppressMessage("Microsoft.Naming", "CA1714:FlagsEnumsShouldHavePluralNames", Justification = "TODO")]
[SuppressMessage("Microsoft.Design", "CA1008:EnumsShouldHaveZeroValue", Justification = "TBD")]
[Flags]
public enum VIExecutionState
{
	None = 0,
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "vi", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF001:ConstFieldsShouldBePascalCased", Justification = "TODO")]
	viBad = 0,
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "vi", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF001:ConstFieldsShouldBePascalCased", Justification = "TODO")]
	viIdle = 1,
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF001:ConstFieldsShouldBePascalCased", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "vi", Justification = "TODO")]
	viActive = 2,
	[SuppressMessage("Microsoft.Naming", "CA1700:DoNotNameEnumValuesReserved", Justification = "TBD")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "vi", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF001:ConstFieldsShouldBePascalCased", Justification = "TODO")]
	viReserved = 4,
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF001:ConstFieldsShouldBePascalCased", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "vi", Justification = "TODO")]
	viRunning = 8,
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "vi", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF001:ConstFieldsShouldBePascalCased", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1700:DoNotNameEnumValuesReserved", Justification = "TBD")]
	viIdleReserved = viIdle | viReserved,
	[SuppressMessage("Microsoft.Naming", "CA1700:DoNotNameEnumValuesReserved", Justification = "TBD")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "vi", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF001:ConstFieldsShouldBePascalCased", Justification = "TODO")]
	viActiveReserved = viActive | viReserved,
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "vi", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF001:ConstFieldsShouldBePascalCased", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1700:DoNotNameEnumValuesReserved", Justification = "TBD")]
	viIdleRunningReserved = viIdle | viRunning,
	[SuppressMessage("Microsoft.Naming", "CA1700:DoNotNameEnumValuesReserved", Justification = "TBD")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "vi", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF001:ConstFieldsShouldBePascalCased", Justification = "TODO")]
	viActiveRunningReserved = viActiveReserved | viRunning,
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF001:ConstFieldsShouldBePascalCased", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "vi", Justification = "TODO")]
	viSuspended = viIdleReserved | viActive,
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF001:ConstFieldsShouldBePascalCased", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "vi", Justification = "TODO")]
	viRetrying = viIdleRunningReserved
}
