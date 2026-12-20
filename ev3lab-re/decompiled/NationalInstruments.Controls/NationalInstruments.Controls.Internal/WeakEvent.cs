using System;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Controls.Primitives.Regions;

namespace NationalInstruments.Controls.Internal;

internal abstract class WeakEvent
{
	protected interface IWeakEventManager<TSource>
	{
		void AddListener(TSource source, IWeakEventListener listener);

		void RemoveListener(TSource source, IWeakEventListener listener);
	}

	private sealed class WeakEventListener<TSource, TEventArgs> : IWeakEventListener, IWeakEventListener<TSource> where TEventArgs : EventArgs
	{
		private readonly IWeakEventManager<TSource> _manager;

		private readonly EventHandler<TEventArgs> _handler;

		public WeakEventListener(IWeakEventManager<TSource> manager, EventHandler<TEventArgs> handler)
		{
			_manager = manager;
			_handler = handler;
		}

		public void Add(TSource source)
		{
			if (source != null)
			{
				_manager.AddListener(source, this);
			}
		}

		public void Remove(TSource source)
		{
			if (source != null)
			{
				_manager.RemoveListener(source, this);
			}
		}

		public void Replace(TSource oldSource, TSource newSource)
		{
			Remove(oldSource);
			Add(newSource);
		}

		public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
		{
			if ((object)managerType == _manager.GetType())
			{
				_handler(sender, e.AssertType<TEventArgs>(new string[0]));
			}
			return true;
		}
	}

	private class BoundWeakEventListener<TSource> : IDisposable where TSource : class
	{
		private readonly IWeakEventListener<TSource> _listener;

		private TSource _source;

		public BoundWeakEventListener(IWeakEventListener<TSource> listener, TSource source)
		{
			_listener = listener;
			_source = source;
			_listener.Add(_source);
		}

		public void Dispose()
		{
			_listener.Remove(_source);
			_source = null;
		}
	}

	private sealed class ScaleInvalidatedEventManager : System.Windows.WeakEventManager, IWeakEventManager<IScale>
	{
		public static ScaleInvalidatedEventManager Current
		{
			get
			{
				WeakEventManager weakEventManager = WeakEventManager.GetCurrentManager(typeof(ScaleInvalidatedEventManager));
				if (weakEventManager == null)
				{
					weakEventManager = new ScaleInvalidatedEventManager();
					WeakEventManager.SetCurrentManager(typeof(ScaleInvalidatedEventManager), weakEventManager);
				}
				return (ScaleInvalidatedEventManager)weakEventManager;
			}
		}

		private ScaleInvalidatedEventManager()
		{
		}

		public void AddListener(IScale sender, IWeakEventListener listener)
		{
			ProtectedAddListener(sender, listener);
		}

		public void RemoveListener(IScale sender, IWeakEventListener listener)
		{
			ProtectedRemoveListener(sender, listener);
		}

		protected override void StartListening(object source)
		{
			source.AssertType<IScale>(new string[0]).Invalidated += DeliverEvent;
		}

		protected override void StopListening(object source)
		{
			source.AssertType<IScale>(new string[0]).Invalidated -= DeliverEvent;
		}
	}

	private sealed class DataMapperChangedEventManager : System.Windows.WeakEventManager, IWeakEventManager<IDataMapper>
	{
		public static DataMapperChangedEventManager Current
		{
			get
			{
				WeakEventManager weakEventManager = WeakEventManager.GetCurrentManager(typeof(DataMapperChangedEventManager));
				if (weakEventManager == null)
				{
					weakEventManager = new DataMapperChangedEventManager();
					WeakEventManager.SetCurrentManager(typeof(DataMapperChangedEventManager), weakEventManager);
				}
				return (DataMapperChangedEventManager)weakEventManager;
			}
		}

		private DataMapperChangedEventManager()
		{
		}

		public void AddListener(IDataMapper sender, IWeakEventListener listener)
		{
			ProtectedAddListener(sender, listener);
		}

		public void RemoveListener(IDataMapper sender, IWeakEventListener listener)
		{
			ProtectedRemoveListener(sender, listener);
		}

		protected override void StartListening(object source)
		{
			source.AssertType<IDataMapper>(new string[0]).DataMapperChanged += DeliverEvent;
		}

		protected override void StopListening(object source)
		{
			source.AssertType<IDataMapper>(new string[0]).DataMapperChanged -= DeliverEvent;
		}
	}

	private sealed class CollectionChangedEventManager : System.Windows.WeakEventManager, IWeakEventManager<INotifyCollectionChanged>
	{
		public static CollectionChangedEventManager Current
		{
			get
			{
				WeakEventManager weakEventManager = WeakEventManager.GetCurrentManager(typeof(CollectionChangedEventManager));
				if (weakEventManager == null)
				{
					weakEventManager = new CollectionChangedEventManager();
					WeakEventManager.SetCurrentManager(typeof(CollectionChangedEventManager), weakEventManager);
				}
				return (CollectionChangedEventManager)weakEventManager;
			}
		}

		private CollectionChangedEventManager()
		{
		}

		public void AddListener(INotifyCollectionChanged sender, IWeakEventListener listener)
		{
			ProtectedAddListener(sender, listener);
		}

		public void RemoveListener(INotifyCollectionChanged sender, IWeakEventListener listener)
		{
			ProtectedRemoveListener(sender, listener);
		}

		protected override void StartListening(object source)
		{
			source.AssertType<INotifyCollectionChanged>(new string[0]).CollectionChanged += DeliverEvent;
		}

		protected override void StopListening(object source)
		{
			source.AssertType<INotifyCollectionChanged>(new string[0]).CollectionChanged -= DeliverEvent;
		}
	}

	private sealed class CollectionChangingEventManager : System.Windows.WeakEventManager, IWeakEventManager<INotifyCollectionChanging>
	{
		public static CollectionChangingEventManager Current
		{
			get
			{
				WeakEventManager weakEventManager = WeakEventManager.GetCurrentManager(typeof(CollectionChangingEventManager));
				if (weakEventManager == null)
				{
					weakEventManager = new CollectionChangingEventManager();
					WeakEventManager.SetCurrentManager(typeof(CollectionChangingEventManager), weakEventManager);
				}
				return (CollectionChangingEventManager)weakEventManager;
			}
		}

		private CollectionChangingEventManager()
		{
		}

		public void AddListener(INotifyCollectionChanging sender, IWeakEventListener listener)
		{
			ProtectedAddListener(sender, listener);
		}

		public void RemoveListener(INotifyCollectionChanging sender, IWeakEventListener listener)
		{
			ProtectedRemoveListener(sender, listener);
		}

		protected override void StartListening(object source)
		{
			source.AssertType<INotifyCollectionChanging>(new string[0]).CollectionChanging += DeliverEvent;
		}

		protected override void StopListening(object source)
		{
			source.AssertType<INotifyCollectionChanging>(new string[0]).CollectionChanging -= DeliverEvent;
		}
	}

	private sealed class RegionLayoutSettingsProviderInvalidatedEventManager : System.Windows.WeakEventManager, IWeakEventManager<IRegionLayoutSettingsProvider>
	{
		public static RegionLayoutSettingsProviderInvalidatedEventManager Current
		{
			get
			{
				WeakEventManager weakEventManager = WeakEventManager.GetCurrentManager(typeof(RegionLayoutSettingsProviderInvalidatedEventManager));
				if (weakEventManager == null)
				{
					weakEventManager = new RegionLayoutSettingsProviderInvalidatedEventManager();
					WeakEventManager.SetCurrentManager(typeof(RegionLayoutSettingsProviderInvalidatedEventManager), weakEventManager);
				}
				return (RegionLayoutSettingsProviderInvalidatedEventManager)weakEventManager;
			}
		}

		private RegionLayoutSettingsProviderInvalidatedEventManager()
		{
		}

		public void AddListener(IRegionLayoutSettingsProvider sender, IWeakEventListener listener)
		{
			ProtectedAddListener(sender, listener);
		}

		public void RemoveListener(IRegionLayoutSettingsProvider sender, IWeakEventListener listener)
		{
			ProtectedRemoveListener(sender, listener);
		}

		protected override void StartListening(object source)
		{
			source.AssertType<IRegionLayoutSettingsProvider>(new string[0]).Invalidated += DeliverEvent;
		}

		protected override void StopListening(object source)
		{
			source.AssertType<IRegionLayoutSettingsProvider>(new string[0]).Invalidated -= DeliverEvent;
		}
	}

	private sealed class DispatcherTimerTickEventManager : System.Windows.WeakEventManager, IWeakEventManager<DispatcherTimer>
	{
		public static DispatcherTimerTickEventManager Current
		{
			get
			{
				WeakEventManager weakEventManager = WeakEventManager.GetCurrentManager(typeof(DispatcherTimerTickEventManager));
				if (weakEventManager == null)
				{
					weakEventManager = new DispatcherTimerTickEventManager();
					WeakEventManager.SetCurrentManager(typeof(DispatcherTimerTickEventManager), weakEventManager);
				}
				return (DispatcherTimerTickEventManager)weakEventManager;
			}
		}

		private DispatcherTimerTickEventManager()
		{
		}

		public void AddListener(DispatcherTimer sender, IWeakEventListener listener)
		{
			ProtectedAddListener(sender, listener);
		}

		public void RemoveListener(DispatcherTimer sender, IWeakEventListener listener)
		{
			ProtectedRemoveListener(sender, listener);
		}

		protected override void StartListening(object source)
		{
			source.AssertType<DispatcherTimer>(new string[0]).Tick += DeliverEvent;
		}

		protected override void StopListening(object source)
		{
			source.AssertType<DispatcherTimer>(new string[0]).Tick -= DeliverEvent;
		}
	}

	private sealed class CompositionTargetRenderingEventManager : System.Windows.WeakEventManager, IWeakEventManager<object>
	{
		public static CompositionTargetRenderingEventManager Current
		{
			get
			{
				WeakEventManager weakEventManager = WeakEventManager.GetCurrentManager(typeof(CompositionTargetRenderingEventManager));
				if (weakEventManager == null)
				{
					weakEventManager = new CompositionTargetRenderingEventManager();
					WeakEventManager.SetCurrentManager(typeof(CompositionTargetRenderingEventManager), weakEventManager);
				}
				return (CompositionTargetRenderingEventManager)weakEventManager;
			}
		}

		private CompositionTargetRenderingEventManager()
		{
		}

		public void AddListener(object sender, IWeakEventListener listener)
		{
			ProtectedAddListener(sender, listener);
		}

		public void RemoveListener(object sender, IWeakEventListener listener)
		{
			ProtectedRemoveListener(sender, listener);
		}

		protected override void StartListening(object source)
		{
			CompositionTarget.Rendering += DeliverEvent;
		}

		protected override void StopListening(object source)
		{
			CompositionTarget.Rendering -= DeliverEvent;
		}
	}

	public static IDisposable CreateCompositionTargetRenderingListener(EventHandler<EventArgs> handler)
	{
		object dispatcher = ((DependencyObject)Application.Current.RootVisual).Dispatcher;
		return CreateCompositionTargetRenderingListener(handler, dispatcher);
	}

	public static IDisposable BindToSource<TSource>(IWeakEventListener<TSource> listener, TSource source) where TSource : class
	{
		return new BoundWeakEventListener<TSource>(listener, source);
	}

	protected static IWeakEventListener<TSource> CreateListener<TSource, TEventArgs>(IWeakEventManager<TSource> manager, EventHandler<TEventArgs> handler) where TEventArgs : EventArgs
	{
		return new WeakEventListener<TSource, TEventArgs>(manager, handler);
	}

	protected static IDisposable CreateStaticListener<TEventArgs>(IWeakEventManager<object> manager, EventHandler<TEventArgs> handler, object source) where TEventArgs : EventArgs
	{
		IWeakEventListener<object> listener = CreateListener(manager, handler);
		return BindToSource(listener, source);
	}

	public static IWeakEventListener<IScale> CreateScaleInvalidatedListener(EventHandler<EventArgs> handler)
	{
		return CreateListener(ScaleInvalidatedEventManager.Current, handler);
	}

	public static IWeakEventListener<IDataMapper> CreateDataMapperChangedListener(EventHandler<DataMapperChangedEventArgs> handler)
	{
		return CreateListener(DataMapperChangedEventManager.Current, handler);
	}

	public static IWeakEventListener<INotifyCollectionChanged> CreateCollectionChangedListener(EventHandler<NotifyCollectionChangedEventArgs> handler)
	{
		return CreateListener(CollectionChangedEventManager.Current, handler);
	}

	public static IWeakEventListener<INotifyCollectionChanging> CreateCollectionChangingListener(EventHandler<NotifyCollectionChangingEventArgs> handler)
	{
		return CreateListener(CollectionChangingEventManager.Current, handler);
	}

	public static IWeakEventListener<IRegionLayoutSettingsProvider> CreateRegionLayoutSettingsProviderInvalidatedListener(EventHandler<RegionLayoutInvalidatedEventArgs> handler)
	{
		return CreateListener(RegionLayoutSettingsProviderInvalidatedEventManager.Current, handler);
	}

	public static IWeakEventListener<DispatcherTimer> CreateDispatcherTimerTickListener(EventHandler<EventArgs> handler)
	{
		return CreateListener(DispatcherTimerTickEventManager.Current, handler);
	}

	private static IDisposable CreateCompositionTargetRenderingListener(EventHandler<EventArgs> handler, object source)
	{
		return CreateStaticListener(CompositionTargetRenderingEventManager.Current, handler, source);
	}
}
