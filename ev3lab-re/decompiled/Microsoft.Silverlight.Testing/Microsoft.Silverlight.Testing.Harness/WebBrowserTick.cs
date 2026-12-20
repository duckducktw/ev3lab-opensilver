using System;
using System.Windows.Threading;

namespace Microsoft.Silverlight.Testing.Harness;

public class WebBrowserTick : RunDispatcher
{
	private const int DefaultTickInterval = 1;

	private DispatcherTimer _timer;

	public WebBrowserTick(Func<bool> runNextStep)
		: this(runNextStep, 1)
	{
	}

	public WebBrowserTick(Func<bool> runNextStep, int millisecondInterval)
		: base(runNextStep)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		_timer = new DispatcherTimer();
		_timer.Interval = new TimeSpan(0, 0, 0, 0, millisecondInterval);
	}

	public override void Run()
	{
		_timer.Tick += Timer_Tick;
		_timer.Start();
	}

	private void Timer_Tick(object sender, EventArgs e)
	{
		_timer.Stop();
		if (IsRunning || RunNextStep())
		{
			_timer.Start();
		}
		else
		{
			OnComplete();
		}
	}
}
