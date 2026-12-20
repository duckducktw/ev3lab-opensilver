using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Markup;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

[ContentProperty("SourceCollection")]
public sealed class CollectionViewSynchronizer : DependencyObject, IFreezable
{
	private static readonly Func<object, object> _identityConverter;

	private ICollectionView _sourceCollectionView;

	private IWeakEventListener<INotifyCollectionChanged> _privateBackingFieldForProperty_SourceViewListener;

	public static readonly DependencyProperty SourceFactoryProperty;

	public static readonly DependencyProperty SourceCollectionProperty;

	public static readonly DependencyProperty TargetCollectionProperty;

	public static readonly DependencyProperty ItemConverterProperty;

	private bool _privateBackingFieldForProperty_SourceFactory_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_SourceCollection_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_TargetCollection_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_ItemConverter_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_IsFrozen;

	private EventHandler _privateBackingFieldForEvent_SubpropertyChanged;

	private IWeakEventListener<INotifyCollectionChanged> SourceViewListener
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_SourceViewListener, null))
			{
				SourceViewListener = WeakEvent.CreateCollectionChangedListener(SourceViewChanged);
			}
			return _privateBackingFieldForProperty_SourceViewListener;
		}
		set
		{
			if (!EqualityComparer<IWeakEventListener<INotifyCollectionChanged>>.Default.Equals(_privateBackingFieldForProperty_SourceViewListener, value))
			{
				_privateBackingFieldForProperty_SourceViewListener = value;
			}
		}
	}

	public ICollectionViewFactory SourceFactory
	{
		get
		{
			return (ICollectionViewFactory)((DependencyObject)this).GetValue(SourceFactoryProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SourceFactoryProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Purpose of type is to synchronize items in two collections.")]
	public ICollectionView SourceCollection
	{
		get
		{
			return (ICollectionView)((DependencyObject)this).GetValue(SourceCollectionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SourceCollectionProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Purpose of type is to synchronize items in two collections.")]
	public IList TargetCollection
	{
		get
		{
			return (IList)((DependencyObject)this).GetValue(TargetCollectionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TargetCollectionProperty, (object)value);
		}
	}

	public Func<object, object> ItemConverter
	{
		get
		{
			return (Func<object, object>)((DependencyObject)this).GetValue(ItemConverterProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ItemConverterProperty, (object)value);
		}
	}

	public bool IsFrozen => _privateBackingFieldForProperty_IsFrozen;

	event EventHandler IFreezable.SubpropertyChanged
	{
		add
		{
			if (!IsFrozen)
			{
				_privateBackingFieldForEvent_SubpropertyChanged = (EventHandler)Delegate.Combine(_privateBackingFieldForEvent_SubpropertyChanged, value);
			}
		}
		remove
		{
			if (!IsFrozen)
			{
				_privateBackingFieldForEvent_SubpropertyChanged = (EventHandler)Delegate.Remove(_privateBackingFieldForEvent_SubpropertyChanged, value);
			}
		}
	}

	private void SynchronizeTargetOnReset(ICollectionView sourceView, IList targetList)
	{
		if (targetList != null)
		{
			targetList.Clear();
			SynchronizeTargetOnItemChange(ItemConverter, null, sourceView, 0, targetList);
		}
	}

	private static void SynchronizeTargetOnItemChange(Func<object, object> itemConverter, IEnumerable oldItems, IEnumerable newItems, int newItemsIndex, IList targetList)
	{
		if (targetList == null)
		{
			return;
		}
		if (itemConverter == null)
		{
			itemConverter = _identityConverter;
		}
		IList list = new List<object>();
		if (newItems != null)
		{
			foreach (object newItem in newItems)
			{
				object value = itemConverter(newItem);
				list.Add(value);
			}
		}
		if (oldItems != null)
		{
			foreach (object oldItem in oldItems)
			{
				object value2 = itemConverter(oldItem);
				int num = list.IndexOf(value2);
				if (num >= 0)
				{
					list.RemoveAt(num);
				}
				else
				{
					targetList.Remove(value2);
				}
			}
		}
		int num2 = newItemsIndex;
		foreach (object item in list)
		{
			targetList.Insert(num2, item);
			num2++;
		}
	}

	private void SourceViewChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		IList targetCollection = TargetCollection;
		if (e.Action == NotifyCollectionChangedAction.Reset)
		{
			SynchronizeTargetOnReset(_sourceCollectionView, targetCollection);
			return;
		}
		IList oldItems = e.OldItems;
		IList newItems = e.NewItems;
		int num = e.NewStartingIndex;
		if (newItems != null && newItems.Count > 0 && num < 0)
		{
			num = _sourceCollectionView.IndexOf(newItems[0]);
		}
		SynchronizeTargetOnItemChange(ItemConverter, oldItems, newItems, num, targetCollection);
	}

	private void UpdateListenersForNewSource()
	{
		SourceViewListener.Remove(_sourceCollectionView);
		_sourceCollectionView = null;
		_sourceCollectionView = SourceCollection ?? SourceFactory.GetValueOrDefault((ICollectionViewFactory factory) => factory.CreateView());
		SourceViewListener.Add(_sourceCollectionView);
		IList targetCollection = TargetCollection;
		SynchronizeTargetOnReset(_sourceCollectionView, targetCollection);
	}

	private void OnSourceFactoryChanged()
	{
		if (SourceCollection == null)
		{
			UpdateListenersForNewSource();
		}
	}

	private void OnSourceCollectionChanged()
	{
		UpdateListenersForNewSource();
	}

	private void OnTargetCollectionChanged(IList oldTargetList, IList newTargetList)
	{
		if (!object.ReferenceEquals(oldTargetList, newTargetList))
		{
			SynchronizeTargetOnReset(null, oldTargetList);
			SynchronizeTargetOnReset(_sourceCollectionView, newTargetList);
		}
	}

	private void OnItemConverterChanged()
	{
		SynchronizeTargetOnReset(_sourceCollectionView, TargetCollection);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static CollectionViewSynchronizer()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected Obj, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		_identityConverter = (object o) => o;
		SourceFactoryProperty = DependencyProperty.Register("SourceFactory", typeof(ICollectionViewFactory), typeof(CollectionViewSynchronizer), new PropertyMetadata((object)null, (PropertyChangedCallback)SourceFactoryChangedShim));
		SourceCollectionProperty = DependencyProperty.Register("SourceCollection", typeof(ICollectionView), typeof(CollectionViewSynchronizer), new PropertyMetadata((object)null, (PropertyChangedCallback)SourceCollectionChangedShim));
		TargetCollectionProperty = DependencyProperty.Register("TargetCollection", typeof(IList), typeof(CollectionViewSynchronizer), new PropertyMetadata((object)null, (PropertyChangedCallback)TargetCollectionChangedShim));
		ItemConverterProperty = DependencyProperty.Register("ItemConverter", typeof(Func<object, object>), typeof(CollectionViewSynchronizer), new PropertyMetadata((object)null, (PropertyChangedCallback)ItemConverterChangedShim));
	}

	private static void SourceFactoryChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		CollectionViewSynchronizer collectionViewSynchronizer = (CollectionViewSynchronizer)(object)d;
		if (!collectionViewSynchronizer._privateBackingFieldForProperty_SourceFactory_RevertingDependencyPropertyChange_SL)
		{
			if (collectionViewSynchronizer.IsFrozen)
			{
				collectionViewSynchronizer._privateBackingFieldForProperty_SourceFactory_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)collectionViewSynchronizer).SetValue(SourceFactoryProperty, e.OldValue);
				collectionViewSynchronizer._privateBackingFieldForProperty_SourceFactory_RevertingDependencyPropertyChange_SL = false;
				collectionViewSynchronizer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", collectionViewSynchronizer);
			}
			e.OldValue.SafeSubpropertyChanged(collectionViewSynchronizer.SourceFactorySubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(collectionViewSynchronizer.SourceFactorySubpropertyChanged_SL, subscribe: true);
			collectionViewSynchronizer.OnSourceFactoryChanged();
			collectionViewSynchronizer.OnSubpropertyChanged();
		}
	}

	private void SourceFactorySubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSourceFactoryChanged();
		OnSubpropertyChanged();
	}

	private static void SourceCollectionChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		CollectionViewSynchronizer collectionViewSynchronizer = (CollectionViewSynchronizer)(object)d;
		if (!collectionViewSynchronizer._privateBackingFieldForProperty_SourceCollection_RevertingDependencyPropertyChange_SL)
		{
			if (collectionViewSynchronizer.IsFrozen)
			{
				collectionViewSynchronizer._privateBackingFieldForProperty_SourceCollection_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)collectionViewSynchronizer).SetValue(SourceCollectionProperty, e.OldValue);
				collectionViewSynchronizer._privateBackingFieldForProperty_SourceCollection_RevertingDependencyPropertyChange_SL = false;
				collectionViewSynchronizer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", collectionViewSynchronizer);
			}
			e.OldValue.SafeSubpropertyChanged(collectionViewSynchronizer.SourceCollectionSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(collectionViewSynchronizer.SourceCollectionSubpropertyChanged_SL, subscribe: true);
			collectionViewSynchronizer.OnSourceCollectionChanged();
			collectionViewSynchronizer.OnSubpropertyChanged();
		}
	}

	private void SourceCollectionSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSourceCollectionChanged();
		OnSubpropertyChanged();
	}

	private static void TargetCollectionChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		CollectionViewSynchronizer collectionViewSynchronizer = (CollectionViewSynchronizer)(object)d;
		if (!collectionViewSynchronizer._privateBackingFieldForProperty_TargetCollection_RevertingDependencyPropertyChange_SL)
		{
			if (collectionViewSynchronizer.IsFrozen)
			{
				collectionViewSynchronizer._privateBackingFieldForProperty_TargetCollection_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)collectionViewSynchronizer).SetValue(TargetCollectionProperty, e.OldValue);
				collectionViewSynchronizer._privateBackingFieldForProperty_TargetCollection_RevertingDependencyPropertyChange_SL = false;
				collectionViewSynchronizer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", collectionViewSynchronizer);
			}
			e.OldValue.SafeSubpropertyChanged(collectionViewSynchronizer.TargetCollectionSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(collectionViewSynchronizer.TargetCollectionSubpropertyChanged_SL, subscribe: true);
			collectionViewSynchronizer.OnTargetCollectionChanged((IList)e.OldValue, (IList)e.NewValue);
			collectionViewSynchronizer.OnSubpropertyChanged();
		}
	}

	private void TargetCollectionSubpropertyChanged_SL(object sender, EventArgs e)
	{
		IList targetCollection = TargetCollection;
		OnTargetCollectionChanged(targetCollection, targetCollection);
		OnSubpropertyChanged();
	}

	private static void ItemConverterChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		CollectionViewSynchronizer collectionViewSynchronizer = (CollectionViewSynchronizer)(object)d;
		if (!collectionViewSynchronizer._privateBackingFieldForProperty_ItemConverter_RevertingDependencyPropertyChange_SL)
		{
			if (collectionViewSynchronizer.IsFrozen)
			{
				collectionViewSynchronizer._privateBackingFieldForProperty_ItemConverter_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)collectionViewSynchronizer).SetValue(ItemConverterProperty, e.OldValue);
				collectionViewSynchronizer._privateBackingFieldForProperty_ItemConverter_RevertingDependencyPropertyChange_SL = false;
				collectionViewSynchronizer.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", collectionViewSynchronizer);
			}
			collectionViewSynchronizer.OnItemConverterChanged();
			collectionViewSynchronizer.OnSubpropertyChanged();
		}
	}

	public void Freeze()
	{
		if (!IsFrozen)
		{
			FreezeProperties();
			_privateBackingFieldForEvent_SubpropertyChanged = null;
			_privateBackingFieldForProperty_IsFrozen = true;
		}
	}

	private void FreezeProperties()
	{
		SourceFactory.SafeFreeze();
		SourceCollection.SafeFreeze();
		TargetCollection.SafeFreeze();
	}

	[SuppressMessage("Microsoft.Design", "CA1030:UseEventsWhereAppropriate", Justification = "Supports the SubpropertyChanged event.")]
	private void OnSubpropertyChanged()
	{
		EventHandler privateBackingFieldForEvent_SubpropertyChanged = _privateBackingFieldForEvent_SubpropertyChanged;
		if (!object.ReferenceEquals(privateBackingFieldForEvent_SubpropertyChanged, null))
		{
			privateBackingFieldForEvent_SubpropertyChanged(this, EventArgs.Empty);
		}
	}
}
