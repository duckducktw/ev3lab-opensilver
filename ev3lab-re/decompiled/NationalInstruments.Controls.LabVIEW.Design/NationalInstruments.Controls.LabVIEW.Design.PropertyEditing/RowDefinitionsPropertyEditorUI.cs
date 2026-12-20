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

public partial class RowDefinitionsPropertyEditorUI : UserControl
{
	private ObservableCollection<RowDefinitionPropertyBag> _internalItems;

	private bool _internalUpdate;

	public static readonly DependencyProperty RowDefinitionsProperty = DependencyProperty.Register("RowDefinitions", typeof(PropertyValueCollection), typeof(RowDefinitionsPropertyEditorUI), new PropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is RowDefinitionsPropertyEditorUI rowDefinitionsPropertyEditorUI)
		{
			rowDefinitionsPropertyEditorUI.OnRowDefinitionsChanged(e.OldValue, e.NewValue);
		}
	})));






	public PropertyValueCollection RowDefinitions
	{
		get
		{
			return (PropertyValueCollection)((DependencyObject)this).GetValue(RowDefinitionsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RowDefinitionsProperty, (object)value);
		}
	}

	private void CommonInit()
	{
		_internalItems = new ObservableCollection<RowDefinitionPropertyBag>();
		_internalItems.CollectionChanged += OnInternalItemsCollectionChanged;
		((ItemsControl)_collectionEditor).ItemsSource = _internalItems;
	}

	private void OnInternalItemsCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.OldItems != null)
		{
			IEnumerable<RowDefinitionPropertyBag> items = e.OldItems.Cast<RowDefinitionPropertyBag>();
			items.ForEach((RowDefinitionPropertyBag bag) =>
			{
				bag.PropertyChanged -= OnRowDefinitionPropertyChanged;
			});
		}
		if (e.NewItems != null)
		{
			IEnumerable<RowDefinitionPropertyBag> items2 = e.NewItems.Cast<RowDefinitionPropertyBag>();
			items2.ForEach((RowDefinitionPropertyBag bag) =>
			{
				bag.PropertyChanged += OnRowDefinitionPropertyChanged;
			});
		}
	}

	private void OnAddButtonClick(object sender, RoutedEventArgs e)
	{
		RowDefinitionPropertyBag rowDefinitionPropertyBag = new RowDefinitionPropertyBag();
		_internalItems.Add(rowDefinitionPropertyBag);
		_internalUpdate = true;
		RowDefinitions.Add(rowDefinitionPropertyBag.CreateRowDefinition());
		_internalUpdate = false;
	}

	private void OnRemoveItem(object sender, RemoveItemEventArgs e)
	{
		int num = _internalItems.IndexOf(e.Item as RowDefinitionPropertyBag);
		if (num != -1)
		{
			_internalItems.RemoveAt(num);
			_internalUpdate = true;
			RowDefinitions.RemoveAt(num);
			_internalUpdate = false;
		}
	}

	private void OnRowDefinitionsChanged(object oldValue, object newValue)
	{
		if (RowDefinitions == null)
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
		UpdateInternalCollectionFromExternalChange();
	}

	private void OnSourceCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		UpdateInternalCollectionFromExternalChange();
	}

	private void UpdateInternalCollectionFromExternalChange()
	{
		if (_internalUpdate)
		{
			return;
		}
		_internalItems.ForEach((RowDefinitionPropertyBag bag) =>
		{
			bag.PropertyChanged -= OnRowDefinitionPropertyChanged;
		});
		_internalItems.Clear();
		if (RowDefinitions != null)
		{
			IEnumerable<RowDefinition> source = RowDefinitions.Cast<RowDefinition>();
			_internalItems.AddRange(source.Select((RowDefinition rd) => RowDefinitionPropertyBag.FromRowDefinition(rd)));
		}
	}

	private void OnRowDefinitionPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		RowDefinitionPropertyBag rowDefinitionPropertyBag = (RowDefinitionPropertyBag)sender;
		int num = _internalItems.IndexOf(rowDefinitionPropertyBag);
		if (num != -1)
		{
			RowDefinitions[num] = rowDefinitionPropertyBag.CreateRowDefinition();
		}
	}

	public RowDefinitionsPropertyEditorUI()
	{
		InitializeComponent();
		CommonInit();
	}

	[DebuggerNonUserCode]
	static RowDefinitionsPropertyEditorUI()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
	}
}
