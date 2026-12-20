using System.ComponentModel;
using System.Windows;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.Design;

public interface IVICompilerService : INotifyPropertyChanged
{
	IExecutionVI ExecutionVI { get; }

	IDataContext VIDataContext { get; }

	FrameworkElement Panel { get; }

	int CompileCounter { get; }

	bool LockModel { get; }

	void Compile();

	void StartRun();

	bool HasSourceErrors();

	void ShowRuntimePanelWindow();

	void IncrementCompileCounter();

	void EditorAttached();
}
