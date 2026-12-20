using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;

namespace NationalInstruments.Restricted;

[EditorBrowsable(EditorBrowsableState.Never)]
public class CallbackManager : ISupportSynchronizationContext, IDisposable
{
	private abstract class CallbackDispatcher
	{
		private class SynchronousCallbackDispatcher : CallbackDispatcher
		{
			public SynchronousCallbackDispatcher(CallbackManager manager)
				: base(manager)
			{
			}

			public override void Invoke(Delegate handler, object sender, EventArgs e)
			{
				TryInvokeDirect(handler, sender, e);
			}

			public override void Invoke<TEventArgs>(EventHandler<TEventArgs> handler, object sender, TEventArgs e)
			{
				TryInvokeDirect(handler, sender, e);
			}

			public override void InvokeWithContext(Delegate handler, object sender, EventArgs e, SynchronizationContext context, object state)
			{
				if (context != null)
				{
					context.Send(delegate
					{
						TryInvokeDirect(handler, sender, e);
					}, state);
				}
				else
				{
					Invoke(handler, sender, e);
				}
			}

			public override void InvokeWithContext<TEventArgs>(EventHandler<TEventArgs> handler, object sender, TEventArgs e, SynchronizationContext context, object state)
			{
				if (context != null)
				{
					context.Send(delegate
					{
						TryInvokeDirect(handler, sender, e);
					}, state);
				}
				else
				{
					Invoke(handler, sender, e);
				}
			}
		}

		private class AsynchronousCallbackDispatcher : CallbackDispatcher
		{
			public AsynchronousCallbackDispatcher(CallbackManager manager)
				: base(manager)
			{
			}

			public override void Invoke(Delegate handler, object sender, EventArgs e)
			{
				if ((object)handler == null)
				{
					throw ExceptionBuilderBase.ArgumentNull("handler");
				}
				ThreadPool.QueueUserWorkItem(delegate
				{
					TryInvokeDirect(handler, sender, e);
				});
			}

			public override void Invoke<TEventArgs>(EventHandler<TEventArgs> handler, object sender, TEventArgs e)
			{
				if (handler == null)
				{
					throw ExceptionBuilderBase.ArgumentNull("handler");
				}
				ThreadPool.QueueUserWorkItem(delegate
				{
					TryInvokeDirect(handler, sender, e);
				});
			}

			public override void InvokeWithContext(Delegate handler, object sender, EventArgs e, SynchronizationContext context, object state)
			{
				if ((object)handler == null)
				{
					throw ExceptionBuilderBase.ArgumentNull("handler");
				}
				if (context != null)
				{
					context.Post(delegate
					{
						TryInvokeDirect(handler, sender, e);
					}, state);
				}
				else
				{
					Invoke(handler, sender, e);
				}
			}

			public override void InvokeWithContext<TEventArgs>(EventHandler<TEventArgs> handler, object sender, TEventArgs e, SynchronizationContext context, object state)
			{
				if (handler == null)
				{
					throw ExceptionBuilderBase.ArgumentNull("handler");
				}
				if (context != null)
				{
					context.Post(delegate
					{
						TryInvokeDirect(handler, sender, e);
					}, state);
				}
				else
				{
					Invoke(handler, sender, e);
				}
			}
		}

		private CallbackManager _manager;

		protected CallbackManager Manager => _manager;

		public static CallbackDispatcher CreateSynchronousDispatcher(CallbackManager manager)
		{
			return new SynchronousCallbackDispatcher(manager);
		}

		public static CallbackDispatcher CreateAsynchronousDispatcher(CallbackManager manager)
		{
			return new AsynchronousCallbackDispatcher(manager);
		}

		protected CallbackDispatcher(CallbackManager manager)
		{
			if (manager == null)
			{
				throw ExceptionBuilderBase.ArgumentNull("manager");
			}
			_manager = manager;
		}

		public abstract void Invoke(Delegate handler, object sender, EventArgs e);

		public abstract void Invoke<TEventArgs>(EventHandler<TEventArgs> handler, object sender, TEventArgs e) where TEventArgs : EventArgs;

		public abstract void InvokeWithContext(Delegate handler, object sender, EventArgs e, SynchronizationContext context, object state);

		public abstract void InvokeWithContext<TEventArgs>(EventHandler<TEventArgs> handler, object sender, TEventArgs e, SynchronizationContext context, object state) where TEventArgs : EventArgs;

		protected void TryInvokeDirect(Delegate handler, object sender, EventArgs e)
		{
			if ((object)handler == null)
			{
				throw ExceptionBuilderBase.ArgumentNull("handler");
			}
			try
			{
				if (!Manager.IsDisposed)
				{
					object[] args = new object[2] { sender, e };
					handler.DynamicInvoke(args);
				}
			}
			catch
			{
			}
		}

		protected void TryInvokeDirect<TEventArgs>(EventHandler<TEventArgs> handler, object sender, TEventArgs e) where TEventArgs : EventArgs
		{
			if (handler == null)
			{
				throw ExceptionBuilderBase.ArgumentNull("handler");
			}
			try
			{
				if (!Manager.IsDisposed)
				{
					handler(sender, e);
				}
			}
			catch
			{
			}
		}
	}

	private class EventSynchronization
	{
		private const int DefaultReferenceCount = 1;

		private SynchronizationContext _context;

		private int _referenceCount;

		public SynchronizationContext Context => _context;

		public bool IsReferenced => _referenceCount > 0;

		public EventSynchronization(SynchronizationContext context)
		{
			if (context == null)
			{
				throw ExceptionBuilderBase.ArgumentNull("context");
			}
			_context = context;
			_referenceCount = 1;
		}

		public void AddReference()
		{
			_referenceCount++;
		}

		public void RemoveReference()
		{
			if (_referenceCount != 0)
			{
				_referenceCount--;
			}
		}
	}

	private const bool DefaultSynchronizeCallbacks = true;

	private EventHandlerList _events;

	private bool _ownEvents;

	private bool _isDisposed;

	private MultiKeyDictionary<object, Delegate, EventSynchronization> _synchronizationMap;

	private bool _synchronizeCallbacks;

	public bool IsDisposed => _isDisposed;

	[Obsolete("Use IsDisposed to achieve the same functionality.")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public bool IsDiposed => _isDisposed;

	public bool SynchronizeCallbacks
	{
		get
		{
			return _synchronizeCallbacks;
		}
		set
		{
			_synchronizeCallbacks = value;
		}
	}

	public CallbackManager()
		: this(new EventHandlerList(), ownEvents: true)
	{
	}

	public CallbackManager(EventHandlerList events)
		: this(events, ownEvents: false)
	{
	}

	private CallbackManager(EventHandlerList events, bool ownEvents)
	{
		if (events == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("events");
		}
		_events = events;
		_ownEvents = ownEvents;
		_synchronizationMap = new MultiKeyDictionary<object, Delegate, EventSynchronization>();
		_synchronizeCallbacks = true;
	}

	public void Dispose()
	{
		_isDisposed = true;
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing && _ownEvents && _events != null)
		{
			_events.Dispose();
			_events = null;
		}
	}

	public void AddEventHandler(object eventKey, Delegate value)
	{
		if (_events != null)
		{
			_events.AddHandler(eventKey, value);
			if (_synchronizationMap.ContainsKey(eventKey, value))
			{
				_synchronizationMap[eventKey, value].AddReference();
				return;
			}
			SynchronizationContext synchronizationContext = AsyncOperationManager.SynchronizationContext;
			EventSynchronization value2 = new EventSynchronization(synchronizationContext);
			_synchronizationMap.Add(eventKey, value, value2);
		}
	}

	public void RemoveEventHandler(object eventKey, Delegate value)
	{
		if (_events == null)
		{
			return;
		}
		_events.RemoveHandler(eventKey, value);
		if (_synchronizationMap.ContainsKey(eventKey, value))
		{
			EventSynchronization eventSynchronization = _synchronizationMap[eventKey, value];
			eventSynchronization.RemoveReference();
			if (!eventSynchronization.IsReferenced)
			{
				_synchronizationMap.Remove(eventKey, value);
			}
		}
	}

	public int GetHandlerCount(object eventKey)
	{
		int result = 0;
		if (_events != null && _events[eventKey] is MulticastDelegate multicastDelegate)
		{
			Delegate[] invocationList = multicastDelegate.GetInvocationList();
			if (invocationList != null)
			{
				result = invocationList.Length;
			}
		}
		return result;
	}

	public static void InvokeAsyncCallback(AsyncOperation operation, AsyncCallback callback, IAsyncResult result)
	{
		if (callback == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("callback");
		}
		SynchronizationContext synchronizationContext = GetSynchronizationContext(operation);
		if (synchronizationContext != null)
		{
			synchronizationContext.Send(delegate
			{
				TryInvokeAsyncCallbackDirect(callback, result);
			}, null);
		}
		else
		{
			TryInvokeAsyncCallbackDirect(callback, result);
		}
	}

	public static void InvokeAsyncCallbackAsync(AsyncOperation operation, AsyncCallback callback, IAsyncResult result)
	{
		if (callback == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("callback");
		}
		SynchronizationContext synchronizationContext = GetSynchronizationContext(operation);
		if (synchronizationContext != null)
		{
			synchronizationContext.Post(delegate
			{
				TryInvokeAsyncCallbackDirect(callback, result);
			}, null);
		}
		else
		{
			ThreadPool.QueueUserWorkItem(delegate
			{
				TryInvokeAsyncCallbackDirect(callback, result);
			});
		}
	}

	private static void TryInvokeAsyncCallbackDirect(AsyncCallback callback, IAsyncResult result)
	{
		if (callback == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("callback");
		}
		foreach (AsyncCallback callback2 in GetCallbacks<AsyncCallback>(callback))
		{
			try
			{
				callback2(result);
			}
			catch
			{
			}
		}
	}

	public static void RaiseGenericEvent<TEventArgs>(AsyncOperation operation, EventSynchronizationCallback<TEventArgs> callback, TEventArgs e) where TEventArgs : EventArgs
	{
		SynchronizationContext synchronizationContext = GetSynchronizationContext(operation);
		if (synchronizationContext != null)
		{
			synchronizationContext.Send(delegate
			{
				TryInvokeCallbackDirect(callback, e);
			}, null);
		}
		else
		{
			TryInvokeCallbackDirect(callback, e);
		}
	}

	public static void RaiseGenericEventAsync<TEventArgs>(AsyncOperation operation, EventSynchronizationCallback<TEventArgs> callback, TEventArgs e) where TEventArgs : EventArgs
	{
		SynchronizationContext synchronizationContext = GetSynchronizationContext(operation);
		if (synchronizationContext != null)
		{
			synchronizationContext.Post(delegate
			{
				TryInvokeCallbackDirect(callback, e);
			}, null);
		}
		else
		{
			ThreadPool.QueueUserWorkItem(delegate
			{
				TryInvokeCallbackDirect(callback, e);
			});
		}
	}

	private static void TryInvokeCallbackDirect<TEventArgs>(EventSynchronizationCallback<TEventArgs> callback, TEventArgs e) where TEventArgs : EventArgs
	{
		if (callback == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("callback");
		}
		foreach (EventSynchronizationCallback<TEventArgs> callback2 in GetCallbacks<EventSynchronizationCallback<TEventArgs>>(callback))
		{
			try
			{
				callback2(e);
			}
			catch
			{
			}
		}
	}

	public void RaiseEventDirect(object eventKey, object sender, EventArgs e)
	{
		if (_events != null)
		{
			Delegate obj = _events[eventKey];
			if ((object)obj != null)
			{
				CallbackDispatcher.CreateSynchronousDispatcher(this).Invoke(obj, sender, e);
			}
		}
	}

	public void RaiseGenericEventDirect<TEventArgs>(object eventKey, object sender, TEventArgs e) where TEventArgs : EventArgs
	{
		if (_events != null && _events[eventKey] is EventHandler<TEventArgs> handler)
		{
			CallbackDispatcher.CreateSynchronousDispatcher(this).Invoke(handler, sender, e);
		}
	}

	public void RaiseEvent(object eventKey, object sender, EventArgs e)
	{
		RaiseEventCore(CallbackDispatcher.CreateSynchronousDispatcher(this), eventKey, sender, e);
	}

	public void RaiseEventAsync(object eventKey, object sender, EventArgs e)
	{
		RaiseEventCore(CallbackDispatcher.CreateAsynchronousDispatcher(this), eventKey, sender, e);
	}

	private void RaiseEventCore(CallbackDispatcher dispatcher, object eventKey, object sender, EventArgs e)
	{
		if (dispatcher == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("dispatcher");
		}
		foreach (Delegate eventHandler in GetEventHandlers<Delegate>(eventKey))
		{
			if (SynchronizeCallbacks)
			{
				SynchronizationContext context = null;
				if (_synchronizationMap.ContainsKey(eventKey, eventHandler))
				{
					context = _synchronizationMap[eventKey, eventHandler].Context;
				}
				dispatcher.InvokeWithContext(eventHandler, sender, e, context, null);
			}
			else
			{
				dispatcher.Invoke(eventHandler, sender, e);
			}
		}
	}

	public void RaiseGenericEvent<TEventArgs>(object eventKey, object sender, TEventArgs e) where TEventArgs : EventArgs
	{
		RaiseGenericEventCore(CallbackDispatcher.CreateSynchronousDispatcher(this), eventKey, sender, e);
	}

	public void RaiseGenericEventAsync<TEventArgs>(object eventKey, object sender, TEventArgs e) where TEventArgs : EventArgs
	{
		RaiseGenericEventCore(CallbackDispatcher.CreateAsynchronousDispatcher(this), eventKey, sender, e);
	}

	private void RaiseGenericEventCore<TEventArgs>(CallbackDispatcher dispatcher, object eventKey, object sender, TEventArgs e) where TEventArgs : EventArgs
	{
		if (dispatcher == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("dispatcher");
		}
		foreach (EventHandler<TEventArgs> eventHandler in GetEventHandlers<EventHandler<TEventArgs>>(eventKey))
		{
			if (SynchronizeCallbacks)
			{
				SynchronizationContext context = null;
				if (_synchronizationMap.ContainsKey(eventKey, eventHandler))
				{
					context = _synchronizationMap[eventKey, eventHandler].Context;
				}
				dispatcher.InvokeWithContext(eventHandler, sender, e, context, null);
			}
			else
			{
				dispatcher.Invoke(eventHandler, sender, e);
			}
		}
	}

	private IEnumerable<TDelegate> GetEventHandlers<TDelegate>(object eventKey) where TDelegate : class
	{
		MulticastDelegate callbacks = null;
		if (_events != null)
		{
			callbacks = _events[eventKey] as MulticastDelegate;
		}
		return GetCallbacks<TDelegate>(callbacks);
	}

	private static IEnumerable<TDelegate> GetCallbacks<TDelegate>(MulticastDelegate callbacks) where TDelegate : class
	{
		if ((object)callbacks == null)
		{
			yield break;
		}
		try
		{
			Delegate[] invocationList = callbacks.GetInvocationList();
			foreach (Delegate callback in invocationList)
			{
				if (callback is TDelegate typedCallback)
				{
					yield return typedCallback;
				}
			}
		}
		finally
		{
		}
	}

	private static SynchronizationContext GetSynchronizationContext(AsyncOperation operation)
	{
		SynchronizationContext result = null;
		if (operation != null)
		{
			result = operation.SynchronizationContext;
		}
		return result;
	}
}
