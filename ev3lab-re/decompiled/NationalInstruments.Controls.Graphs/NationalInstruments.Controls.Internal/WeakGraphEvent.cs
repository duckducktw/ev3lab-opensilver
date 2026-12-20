using System;
using System.Windows;
using NationalInstruments.Controls.Rendering;

namespace NationalInstruments.Controls.Internal;

internal sealed class WeakGraphEvent : WeakEvent
{
	private sealed class RenderableInvalidatedEventManager : WeakEventManager, IWeakEventManager<IRenderable>
	{
		public static RenderableInvalidatedEventManager Current
		{
			get
			{
				WeakEventManager weakEventManager = WeakEventManager.GetCurrentManager(typeof(RenderableInvalidatedEventManager));
				if (weakEventManager == null)
				{
					weakEventManager = new RenderableInvalidatedEventManager();
					WeakEventManager.SetCurrentManager(typeof(RenderableInvalidatedEventManager), weakEventManager);
				}
				return (RenderableInvalidatedEventManager)weakEventManager;
			}
		}

		private RenderableInvalidatedEventManager()
		{
		}

		public void AddListener(IRenderable sender, IWeakEventListener listener)
		{
			ProtectedAddListener(sender, listener);
		}

		public void RemoveListener(IRenderable sender, IWeakEventListener listener)
		{
			ProtectedRemoveListener(sender, listener);
		}

		protected override void StartListening(object source)
		{
			source.AssertType<IRenderable>(new string[0]).Invalidated += DeliverEvent;
		}

		protected override void StopListening(object source)
		{
			source.AssertType<IRenderable>(new string[0]).Invalidated -= DeliverEvent;
		}
	}

	public static IWeakEventListener<IRenderable> CreateRenderableInvalidatedListener(EventHandler<RenderInvalidatedEventArgs> handler)
	{
		return WeakEvent.CreateListener(RenderableInvalidatedEventManager.Current, handler);
	}
}
