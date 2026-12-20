using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

public interface IExecutionVI : IDisposable, INotifyPropertyChanged
{
	FrameworkElement Panel { get; }

	bool IsRunning { get; }

	Exception Exception { get; }

	VIExecutionState VIExecutionState { get; }

	event EventHandler<ExecutionStoppedEventArgs> ExecutionStopped;

	event EventHandler<VIExecutionStateChangedEventArg> VIExecutionStateChangedEvent;

	void Abort();

	void StartRun(IDataContext editDataContext);

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	IDataContext GetDataContext();
}
