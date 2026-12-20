using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TemplatePart(Name = "PART_ElementPanel", Type = typeof(ArrayPanel))]
[DefaultProperty("Value")]
[TemplatePart(Name = "PART_IndexEditor", Type = typeof(ItemsControl))]
public sealed class ArrayViewer : Control
{
	private static readonly Type _defaultElementType;

	private readonly ScopedFlag _updatingIndexEditorValues = new ScopedFlag(typeof(ArrayViewer).Name + " Updating Index Editor Values");

	private DependencyPropertyListener _rowsChangeListener;

	private DependencyPropertyListener _columnsChangeListener;

	public static readonly DependencyProperty ValueProperty;

	public static readonly DependencyProperty ArrayRankProperty;

	public static readonly DependencyProperty ElementTypeProperty;

	public static readonly DependencyProperty FirstIndexProperty;

	public static readonly DependencyProperty IndexVisibilityProperty;

	public static readonly DependencyProperty VisibleRowsProperty;

	public static readonly DependencyProperty VisibleColumnsProperty;

	public static readonly DependencyProperty OrientationProperty;

	public static readonly DependencyProperty CellWidthProperty;

	public static readonly DependencyProperty CellHeightProperty;

	public static readonly DependencyProperty IndexTemplateProperty;

	public static readonly DependencyProperty ElementTemplateProperty;

	public static readonly DependencyProperty ElementDefaultValueProviderProperty;

	private ArrayPanel _privateBackingFieldForProperty_ElementPanel;

	private ItemsControl _privateBackingFieldForProperty_IndexEditor;

	private readonly ArrayElementGenerator _privateBackingFieldForProperty_ElementGenerator;

	private readonly ObservableCollection<ArrayIndexData> _privateBackingFieldForProperty_IndexEditorData;

	private static readonly DependencyProperty ActualRowsPropertyKey;

	internal static readonly DependencyProperty ActualRowsProperty;

	private static readonly DependencyProperty ActualColumnsPropertyKey;

	internal static readonly DependencyProperty ActualColumnsProperty;

	private bool _privateBackingFieldForProperty_VisibleRows_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_VisibleColumns_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_Orientation_RevertingDependencyPropertyChange_SL;

	private Array ArrayData => Value as Array;

	private IValueProvider InternalElementDefaultValueProvider
	{
		get
		{
			return ElementGenerator.ElementDefaultValueProvider;
		}
		set
		{
			ElementGenerator.ElementDefaultValueProvider = value;
		}
	}

	[Category("Value")]
	[SuppressMessage("Microsoft.Naming", "CA1721:PropertyNamesShouldNotMatchGetMethods", Justification = "This is the value of the control, name is appropriate.")]
	public object Value
	{
		get
		{
			return ((DependencyObject)this).GetValue(ValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValueProperty, value);
		}
	}

	[Category("Value")]
	public int ArrayRank
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(ArrayRankProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ArrayRankProperty, (object)value);
		}
	}

	[Category("Value")]
	[TypeConverter(typeof(TypeXamlConverter))]
	public Type ElementType
	{
		get
		{
			return (Type)((DependencyObject)this).GetValue(ElementTypeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ElementTypeProperty, (object)value);
		}
	}

	[Category("Layout")]
	public ArrayElementIndex FirstIndex
	{
		get
		{
			return (ArrayElementIndex)((DependencyObject)this).GetValue(FirstIndexProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FirstIndexProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Visibility IndexVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(IndexVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(IndexVisibilityProperty, (object)value);
		}
	}

	public int ActualRows
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(ActualRowsProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(ActualRowsPropertyKey, (object)value);
		}
	}

	public int ActualColumns
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(ActualColumnsProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(ActualColumnsPropertyKey, (object)value);
		}
	}

	[Category("Layout")]
	public int VisibleRows
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(VisibleRowsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(VisibleRowsProperty, (object)value);
		}
	}

	[Category("Layout")]
	public int VisibleColumns
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(VisibleColumnsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(VisibleColumnsProperty, (object)value);
		}
	}

	[Category("Layout")]
	public Orientation Orientation
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Orientation)((DependencyObject)this).GetValue(OrientationProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(OrientationProperty, (object)value);
		}
	}

	[Category("Layout")]
	public double CellWidth
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(CellWidthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CellWidthProperty, (object)value);
		}
	}

	[Category("Layout")]
	public double CellHeight
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(CellHeightProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CellHeightProperty, (object)value);
		}
	}

	public DataTemplate IndexTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(IndexTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IndexTemplateProperty, (object)value);
		}
	}

	public DataTemplate ElementTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(ElementTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ElementTemplateProperty, (object)value);
		}
	}

	public IValueProvider ElementDefaultValueProvider
	{
		get
		{
			return (IValueProvider)((DependencyObject)this).GetValue(ElementDefaultValueProviderProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ElementDefaultValueProviderProperty, (object)value);
		}
	}

	private ArrayPanel ElementPanel => _privateBackingFieldForProperty_ElementPanel;

	private ItemsControl IndexEditor => _privateBackingFieldForProperty_IndexEditor;

	internal ArrayElementGenerator ElementGenerator => _privateBackingFieldForProperty_ElementGenerator;

	private ObservableCollection<ArrayIndexData> IndexEditorData => _privateBackingFieldForProperty_IndexEditorData;

	private void InitializeInstance()
	{
		IndexEditorData.CollectionChanged += OnIndexEditorDataCollectionChanged;
		UpdateIndexEditorData();
	}

	private void InitializeInternalElementValueProvider()
	{
		InternalElementDefaultValueProvider = ElementDefaultValueProvider ?? new DefaultValueProvider(ElementType);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Index data objects are owned by the control.")]
	private void OnIndexEditorDataCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		e.OldItems.ForEach((ArrayIndexData p) =>
		{
			p.PropertyChanged -= OnIndexDataChanged;
		});
		e.NewItems.ForEach((ArrayIndexData p) =>
		{
			p.PropertyChanged += OnIndexDataChanged;
		});
	}

	private void OnIndexDataChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!_updatingIndexEditorValues.IsSet)
		{
			ArrayIndexData arrayIndexData = sender.AssertType<ArrayIndexData>(new string[0]);
			int num = IndexEditorData.IndexOf(arrayIndexData);
			int[] array = FirstIndex.IndexData.ToArray();
			array[num] = arrayIndexData.Index;
			FirstIndex = new ArrayElementIndex(array);
		}
	}

	private void OnArrayElementDataChanged(ArrayElementIndex index, object value)
	{
		if (ArrayData == null && value != null && (object)ElementType == _defaultElementType)
		{
			ElementType = value.GetType();
		}
		Type elementType = ElementType;
		if ((object)elementType != _defaultElementType)
		{
			Array array = InitializeArrayWithIndex(ArrayData, elementType, index, InternalElementDefaultValueProvider);
			SetValueWithConversion(array, elementType, index, value);
			Value = array;
		}
	}

	private static bool ValidateNonNegative(object value)
	{
		int num = value.AssertType<int>(new string[0]);
		return num >= 0;
	}

	private void OnRowsPropertyChanged(object sender, DependencyPropertyListenerChangedEventArgs e)
	{
		int actualRows = e.NewValue.AssertType<int>(new string[0]);
		ActualRows = actualRows;
	}

	private void OnColumnsPropertyChanged(object sender, DependencyPropertyListenerChangedEventArgs e)
	{
		int actualColumns = e.NewValue.AssertType<int>(new string[0]);
		ActualColumns = actualColumns;
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void InitializeElementPanel(ArrayPanel oldElementPanel, ArrayPanel newElementPanel)
	{
		ElementGenerator.Clear();
		_rowsChangeListener.IfNotNull((DependencyPropertyListener l) =>
		{
			l.Changed -= OnRowsPropertyChanged;
		});
		_columnsChangeListener.IfNotNull((DependencyPropertyListener l) =>
		{
			l.Changed -= OnColumnsPropertyChanged;
		});
		if (newElementPanel != null)
		{
			_rowsChangeListener = new DependencyPropertyListener((DependencyObject)(object)newElementPanel, "ActualRows");
			_rowsChangeListener.Changed += OnRowsPropertyChanged;
			_columnsChangeListener = new DependencyPropertyListener((DependencyObject)(object)newElementPanel, "ActualColumns");
			_columnsChangeListener.Changed += OnColumnsPropertyChanged;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	private void InitializeIndexEditor(ItemsControl oldIndexEditor, ItemsControl newIndexEditor)
	{
		oldIndexEditor.IfNotNull((ItemsControl e) =>
		{
			e.ItemsSource = null;
		});
		newIndexEditor.IfNotNull((ItemsControl e) =>
		{
			e.ItemsSource = new ReadOnlyObservableCollection<ArrayIndexData>(IndexEditorData);
		});
	}

	private void UpdateIndexEditorData()
	{
		ReadOnlyCollection<int> indexData = FirstIndex.IndexData;
		int num = Math.Max(1, indexData.Count);
		while (IndexEditorData.Count > num)
		{
			IndexEditorData.RemoveAt(IndexEditorData.Count - 1);
		}
		while (IndexEditorData.Count < num)
		{
			IndexEditorData.Add(new ArrayIndexData((Control)(object)this));
		}
		using (_updatingIndexEditorValues.SetFlag())
		{
			for (int i = 0; i < num; i++)
			{
				int index = indexData[i];
				ArrayIndexData arrayIndexData = IndexEditorData[i];
				arrayIndexData.Index = index;
			}
		}
	}

	private static object ArrayRankCoerce(DependencyObject d, object value)
	{
		ArrayViewer arrayViewer = d.AssertType<ArrayViewer>(new string[0]);
		int valueOrDefault = arrayViewer.ArrayData.GetValueOrDefault((Array array) => array.Rank, value.AssertType<int>(new string[0]));
		return Math.Max(1, valueOrDefault);
	}

	private static object ElementTypeCoerce(DependencyObject d, object value)
	{
		ArrayViewer arrayViewer = d.AssertType<ArrayViewer>(new string[0]);
		return arrayViewer.ArrayData.GetValueOrDefault((Array array) => array.GetType().GetElementType()) ?? (value as Type) ?? _defaultElementType;
	}

	private static object FirstIndexCoerce(DependencyObject d, object value)
	{
		ArrayViewer arrayViewer = d.AssertType<ArrayViewer>(new string[0]);
		ArrayElementIndex index = (value as ArrayElementIndex) ?? arrayViewer.FirstIndex;
		return CoerceIndexToArrayRank(index, arrayViewer.ArrayRank);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "d", Justification = "Matches delegate definition.")]
	private static object CellDimensionCoerce(DependencyObject d, object value)
	{
		double num = value.AssertType<double>(new string[0]);
		if (num < 0.0 || num.IsSpecialValue())
		{
			num = double.PositiveInfinity;
		}
		return num;
	}

	private void OnValueChanged()
	{
		Array arrayData = ArrayData;
		if (arrayData != null)
		{
			ArrayRank = arrayData.Rank;
			ElementType = arrayData.GetType().GetElementType();
		}
		ElementGenerator.SetArrayData(arrayData);
	}

	private void OnArrayRankChanged()
	{
		FirstIndex = CoerceIndexToArrayRank(FirstIndex, ArrayRank);
	}

	private void OnElementTypeChanged()
	{
		InitializeInternalElementValueProvider();
	}

	private void OnFirstIndexChanged()
	{
		UpdateIndexEditorData();
	}

	private void OnElementTemplateChanged()
	{
		ElementGenerator.ElementTemplate = ElementTemplate;
		ElementPanel.IfNotNull((ArrayPanel panel) =>
		{
			((UIElement)panel).InvalidateMeasure();
		});
	}

	private void OnElementDefaultValueProviderChanged()
	{
		InitializeInternalElementValueProvider();
	}

	private static ArrayElementIndex CoerceIndexToArrayRank(ArrayElementIndex index, int rank)
	{
		if (index.Rank == rank)
		{
			return index;
		}
		IEnumerable<int> indexData = index.IndexData.Concat(Enumerable.Repeat(0, rank)).Take(rank);
		return new ArrayElementIndex(indexData);
	}

	private static void SetValueWithConversion(Array array, Type elementType, ArrayElementIndex index, object value)
	{
		object elementValue = value;
		IConvertible convertible = value as IConvertible;
		Type valueOrDefault = value.GetValueOrDefault((object v) => v.GetType());
		if ((object)valueOrDefault != null && convertible != null && !elementType.IsAssignableFrom(valueOrDefault))
		{
			elementValue = Convert.ChangeType(convertible, elementType, null);
		}
		index.SetArrayValue(array, elementValue);
	}

	internal static Array InitializeArrayWithIndex(Array oldArray, Type elementType, ArrayElementIndex index, IValueProvider defaultValueProvider)
	{
		int[] array = index.IndexData.Select((int i) => i + 1).ToArray();
		if (oldArray != null)
		{
			for (int num = 0; num < array.Length; num++)
			{
				int length = oldArray.GetLength(num);
				int val = array[num];
				array[num] = Math.Max(length, val);
			}
		}
		Array array2 = Array.CreateInstance(elementType, array);
		ArrayElementIndex firstIndex = ArrayElementIndex.GetFirstIndex(array2);
		ArrayElementIndex lastIndex = ArrayElementIndex.GetLastIndex(array2);
		foreach (ArrayElementIndex item in firstIndex.EnumerateIndexBlockInternal(lastIndex))
		{
			object dataForIndexInternal = item.GetDataForIndexInternal(oldArray, defaultValueProvider);
			SetValueWithConversion(array2, elementType, item, dataForIndexInternal);
		}
		return array2;
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static ArrayViewer()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected Obj, but got Unknown
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected Obj, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected Obj, but got Unknown
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected Obj, but got Unknown
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected Obj, but got Unknown
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected Obj, but got Unknown
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Expected Obj, but got Unknown
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Expected Obj, but got Unknown
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Expected Obj, but got Unknown
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Expected Obj, but got Unknown
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Expected Obj, but got Unknown
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Expected Obj, but got Unknown
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Expected Obj, but got Unknown
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Expected Obj, but got Unknown
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Expected Obj, but got Unknown
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Expected Obj, but got Unknown
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Expected Obj, but got Unknown
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Expected Obj, but got Unknown
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Expected Obj, but got Unknown
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Expected Obj, but got Unknown
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Expected Obj, but got Unknown
		_defaultElementType = typeof(void);
		IndexVisibilityProperty = DependencyProperty.Register("IndexVisibility", typeof(Visibility), typeof(ArrayViewer), new PropertyMetadata((object)(Visibility)0));
		IndexTemplateProperty = DependencyProperty.Register("IndexTemplate", typeof(DataTemplate), typeof(ArrayViewer), new PropertyMetadata((object)null));
		ValueProperty = DependencyProperty.Register("Value", typeof(object), typeof(ArrayViewer), new PropertyMetadata((object)null, (PropertyChangedCallback)ValueChangedShim));
		ArrayRankProperty = DependencyProperty.Register("ArrayRank", typeof(int), typeof(ArrayViewer), new PropertyMetadata((object)1, (PropertyChangedCallback)ArrayRankChangedShim));
		ElementTypeProperty = DependencyProperty.Register("ElementType", typeof(Type), typeof(ArrayViewer), new PropertyMetadata((object)_defaultElementType, (PropertyChangedCallback)ElementTypeChangedShim));
		FirstIndexProperty = DependencyProperty.Register("FirstIndex", typeof(ArrayElementIndex), typeof(ArrayViewer), new PropertyMetadata((object)new ArrayElementIndex(new int[1]), (PropertyChangedCallback)FirstIndexChangedShim));
		ActualRowsPropertyKey = DependencyProperty.Register("ActualRows", typeof(int), typeof(ArrayViewer), new PropertyMetadata((object)0));
		ActualRowsProperty = ActualRowsPropertyKey;
		ActualColumnsPropertyKey = DependencyProperty.Register("ActualColumns", typeof(int), typeof(ArrayViewer), new PropertyMetadata((object)0));
		ActualColumnsProperty = ActualColumnsPropertyKey;
		VisibleRowsProperty = DependencyProperty.Register("VisibleRows", typeof(int), typeof(ArrayViewer), new PropertyMetadata((object)0, (PropertyChangedCallback)VisibleRowsChangedShim));
		VisibleColumnsProperty = DependencyProperty.Register("VisibleColumns", typeof(int), typeof(ArrayViewer), new PropertyMetadata((object)0, (PropertyChangedCallback)VisibleColumnsChangedShim));
		OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(ArrayViewer), new PropertyMetadata((object)(Orientation)1, (PropertyChangedCallback)OrientationChangedShim));
		CellWidthProperty = DependencyProperty.Register("CellWidth", typeof(double), typeof(ArrayViewer), new PropertyMetadata((object)double.PositiveInfinity, (PropertyChangedCallback)CellWidthChangedShim));
		CellHeightProperty = DependencyProperty.Register("CellHeight", typeof(double), typeof(ArrayViewer), new PropertyMetadata((object)double.PositiveInfinity, (PropertyChangedCallback)CellHeightChangedShim));
		ElementTemplateProperty = DependencyProperty.Register("ElementTemplate", typeof(DataTemplate), typeof(ArrayViewer), new PropertyMetadata((object)null, (PropertyChangedCallback)ElementTemplateChangedShim));
		ElementDefaultValueProviderProperty = DependencyProperty.Register("ElementDefaultValueProvider", typeof(IValueProvider), typeof(ArrayViewer), new PropertyMetadata((object)null, (PropertyChangedCallback)ElementDefaultValueProviderChangedShim));
	}

	public ArrayViewer()
	{
		_privateBackingFieldForProperty_ElementGenerator = new ArrayElementGenerator(OnArrayElementDataChanged, DefaultValueProvider.Default);
		_privateBackingFieldForProperty_IndexEditorData = new ObservableCollection<ArrayIndexData>();
		base.DefaultStyleKey = typeof(ArrayViewer);
		((Control)this).HorizontalContentAlignment = (HorizontalAlignment)3;
		((Control)this).VerticalContentAlignment = (VerticalAlignment)3;
		InitializeInstance();
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		ArrayPanel elementPanel = ElementPanel;
		_privateBackingFieldForProperty_ElementPanel = base.GetTemplateChild("PART_ElementPanel") as ArrayPanel;
		InitializeElementPanel(elementPanel, ElementPanel);
		ItemsControl indexEditor = IndexEditor;
		DependencyObject templateChild = base.GetTemplateChild("PART_IndexEditor");
		_privateBackingFieldForProperty_IndexEditor = (ItemsControl)(object)((templateChild is ItemsControl) ? templateChild : null);
		InitializeIndexEditor(indexEditor, IndexEditor);
	}

	private static void ValueChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ArrayViewer arrayViewer = (ArrayViewer)(object)d;
		arrayViewer.OnValueChanged();
	}

	private static void ArrayRankChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ArrayViewer arrayViewer = (ArrayViewer)(object)d;
		object newValue = e.NewValue;
		object obj = ArrayRankCoerce(d, newValue);
		if (!object.Equals(obj, newValue))
		{
			((DependencyObject)arrayViewer).SetValue(ArrayRankProperty, obj);
		}
		else
		{
			arrayViewer.OnArrayRankChanged();
		}
	}

	private static void ElementTypeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ArrayViewer arrayViewer = (ArrayViewer)(object)d;
		object newValue = e.NewValue;
		object obj = ElementTypeCoerce(d, newValue);
		if (!object.Equals(obj, newValue))
		{
			((DependencyObject)arrayViewer).SetValue(ElementTypeProperty, obj);
		}
		else
		{
			arrayViewer.OnElementTypeChanged();
		}
	}

	private static void FirstIndexChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ArrayViewer arrayViewer = (ArrayViewer)(object)d;
		object newValue = e.NewValue;
		object obj = FirstIndexCoerce(d, newValue);
		if (!object.Equals(obj, newValue))
		{
			((DependencyObject)arrayViewer).SetValue(FirstIndexProperty, obj);
		}
		else
		{
			arrayViewer.OnFirstIndexChanged();
		}
	}

	private static void VisibleRowsChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ArrayViewer arrayViewer = (ArrayViewer)(object)d;
		if (!arrayViewer._privateBackingFieldForProperty_VisibleRows_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!ValidateNonNegative(newValue))
			{
				arrayViewer._privateBackingFieldForProperty_VisibleRows_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)arrayViewer).SetValue(VisibleRowsProperty, e.OldValue);
				arrayViewer._privateBackingFieldForProperty_VisibleRows_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'VisibleRows'.", newValue);
			}
		}
	}

	private static void VisibleColumnsChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ArrayViewer arrayViewer = (ArrayViewer)(object)d;
		if (!arrayViewer._privateBackingFieldForProperty_VisibleColumns_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!ValidateNonNegative(newValue))
			{
				arrayViewer._privateBackingFieldForProperty_VisibleColumns_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)arrayViewer).SetValue(VisibleColumnsProperty, e.OldValue);
				arrayViewer._privateBackingFieldForProperty_VisibleColumns_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'VisibleColumns'.", newValue);
			}
		}
	}

	private static void OrientationChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ArrayViewer arrayViewer = (ArrayViewer)(object)d;
		if (!arrayViewer._privateBackingFieldForProperty_Orientation_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<Orientation>(newValue))
			{
				arrayViewer._privateBackingFieldForProperty_Orientation_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)arrayViewer).SetValue(OrientationProperty, e.OldValue);
				arrayViewer._privateBackingFieldForProperty_Orientation_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'Orientation'.", newValue);
			}
		}
	}

	private static void CellWidthChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ArrayViewer arrayViewer = (ArrayViewer)(object)d;
		object newValue = e.NewValue;
		object obj = CellDimensionCoerce(d, newValue);
		if (!object.Equals(obj, newValue))
		{
			((DependencyObject)arrayViewer).SetValue(CellWidthProperty, obj);
		}
	}

	private static void CellHeightChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ArrayViewer arrayViewer = (ArrayViewer)(object)d;
		object newValue = e.NewValue;
		object obj = CellDimensionCoerce(d, newValue);
		if (!object.Equals(obj, newValue))
		{
			((DependencyObject)arrayViewer).SetValue(CellHeightProperty, obj);
		}
	}

	private static void ElementTemplateChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ArrayViewer arrayViewer = (ArrayViewer)(object)d;
		arrayViewer.OnElementTemplateChanged();
	}

	private static void ElementDefaultValueProviderChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ArrayViewer arrayViewer = (ArrayViewer)(object)d;
		object objA = ((DependencyObject)arrayViewer).ReadLocalValue(ElementDefaultValueProviderProperty);
		if (object.ReferenceEquals(objA, DependencyProperty.UnsetValue))
		{
			e.NewValue.SafeFreeze();
		}
		e.OldValue.SafeSubpropertyChanged(arrayViewer.ElementDefaultValueProviderSubpropertyChanged_SL, subscribe: false);
		e.NewValue.SafeSubpropertyChanged(arrayViewer.ElementDefaultValueProviderSubpropertyChanged_SL, subscribe: true);
		arrayViewer.OnElementDefaultValueProviderChanged();
	}

	private void ElementDefaultValueProviderSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnElementDefaultValueProviderChanged();
	}
}
