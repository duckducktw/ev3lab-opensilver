using System.Windows;

namespace NationalInstruments;

public abstract class WeakEventManagerBase<TEventSource, TEventManager> : WeakEventManager where TEventManager : WeakEventManagerBase<TEventSource, TEventManager>, new()
{
	private static TEventManager Current
	{
		get
		{
			WeakEventManager weakEventManager = WeakEventManager.GetCurrentManager(typeof(TEventManager));
			if (weakEventManager == null)
			{
				weakEventManager = new TEventManager();
				WeakEventManager.SetCurrentManager(typeof(TEventManager), weakEventManager);
			}
			return (TEventManager)weakEventManager;
		}
	}

	public static void AddListener(TEventSource sender, IWeakEventListener listener)
	{
		TEventManager current = Current;
		current.ProtectedAddListener(sender, listener);
	}

	public static void RemoveListener(TEventSource sender, IWeakEventListener listener)
	{
		TEventManager current = Current;
		current.ProtectedRemoveListener(sender, listener);
	}
}
