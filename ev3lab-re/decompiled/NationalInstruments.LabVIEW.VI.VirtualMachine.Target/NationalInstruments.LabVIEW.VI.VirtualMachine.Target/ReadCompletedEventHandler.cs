using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Target;

[SuppressMessage("Microsoft.Design", "CA1003:UseGenericEventHandlerInstances", Justification = "Its Fine")]
public delegate void ReadCompletedEventHandler(object sender, ReadCompletedEventArgs e);
