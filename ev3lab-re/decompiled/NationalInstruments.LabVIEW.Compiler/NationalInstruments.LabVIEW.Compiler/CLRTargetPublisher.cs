using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.Compiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT015:TypeNamesDoNotUseMfcConventions", Justification = "TODO")]
[PartCreationPolicy(CreationPolicy.Shared)]
[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "CLR", Justification = "TODO")]
[TargetModel("InProcessCLRTarget", UserFriendlyName = "CLR")]
public class CLRTargetPublisher : ITargetServicePublisher
{
}
