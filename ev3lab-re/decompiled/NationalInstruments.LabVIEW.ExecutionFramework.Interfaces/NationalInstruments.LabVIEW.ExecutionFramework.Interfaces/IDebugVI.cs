using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

public interface IDebugVI : IDisposable, INotifyPropertyChanged
{
	VIDebugState VIDebugState { get; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Higlighting", Justification = "TODO")]
	bool AsynchronousExecutionHiglighting { get; set; }

	event EventHandler<VIDebugStateChangedEventArgs> VIDebugStateChangedEvent;

	event EventHandler<AsyncExecutionHighlightCountersChangedEventArgs> AsyncExecutionHighlightCountersChangedEvent;

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "UID", Justification = "TODO")]
	int GetAsyncExecutionHighlightCounter(string nodeSourceUID);
}
