using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Target;

[SuppressMessage("Microsoft.Design", "CA1063:ImplementIDisposableCorrectly", Justification = "TODO")]
public class ExecutionAndDebugVI : IExecutionVI, IDebugVI, IDisposable, INotifyPropertyChanged
{
	private VIExecutionState _viState = VIExecutionState.viIdle;

	private DeployExecutionAndDebugTarget _executionTarget;

	private DeployedPackage _package;

	private X3DataContext _fakeContext;

	private FrameworkElement _fakePanel;

	private string _deployedProgramPath;

	[Import]
	public ICompositionHost Host { get; set; }

	public bool HackExecutionDoesNotDeployFiles { get; set; }

	public DeployedPackage DeployedPackage => _package;

	public FrameworkElement Panel => _fakePanel;

	public bool IsRunning
	{
		get
		{
			return _viState == VIExecutionState.viRunning;
		}
		set
		{
			_viState = ((!value) ? VIExecutionState.viIdle : VIExecutionState.viRunning);
			if (!value)
			{
				ExecutionStopped?.Invoke(this, new ExecutionStoppedEventArgs(this));
			}
		}
	}

	public Exception Exception => null;

	public VIExecutionState VIExecutionState => _viState;

	[SuppressMessage("Microsoft.Design", "CA1065:DoNotRaiseExceptionsInUnexpectedLocations", Justification = "TODO")]
	public VIDebugState VIDebugState
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1065:DoNotRaiseExceptionsInUnexpectedLocations", Justification = "TODO")]
	public bool AsynchronousExecutionHiglighting
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<ExecutionStoppedEventArgs> ExecutionStopped;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<VIExecutionStateChangedEventArg> VIExecutionStateChangedEvent;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<VIDebugStateChangedEventArgs> VIDebugStateChangedEvent;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<AsyncExecutionHighlightCountersChangedEventArgs> AsyncExecutionHighlightCountersChangedEvent;

	public ExecutionAndDebugVI(DeployedPackage deployedPackage, DeployExecutionAndDebugTarget target)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		_executionTarget = target;
		_package = deployedPackage;
		string name = _package.Package.BuiltPackageIdentity.Name;
		_deployedProgramPath = _package.Package.RootPath + name;
		_fakePanel = (FrameworkElement)new Grid();
		_fakeContext = new X3DataContext();
	}

	public void InvokeExecutionStopped(ExecutionStoppedEventArgs e)
	{
		ExecutionStopped?.Invoke(this, e);
	}

	public void Abort()
	{
		IsRunning = false;
		_executionTarget.SetVI(null);
		_executionTarget.TargetLink.StopProgram(_deployedProgramPath);
	}

	private void ValidateDeployment()
	{
		BuiltPackage package = _package.Package;
		string rootPath = package.RootPath;
		_executionTarget.TargetLink.DownloadFile(rootPath + package.BuiltPackageIdentity.Name, package.GetBinary());
		for (int i = 0; i < package.FileNames.Count; i++)
		{
			_executionTarget.TargetLink.DownloadFile(rootPath + package.FileNames[i], package.FileBuffers[i]);
		}
	}

	public void StartRun(IDataContext editDataContext)
	{
		if (!HackExecutionDoesNotDeployFiles)
		{
			ValidateDeployment();
		}
		IsRunning = true;
		_executionTarget.SetVI(this);
		_executionTarget.TargetLink.StartProgram(_deployedProgramPath, _package.Package.TopViName);
	}

	public IDataContext GetDataContext()
	{
		return _fakeContext;
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Vi", Justification = "TODO")]
	public void InvokeViExecutionStateChangedEvent(VIExecutionStateChangedEventArg e)
	{
		VIExecutionStateChangedEvent?.Invoke(this, e);
	}

	public void InvokePropertyChanged(PropertyChangedEventArgs e)
	{
		PropertyChanged?.Invoke(this, e);
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Vi", Justification = "TODO")]
	public void InvokeViDebugStateChangedEvent(VIDebugStateChangedEventArgs e)
	{
		VIDebugStateChangedEvent?.Invoke(this, e);
	}

	public int GetAsyncExecutionHighlightCounter(string nodeSourceUID)
	{
		return 0;
	}

	public void OnCountersRead()
	{
		EventHandler<AsyncExecutionHighlightCountersChangedEventArgs> x = AsyncExecutionHighlightCountersChangedEvent;
		if (x != null)
		{
			Host.Dispatcher.BeginInvoke((Action)(() =>
			{
				x(this, new AsyncExecutionHighlightCountersChangedEventArgs(_executionTarget, this));
			}));
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1816:CallGCSuppressFinalizeCorrectly", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1063:ImplementIDisposableCorrectly", Justification = "TODO")]
	public void Dispose()
	{
	}
}
