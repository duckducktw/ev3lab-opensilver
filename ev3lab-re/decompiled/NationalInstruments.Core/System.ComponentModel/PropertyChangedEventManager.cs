using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace System.ComponentModel;

public class PropertyChangedEventManager : WeakEventManager
{

	private object _managerLock = new object();
	private object _cleanUpScheduledLock = new object();
	private static readonly Dictionary<Type, WeakEventManager> _managers = new Dictionary<Type, WeakEventManager>();
	private readonly Dictionary<WeakReference, List<WeakReference>> _sourceToTargetMap = new Dictionary<WeakReference, List<WeakReference>>();
	private readonly Dictionary<int, List<WeakReference>> _hashToWeakReference = new Dictionary<int, List<WeakReference>>();
	private bool _cleanUpScheduled;
	protected delegate IWeakEventListener GetListenerFromEventTarget<TTargetType>(TTargetType target, EventArgs e);

	private class PropertyChangedTarget : IWeakEventListener
	{
		public WeakReference Target { get; private set; }

		public string PropertyName { get; private set; }

		public PropertyChangedTarget(IWeakEventListener target, string propertyName)
		{
			Target = new WeakReference(target);
			PropertyName = propertyName;
		}

		public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
		{
			bool result = false;
			if (Target.IsAlive && Target.Target is IWeakEventListener weakEventListener)
			{
				result = weakEventListener.ReceiveWeakEvent(managerType, sender, e);
			}
			return result;
		}
	}

	private readonly Dictionary<WeakReference, List<PropertyChangedTarget>> _sourceToTargets = new Dictionary<WeakReference, List<PropertyChangedTarget>>();

	private static PropertyChangedEventManager Current
	{
		get
		{
			WeakEventManager weakEventManager = WeakEventManager.GetCurrentManager(typeof(PropertyChangedEventManager));
			if (weakEventManager == null)
			{
				weakEventManager = new PropertyChangedEventManager();
				WeakEventManager.SetCurrentManager(typeof(PropertyChangedEventManager), weakEventManager);
			}
			return (PropertyChangedEventManager)weakEventManager;
		}
	}

	public static void AddListener(INotifyPropertyChanged sender, IWeakEventListener listener, string propertyName)
	{
		if (listener == null)
		{
			throw new ArgumentNullException("listener");
		}
		if (propertyName == null)
		{
			throw new ArgumentNullException(propertyName);
		}
		if (sender == null)
		{
			return;
		}
		// OpenSilver port: store PropertyChangedTarget in _sourceToTargets (strong ref to wrapper, weak ref to listener)
		// instead of base.ProtectedAddListener which only holds a WeakReference to the temporary PropertyChangedTarget.
		PropertyChangedEventManager current = Current;
		if (current.AddListenerToSourceToTargetMap(sender, new PropertyChangedTarget(listener, propertyName)))
		{
			current.StartListening(sender);
		}
	}

	public static void RemoveListener(INotifyPropertyChanged sender, IWeakEventListener listener, string propertyName)
	{
		if (listener == null)
		{
			throw new ArgumentNullException("listener");
		}
		if (sender == null)
		{
			return;
		}
		PropertyChangedEventManager current = Current;
		if (current.RemoveListenerFromMap(sender, new PropertyChangedTarget(listener, propertyName)))
		{
			current.StopListening(sender);
		}
	}

	protected override void StartListening(object source)
	{
		if (source is INotifyPropertyChanged notifyPropertyChanged)
		{
			notifyPropertyChanged.PropertyChanged += OnPropertyChanged;
		}
	}

	protected override void StopListening(object source)
	{
		if (source is INotifyPropertyChanged notifyPropertyChanged)
		{
			notifyPropertyChanged.PropertyChanged -= OnPropertyChanged;
		}
	}

	private bool AddListenerToSourceToTargetMap(object source, IWeakEventListener listener)
	{
		PropertyChangedTarget target = listener as PropertyChangedTarget;
		return AddTargetToSourceToTargetMapAcquiresLock(source, target, _sourceToTargets) == 1;
	}

	private bool RemoveListenerFromMap(object source, IWeakEventListener listener)
	{
		return RemoveListenerFromTargetMapAcquiresLock(source, listener, _sourceToTargets, IsPropertyChangedTargetToRemove) == 0;
	}

	private void DeliverEventToListeners(object source, EventArgs e)
	{
		DeliverEventToListenersAcquiresLock(source, e, _sourceToTargets, GetListenerFromPropertyChangedTarget);
	}

	private bool PurgeSourceToTargetMap()
	{
		return PurgeDeadItemsFromMapAcquiresLock(_sourceToTargets, IsPropertyChangedTargetDead);
	}

	private static bool IsPropertyChangedTargetDead(PropertyChangedTarget propertyChangedTarget)
	{
		return !propertyChangedTarget.Target.IsAlive;
	}

	private bool IsPropertyChangedTargetToRemove(KeyValuePair<PropertyChangedTarget, IWeakEventListener> targetPair)
	{
		PropertyChangedTarget propertyChangedTarget = targetPair.Value as PropertyChangedTarget;
		IWeakEventListener objB = propertyChangedTarget.Target.Target as IWeakEventListener;
		PropertyChangedTarget key = targetPair.Key;
		bool flag = object.ReferenceEquals(key.Target.Target, objB);
		string propertyName = propertyChangedTarget.PropertyName;
		if (flag && propertyName == null)
		{
			throw new ArgumentNullException(propertyName);
		}
		bool result = string.Compare(key.PropertyName, propertyName, StringComparison.OrdinalIgnoreCase) == 0;
		if (flag)
		{
			return result;
		}
		return false;
	}

	private static IWeakEventListener GetListenerFromPropertyChangedTarget(PropertyChangedTarget target, EventArgs e)
	{
		IWeakEventListener result = null;
		if (target.Target.IsAlive && e is PropertyChangedEventArgs e2)
		{
			string propertyName = e2.PropertyName;
			if (string.IsNullOrEmpty(propertyName) || string.IsNullOrEmpty(target.PropertyName) || string.Compare(target.PropertyName, propertyName, StringComparison.OrdinalIgnoreCase) == 0)
			{
				result = target.Target.Target as IWeakEventListener;
			}
		}
		return result;
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		DeliverEventToListeners(sender, e);
	}


	protected bool PurgeDeadItemsFromMapAcquiresLock<TTargetType>(Dictionary<WeakReference, List<TTargetType>> sourcesToListenersMap, Predicate<TTargetType> isDead)
	{
		lock (_managerLock)
		{
			List<int> list = new List<int>();
			List<WeakReference> list2 = null;
			foreach (KeyValuePair<int, List<WeakReference>> item2 in _hashToWeakReference)
			{
				list2 = item2.Value.Where((WeakReference wr) => !wr.IsAlive).ToList();
				if (Enumerable.Count(list2) == item2.Value.Count)
				{
					list.Add(item2.Key);
					continue;
				}
				foreach (WeakReference item3 in list2)
				{
					item2.Value.Remove(item3);
				}
				if (item2.Value.Count == 0)
				{
					list.Add(item2.Key);
				}
			}
			foreach (int item4 in list)
			{
				_hashToWeakReference.Remove(item4);
			}
			bool result = false;
			list2 = sourcesToListenersMap.Keys.Where((WeakReference weakReference) => !weakReference.IsAlive).ToList();
			foreach (WeakReference item5 in list2)
			{
				sourcesToListenersMap.Remove(item5);
				result = true;
			}
			list2.Clear();
			foreach (KeyValuePair<WeakReference, List<TTargetType>> item6 in sourcesToListenersMap)
			{
				object target = item6.Key.Target;
				if (item6.Key.IsAlive)
				{
					List<TTargetType> value = item6.Value;
					TTargetType[] array = value.Where((TTargetType obj) => isDead(obj)).ToArray();
					TTargetType[] array2 = array;
					foreach (TTargetType item in array2)
					{
						value.Remove(item);
						result = true;
					}
					if (value.Count == 0)
					{
						list2.Add(item6.Key);
						StopListening(target);
					}
				}
				else
				{
					list2.Add(item6.Key);
				}
			}
			foreach (WeakReference item7 in list2)
			{
				sourcesToListenersMap.Remove(item7);
			}
			list.Clear();
			foreach (KeyValuePair<int, List<WeakReference>> item8 in _hashToWeakReference)
			{
				foreach (WeakReference item9 in list2)
				{
					item8.Value.Remove(item9);
					if (item8.Value.Count == 0)
					{
						list.Add(item8.Key);
					}
				}
			}
			foreach (int item10 in list)
			{
				_hashToWeakReference.Remove(item10);
			}
			return result;
		}
	}

	protected int RemoveListenerFromTargetMapAcquiresLock<TTargetType>(object source, IWeakEventListener listener, Dictionary<WeakReference, List<TTargetType>> sourcesToListenersMap, Predicate<KeyValuePair<TTargetType, IWeakEventListener>> shouldRemoveTarget)
	{
		lock (_managerLock)
		{
			List<TTargetType> list = FindTargetListReturnedListNeedsLock(source, sourcesToListenersMap);
			int num = -1;
			if (list != null)
			{
				TTargetType val = list.FirstOrDefault((TTargetType t) => shouldRemoveTarget(new KeyValuePair<TTargetType, IWeakEventListener>(t, listener)));
				if (val != null)
				{
					list.Remove(val);
				}
				num = list.Count;
			}
			if (num == 0)
			{
				WeakReference weakReference = FindWeakReferenceToSourceCallerNeedsLock(source);
				sourcesToListenersMap.Remove(weakReference);
				int hashCode = source.GetHashCode();
				_hashToWeakReference[hashCode].Remove(weakReference);
				if (_hashToWeakReference[hashCode].Count == 0)
				{
					_hashToWeakReference.Remove(hashCode);
				}
			}
			return num;
		}
	}

	protected int AddTargetToSourceToTargetMapAcquiresLock<TTargetType>(object source, TTargetType target, Dictionary<WeakReference, List<TTargetType>> sourcesToListenersMap)
	{
		lock (_managerLock)
		{
			WeakReference weakReference = null;
			bool flag = false;
			int hashCode = source.GetHashCode();
			if (_hashToWeakReference.TryGetValue(hashCode, out var value))
			{
				weakReference = value.FirstOrDefault((WeakReference s) => object.ReferenceEquals(s.Target, source));
				if (weakReference == null)
				{
					weakReference = new WeakReference(source);
					_hashToWeakReference[hashCode].Add(weakReference);
					flag = true;
				}
			}
			else
			{
				weakReference = new WeakReference(source);
				List<WeakReference> list = new List<WeakReference>();
				list.Add(weakReference);
				_hashToWeakReference.Add(hashCode, list);
				flag = true;
			}
			List<TTargetType> list2 = null;
			if (flag)
			{
				list2 = new List<TTargetType>();
				sourcesToListenersMap.Add(weakReference, list2);
			}
			else
			{
				list2 = sourcesToListenersMap[weakReference];
			}
			list2.Add(target);
			return list2.Count;
		}
	}

	protected void DeliverEventToListenersAcquiresLock<TTargetType>(object source, EventArgs e, Dictionary<WeakReference, List<TTargetType>> sourcesToListenersMap, GetListenerFromEventTarget<TTargetType> getListener)
	{
		TTargetType[] array = null;
		lock (_managerLock)
		{
			List<TTargetType> list = FindTargetListReturnedListNeedsLock(source, sourcesToListenersMap);
			if (list != null)
			{
				array = list.ToArray();
			}
		}
		if (array != null)
		{
			TTargetType[] array2 = array;
			foreach (TTargetType target in array2)
			{
				getListener(target, e)?.ReceiveWeakEvent(((object)this).GetType(), source, e);
			}
		}
	}

	private List<TTargetType> FindTargetListReturnedListNeedsLock<TTargetType>(object source, Dictionary<WeakReference, List<TTargetType>> sourcesToListenersMap)
	{
		lock (_managerLock)
		{
			WeakReference weakReference = FindWeakReferenceToSourceCallerNeedsLock(source);
			List<TTargetType> value = null;
			if (weakReference != null)
			{
				sourcesToListenersMap.TryGetValue(weakReference, out value);
			}
			return value;
		}
	}

	private WeakReference FindWeakReferenceToSourceCallerNeedsLock(object source)
	{
		WeakReference result = null;
		if (source != null && _hashToWeakReference.TryGetValue(source.GetHashCode(), out var value))
		{
			result = value.FirstOrDefault((WeakReference s) => object.ReferenceEquals(s.Target, source));
		}
		return result;
	}

	private static bool IsWeakReferenceTargetDead(WeakReference weakReference)
	{
		return !weakReference.IsAlive;
	}

	private bool IsTargetToRemove(KeyValuePair<WeakReference, IWeakEventListener> targetPair)
	{
		return object.ReferenceEquals(targetPair.Key.Target, targetPair.Value);
	}
}
