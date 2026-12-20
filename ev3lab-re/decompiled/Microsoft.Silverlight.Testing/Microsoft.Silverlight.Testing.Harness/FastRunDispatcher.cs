using System;
using System.Windows;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Microsoft.Silverlight.Testing.Harness;

public class FastRunDispatcher : RunDispatcher
{
	private Dispatcher _dispatcher;

	public FastRunDispatcher(Func<bool> runNextStep, Dispatcher dispatcher)
		: base(runNextStep)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		if (dispatcher == null)
		{
			FrameworkElement val = (FrameworkElement)new Rectangle();
			dispatcher = ((DependencyObject)val).Dispatcher;
		}
		if (dispatcher == null)
		{
			throw new ArgumentNullException("dispatcher");
		}
		_dispatcher = dispatcher;
	}

	public override void Run()
	{
		if (IsRunning || RunNextStep())
		{
			_dispatcher.BeginInvoke((Action)Run);
		}
		else
		{
			OnComplete();
		}
	}
}
