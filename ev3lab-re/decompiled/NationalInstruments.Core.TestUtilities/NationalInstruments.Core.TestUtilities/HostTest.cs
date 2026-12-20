using System.ComponentModel.Composition;
using System.Windows.Threading;
using NationalInstruments.Composition;

namespace NationalInstruments.Core.TestUtilities;

public abstract class HostTest : TestBase
{
	public ICompositionHost Host { get; private set; }

	public Dispatcher Dispatcher => Host.Dispatcher;

	protected override void OnTestInitialize()
	{
		base.OnTestInitialize();
		Host = CreateCompositionHost();
		if (Host != null)
		{
			Host.CompositionContainer.SatisfyImportsOnce(this);
		}
	}

	protected override void OnTestCleanup()
	{
		base.OnTestCleanup();
		CleanupHost();
	}

	protected abstract ICompositionHost CreateCompositionHost();

	protected void CleanupHost()
	{
		if (Host != null)
		{
			Host.Dispose();
			Host = null;
		}
	}
}
