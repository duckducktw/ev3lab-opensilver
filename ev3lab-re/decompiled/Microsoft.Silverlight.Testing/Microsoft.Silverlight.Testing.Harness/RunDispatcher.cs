using System;
using System.Windows.Threading;

namespace Microsoft.Silverlight.Testing.Harness;

public class RunDispatcher
{
	private Func<bool> _runNextStep;

	private bool _running;

	public bool IsRunning
	{
		get
		{
			return _running;
		}
		set
		{
			_running = value;
		}
	}

	public event EventHandler Complete;

	public RunDispatcher(Func<bool> runNextStep)
	{
		_runNextStep = runNextStep;
	}

	public static RunDispatcher Create(Func<bool> runNextStep)
	{
		return new WebBrowserTick(runNextStep);
	}

	public static RunDispatcher Create(Func<bool> runNextStep, Dispatcher dispatcher)
	{
		return new FastRunDispatcher(runNextStep, dispatcher);
	}

	public virtual void Run()
	{
		_running = true;
		while (_running || RunNextStep())
		{
		}
		OnComplete();
	}

	protected bool RunNextStep()
	{
		return _runNextStep();
	}

	protected void OnComplete()
	{
		Complete?.Invoke(this, EventArgs.Empty);
	}
}
