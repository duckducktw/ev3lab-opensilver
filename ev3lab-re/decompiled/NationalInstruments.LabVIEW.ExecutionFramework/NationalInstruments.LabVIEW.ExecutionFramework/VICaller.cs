using System;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Resources;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;
using NationalInstruments.SourceModel.Design;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

public sealed class VICaller : IExecutionVI, IDisposable, INotifyPropertyChanged
{
	private VIExecutionState _viExecutionState;

	private IDataContext DataContext { get; set; }

	private MethodInfo VIMethodInfo { get; set; }

	private Action<RunContext> CallVIDelegate { get; set; }

	private Type DataContextType { get; set; }

	public bool IsRunning { get; private set; }

	private RunContext RunContext { get; set; }

	public Exception Exception
	{
		get
		{
			if (RunContext == null || RunContext.AbortReason == null || RunContext.AbortReason is AbortVIException)
			{
				return null;
			}
			return RunContext.AbortReason;
		}
	}

	public FrameworkElement Panel
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Expected Obj, but got Unknown
			string panelXaml = VIHelper.GetPanelXaml(VIMethodInfo);
			object obj = ExecutionHelper.XamlLoad(panelXaml);
			Panel val = (Panel)((obj is Panel) ? obj : null);
			StreamResourceInfo resourceStream = Application.GetResourceStream(new Uri("NationalInstruments.LabVIEW.FrontPanelRuntime.dll", UriKind.Relative)).Result;
			Assembly assembly = new AssemblyPart().Load(resourceStream.Stream);
			if ((object)assembly != null)
			{
				Type type = assembly.GetType("NationalInstruments.LabVIEW.FrontPanelRuntime.FrontPanelRuntimeOwner");
				if ((object)type != null)
				{
					IFrontPanelRunTimePanel frontPanelRunTimePanel = (IFrontPanelRunTimePanel)Activator.CreateInstance(type, null);
					if (frontPanelRunTimePanel != null)
					{
						frontPanelRunTimePanel.AddContent(val, this);
						return (FrameworkElement)frontPanelRunTimePanel;
					}
				}
			}
			return (FrameworkElement)(object)val;
		}
	}

	public VIExecutionState VIExecutionState
	{
		get
		{
			return _viExecutionState;
		}
		private set
		{
			if (value != _viExecutionState)
			{
				VIExecutionState viExecutionState = _viExecutionState;
				_viExecutionState = value;
				OnPropertyChanged("VIExecutionState");
				OnExecutionStateChanged(viExecutionState, _viExecutionState);
			}
		}
	}

	public event EventHandler<ExecutionStoppedEventArgs> ExecutionStopped;

	public event EventHandler<VIExecutionStateChangedEventArg> VIExecutionStateChangedEvent;

	public event PropertyChangedEventHandler PropertyChanged;

	public VICaller(IVIInfo viInfo, Assembly assembly)
	{
		Type type = assembly.GetType(viInfo.TypeName);
		MethodInfo[] methods = type.GetMethods(BindingFlags.Static | BindingFlags.Public);
		Func<MethodInfo, bool> predicate = (MethodInfo m) => NameMatches(m, viInfo.VIName);
		VIMethodInfo = methods.Where(predicate).First();
		DataContextType = VIHelper.GetDataContextType(VIMethodInfo);
		MethodInfo vICaller = VIHelper.GetVICaller(VIMethodInfo);
		CallVIDelegate = Delegate.CreateDelegate(typeof(Action<RunContext>), vICaller) as Action<RunContext>;
	}

	public void Dispose()
	{
	}

	private static bool NameMatches(MethodInfo m, string requestedName)
	{
		if (m.GetCustomAttributes(typeof(VirtualInstrumentAttribute), inherit: false).SingleOrDefault() is VirtualInstrumentAttribute virtualInstrumentAttribute)
		{
			return virtualInstrumentAttribute.Name == requestedName;
		}
		return m.Name == requestedName;
	}

	public void Abort()
	{
		if (!IsRunning)
		{
			throw new ExecutionException("The VI is not running");
		}
		if (RunContext == null)
		{
			throw new ExecutionException("Unexpected error, the run context should not be null");
		}
		RunContext.Abort(new AbortVIException("The VI was aborted"));
	}

	public IDataContext GetDataContext()
	{
		MethodInfo method = DataContextType.GetMethod("GetDataContext", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, new Type[0], null);
		return method.Invoke(null, null) as IDataContext;
	}

	public void StartRun(IDataContext runDataContext)
	{
		if (IsRunning)
		{
			throw new ExecutionException("The VI is already running.");
		}
		DataContext = runDataContext;
		RunContext = new RunContext(runDataContext);
		ExecutionThreadPool.Spawn(CallVI, null);
	}

	private void CallVI(IDataContext unusedContext)
	{
		try
		{
			TheCLRRuntime.OnVIActivated(RunContext.TopLevelDataContext.Name, activated: true);
			IsRunning = true;
			CallVIDelegate(RunContext);
		}
		catch (Exception reason)
		{
			RunContext.Abort(reason);
		}
		finally
		{
			IsRunning = false;
			EventHandler<ExecutionStoppedEventArgs> executionStopped = ExecutionStopped;
			if (executionStopped != null)
			{
				ExecutionHelper.UIDispatcher.BeginInvoke((Action)(() =>
				{
					RunContext.TopLevelDataContext.FireDataContextChangedEvents();
				}));
				executionStopped(this, new ExecutionStoppedEventArgs(this));
			}
			TheCLRRuntime.OnVIActivated(RunContext.TopLevelDataContext.Name, activated: false);
			ExecutionContextManager.ClearCurrent();
		}
	}

	private void OnExecutionStateChanged(VIExecutionState oldState, VIExecutionState newState)
	{
		EventHandler<VIExecutionStateChangedEventArg> vIExecutionStateChangedEvent = VIExecutionStateChangedEvent;
		if (vIExecutionStateChangedEvent != null)
		{
			ExecutionHelper.UIDispatcher.BeginInvoke((Delegate)vIExecutionStateChangedEvent, new object[1]
			{
				new ExecutionStateChangedEventArg(null, this, oldState, newState)
			});
		}
	}

	private void OnPropertyChanged(string propertyName)
	{
		PropertyChangedEventHandler propertyChanged = PropertyChanged;
		if (propertyChanged != null)
		{
			ExecutionHelper.UIDispatcher.BeginInvoke((Delegate)propertyChanged, new object[1]
			{
				new PropertyChangedEventArgs(propertyName)
			});
		}
	}
}
