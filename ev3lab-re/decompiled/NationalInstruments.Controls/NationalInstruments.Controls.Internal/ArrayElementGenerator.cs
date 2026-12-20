using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal sealed class ArrayElementGenerator
{
	private IValueProvider _privateBackingFieldForProperty_ElementDefaultValueProvider;

	private DataTemplate _privateBackingFieldForProperty_ElementTemplate;

	private static readonly DependencyProperty ElementIndexProperty;

	private readonly Dictionary<ArrayElementIndex, ArrayElement> _elementCache;

	private readonly Action<ArrayElementIndex, object> _elementDataChangeHandler;

	private readonly ScopedFlag _refreshingElementDataBindings;

	private Stack<ArrayElement> _generationCache;

	private Array _array;

	public IValueProvider ElementDefaultValueProvider
	{
		get
		{
			return _privateBackingFieldForProperty_ElementDefaultValueProvider;
		}
		set
		{
			value.GuardParam("value").NotNull();
			if (!EqualityComparer<IValueProvider>.Default.Equals(_privateBackingFieldForProperty_ElementDefaultValueProvider, value))
			{
				IValueProvider privateBackingFieldForProperty_ElementDefaultValueProvider = _privateBackingFieldForProperty_ElementDefaultValueProvider;
				_privateBackingFieldForProperty_ElementDefaultValueProvider = value;
				ElementDefaultValueProviderChanged(privateBackingFieldForProperty_ElementDefaultValueProvider);
			}
		}
	}

	public DataTemplate ElementTemplate
	{
		get
		{
			return _privateBackingFieldForProperty_ElementTemplate;
		}
		set
		{
			if (!EqualityComparer<DataTemplate>.Default.Equals(_privateBackingFieldForProperty_ElementTemplate, value))
			{
				DataTemplate privateBackingFieldForProperty_ElementTemplate = _privateBackingFieldForProperty_ElementTemplate;
				_privateBackingFieldForProperty_ElementTemplate = value;
				ElementTemplateChanged(privateBackingFieldForProperty_ElementTemplate);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static ArrayElementGenerator()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		ElementIndexProperty = DependencyProperty.RegisterAttached("ElementIndex", typeof(ArrayElementIndex), typeof(ArrayElementGenerator), new PropertyMetadata((object)null));
	}

	private static ArrayElementIndex GetElementIndex(ArrayElement element)
	{
		element.GuardParam("element").NotNull();
		return (ArrayElementIndex)((DependencyObject)element).GetValue(ElementIndexProperty);
	}

	private static void SetElementIndex(ArrayElement element, ArrayElementIndex value)
	{
		element.GuardParam("element").NotNull();
		((DependencyObject)element).SetValue(ElementIndexProperty, (object)value);
	}

	public ArrayElementGenerator(Action<ArrayElementIndex, object> elementDataChangeHandler, IValueProvider defaultValueProvider)
	{
		_elementCache = new Dictionary<ArrayElementIndex, ArrayElement>();
		_elementDataChangeHandler = elementDataChangeHandler;
		_refreshingElementDataBindings = new ScopedFlag(GetType().Name + " Refreshing Element Data Bindings");
		ElementDefaultValueProvider = defaultValueProvider;
	}

	public void Clear()
	{
		ArrayElement[] items = _elementCache.Values.ToArray();
		items.ForEach(Remove);
	}

	public void SetArrayData(Array array)
	{
		if (!object.ReferenceEquals(_array, array))
		{
			_array = array;
			RebindDataToElements(_elementCache.Values);
		}
	}

	public static ArrayElementIndex IndexFromElement(UIElement generatedElement)
	{
		ArrayElement item = generatedElement as ArrayElement;
		return item.GetValueOrDefault((ArrayElement e) => GetElementIndex(e)) ?? ArrayElementIndex.Empty;
	}

	public void BeginGeneration()
	{
		_generationCache = new Stack<ArrayElement>();
	}

	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", Justification = "Matches IItemContainerGenerator virtualization pattern.")]
	public FrameworkElement Generate(ArrayElementIndex index, out bool isNewlyRealized)
	{
		isNewlyRealized = !_elementCache.TryGetValue(index, out var value);
		if (isNewlyRealized)
		{
			value = ((_generationCache != null && _generationCache.Any()) ? _generationCache.Pop() : new ArrayElement());
			value.ElementTemplate = ElementTemplate;
			SetElementIndex(value, index);
			BindDataToElement(value, index);
			_elementCache.Add(index, value);
		}
		return (FrameworkElement)(object)value;
	}

	public void Remove(UIElement generatedElement)
	{
		ArrayElement element = generatedElement as ArrayElement;
		if (element != null)
		{
			ArrayElementIndex key = IndexFromElement((UIElement)(object)element);
			SetElementIndex(element, null);
			UnbindDataFromElement(element);
			_elementCache.Remove(key);
			_generationCache.IfNotNull((Stack<ArrayElement> cache) =>
			{
				cache.Push(element);
			});
		}
	}

	public void EndGeneration()
	{
		_generationCache = null;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void ElementDefaultValueProviderChanged(IValueProvider oldValue)
	{
		IEnumerable<ArrayElement> elements = _elementCache.Values.Where((ArrayElement element) => !element.IsAllocated);
		RebindDataToElements(elements);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void ElementTemplateChanged(DataTemplate oldValue)
	{
		_elementCache.Values.ForEach((ArrayElement element) =>
		{
			element.ElementTemplate = ElementTemplate;
		});
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "ElementData has same lifetime as control.")]
	private void BindDataToElement(ArrayElement element, ArrayElementIndex index)
	{
		object dataForIndexInternal = index.GetDataForIndexInternal(_array, ElementDefaultValueProvider);
		bool isAllocated = index.IsIndexInArrayInternal(_array);
		ArrayElementDataWrapper arrayElementDataWrapper = new ArrayElementDataWrapper(index, dataForIndexInternal, isAllocated);
		if (!index.IsEmpty)
		{
			arrayElementDataWrapper.PropertyChanged += OnElementDataChanged;
		}
		((FrameworkElement)element).DataContext = arrayElementDataWrapper;
		element.ElementData = arrayElementDataWrapper;
	}

	private void UnbindDataFromElement(ArrayElement element)
	{
		if (((FrameworkElement)element).DataContext is INotifyPropertyChanged notifyPropertyChanged)
		{
			notifyPropertyChanged.PropertyChanged -= OnElementDataChanged;
		}
		element.ElementData = null;
	}

	private void RebindDataToElements(IEnumerable<ArrayElement> elements)
	{
		using (_refreshingElementDataBindings.SetFlag())
		{
			foreach (ArrayElement element in elements)
			{
				ArrayElementIndex elementIndex = GetElementIndex(element);
				ArrayElementDataWrapper elementData = element.ElementData;
				object dataForIndexInternal = elementIndex.GetDataForIndexInternal(_array, ElementDefaultValueProvider);
				elementData.IsAllocated = elementIndex.IsIndexInArrayInternal(_array);
				object value = elementData.Value;
				try
				{
					elementData.Value = dataForIndexInternal;
				}
				catch (ArgumentException exception)
				{
					elementData.Value = value;
					Log.Error(exception);
				}
			}
		}
	}

	private void OnElementDataChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!_refreshingElementDataBindings.IsSet && (e.PropertyName == "Value" || e.PropertyName == "IsAllocated"))
		{
			ArrayElementDataWrapper arrayElementDataWrapper = sender.AssertType<ArrayElementDataWrapper>(new string[0]);
			_elementDataChangeHandler(arrayElementDataWrapper.Index, arrayElementDataWrapper.Value);
		}
	}
}
