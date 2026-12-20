using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.Compiler;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Target;

[TargetModel("VIVMTarget", UserFriendlyName = "VIVirtualMachine")]
[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Lvm", Justification = "TODO")]
public class LvmTargetPublisher : ITargetServicePublisher
{
}
