using System.Windows.Threading;
using NationalInstruments.Composition;

namespace NationalInstruments.Core.TestUtilities;

public abstract class AsyncHostTest : AsyncTest
{
	public ICompositionHost Host { get; protected set; }

	public Dispatcher Dispatcher => Host.Dispatcher;

	public override void TestComplete()
	{
		base.TestComplete();
		CleanupHost();
	}

	protected abstract ICompositionHost CreateCompositionHost();

	protected override void Run()
	{
		Host = CreateCompositionHost();
		base.Run();
	}

	public void CleanupHost()
	{
		if (Host != null)
		{
			Host.Dispose();
			Host = null;
		}
	}
}
