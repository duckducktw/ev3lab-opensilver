using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

public partial class ColumnDefinitionsPropertyEditorUI : UserControl
{
	private ObservableCollection<ColumnDefinitionPropertyBag> _internalItems;

	private bool _internalUpdate;

	public static readonly DependencyProperty ColumnDefinitionsProperty = DependencyProperty.Register("ColumnDefinitions", typeof(PropertyValueCollection), typeof(ColumnDefinitionsPropertyEditorUI), new PropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is ColumnDefinitionsPropertyEditorUI columnDefinitionsPropertyEditorUI)
		{
			columnDefinitionsPropertyEditorUI.OnColumnDefinitionsChanged(e.OldValue, e.NewValue);
		}
	})));






	public PropertyValueCollection ColumnDefinitions
	{
		get
		{
			return (PropertyValueCollection)((DependencyObject)this).GetValue(ColumnDefinitionsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ColumnDefinitionsProperty, (object)value);
		}
	}

	private void CommonInit()
	{
		_internalItems = new ObservableCollection<ColumnDefinitionPropertyBag>();
		_internalItems.CollectionChanged += OnInternalItemsCollectionChanged;
		((ItemsControl)_collectionEditor).ItemsSource = _internalItems;
	}

	private void OnInternalItemsCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.OldItems != null)
		{
			IEnumerable<ColumnDefinitionPropertyBag> items = e.OldItems.Cast<ColumnDefinitionPropertyBag>();
			items.ForEach((ColumnDefinitionPropertyBag bag) =>
			{
				bag.PropertyChanged -= OnColumnDefinitionPropertyChanged;
			});
		}
		if (e.NewItems != null)
		{
			IEnumerable<ColumnDefinitionPropertyBag> items2 = e.NewItems.Cast<ColumnDefinitionPropertyBag>();
			items2.ForEach((ColumnDefinitionPropertyBag bag) =>
			{
				bag.PropertyChanged += OnColumnDefinitionPropertyChanged;
			});
		}
	}

	private void OnAddButtonClick(object sender, RoutedEventArgs e)
	{
		ColumnDefinitionPropertyBag columnDefinitionPropertyBag = new ColumnDefinitionPropertyBag();
		_internalItems.Add(columnDefinitionPropertyBag);
		_internalUpdate = true;
		ColumnDefinitions.Add(columnDefinitionPropertyBag.CreateColumnDefinition());
		_internalUpdate = false;
	}

	private void OnRemoveItem(object sender, RemoveItemEventArgs e)
	{
		int num = _internalItems.IndexOf(e.Item as ColumnDefinitionPropertyBag);
		if (num != -1)
		{
			_internalItems.RemoveAt(num);
			_internalUpdate = true;
			ColumnDefinitions.RemoveAt(num);
			_internalUpdate = false;
		}
	}

	private void OnColumnDefinitionsChanged(object oldValue, object newValue)
	{
		if (ColumnDefinitions == null)
		{
			((UIElement)_normalEditor).Visibility = (Visibility)1;
			((UIElement)_mixedEditor).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)_normalEditor).Visibility = (Visibility)0;
			((UIElement)_mixedEditor).Visibility = (Visibility)1;
		}
		if (oldValue is INotifyCollectionChanged notifyCollectionChanged)
		{
			notifyCollectionChanged.CollectionChanged -= OnSourceCollectionChanged;
		}
		if (newValue is INotifyCollectionChanged notifyCollectionChanged2)
		{
			notifyCollectionChanged2.CollectionChanged += OnSourceCollectionChanged;
		}
		UpdateInternalItemsFromExternal();
	}

	private void OnSourceCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		UpdateInternalItemsFromExternal();
	}

	private void UpdateInternalItemsFromExternal()
	{
		if (_internalUpdate)
		{
			return;
		}
		_internalItems.ForEach((ColumnDefinitionPropertyBag bag) =>
		{
			bag.PropertyChanged -= OnColumnDefinitionPropertyChanged;
		});
		_internalItems.Clear();
		if (ColumnDefinitions != null)
		{
			IEnumerable<ColumnDefinition> source = ColumnDefinitions.Cast<ColumnDefinition>();
			_internalItems.AddRange(source.Select((ColumnDefinition cd) => ColumnDefinitionPropertyBag.CreateFromColumnDefinition(cd)));
		}
	}

	private void OnColumnDefinitionPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		ColumnDefinitionPropertyBag columnDefinitionPropertyBag = (ColumnDefinitionPropertyBag)sender;
		int num = _internalItems.IndexOf(columnDefinitionPropertyBag);
		if (num != -1)
		{
			ColumnDefinitions[num] = columnDefinitionPropertyBag.CreateColumnDefinition();
		}
	}

	public ColumnDefinitionsPropertyEditorUI()
	{
		InitializeComponent();
		CommonInit();
	}

	[DebuggerNonUserCode]
	static ColumnDefinitionsPropertyEditorUI()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
	}
}
