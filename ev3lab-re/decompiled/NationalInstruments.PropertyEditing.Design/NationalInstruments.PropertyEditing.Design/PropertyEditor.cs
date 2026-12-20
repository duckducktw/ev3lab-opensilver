using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using Divelements.SandRibbon;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.PropertyEditing;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.PropertyEditing.Design;

public partial class PropertyEditor : UserControl
{
	private readonly DataModel<string> _nameSource;

	private readonly PropertyFilter _filter;

	private readonly SearchStringFilterPredicate _search;

	private readonly List<PropertyValue> _availablePropertyValues;

	private readonly List<IPropertyEdit> _propertyTargets;

	private readonly Dictionary<string, bool> _categoryNormalOpenState = new Dictionary<string, bool>();

	private CategoryCollection _categories = new CategoryCollection();

	private string _currentUpdatingProperty;

	private bool _refreshPendingFocusChange;

	public static readonly DependencyProperty InspectedObjectsProperty = DependencyProperty.Register("InspectedObjects", typeof(IEnumerable<IPropertyEdit>), typeof(PropertyEditor), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (sender is PropertyEditor propertyEditor)
		{
			propertyEditor.OnInspectedObjectsChanged(e);
		}
	})));

	public static readonly DependencyProperty IconRegistryProperty = DependencyProperty.Register("IconRegistry", typeof(IPropertyEditorIconRegistry), typeof(PropertyEditor), (PropertyMetadata)null);

	public static readonly DependencyProperty CategoryOrderProperty = DependencyProperty.Register("CategoryOrder", typeof(IComparer<Category>), typeof(PropertyEditor), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (sender is PropertyEditor propertyEditor)
		{
			propertyEditor.OnCategoryOrderChanged(e);
		}
	})));

	public static readonly DependencyProperty PropertyContainerStyleProperty = DependencyProperty.Register("PropertyContainerStyle", typeof(Style), typeof(PropertyEditor), (PropertyMetadata)null);

	public static readonly DependencyProperty CategoryEditorsProperty = DependencyProperty.Register("CategoryEditors", typeof(CategoryEditorRegistry), typeof(PropertyEditor), (PropertyMetadata)null);

	private bool _isKeyboardFocusWithin;

	private FrameworkElement _selectionRoot;











	[Import]
	public IPropertyValueEditorRegistry PropertyValueEditorRegistry { get; set; }

	private bool IsSearching => !string.IsNullOrEmpty(_search.SearchString);

	private IPropertyEdit SingleTarget
	{
		get
		{
			if (TargetObjects.Count != 1)
			{
				return null;
			}
			return TargetObjects[0];
		}
	}

	public IEnumerable<IPropertyEdit> InspectedObjects
	{
		get
		{
			return (IEnumerable<IPropertyEdit>)((DependencyObject)this).GetValue(InspectedObjectsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(InspectedObjectsProperty, (object)value);
		}
	}

	private List<IPropertyEdit> TargetObjects => _propertyTargets;

	private List<PropertyValue> PropertyValues => _availablePropertyValues;

	public IPropertyEditorIconRegistry IconRegistry
	{
		get
		{
			return (IPropertyEditorIconRegistry)((DependencyObject)this).GetValue(IconRegistryProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IconRegistryProperty, (object)value);
		}
	}

	public IComparer<Category> CategoryOrder
	{
		get
		{
			return (IComparer<Category>)((DependencyObject)this).GetValue(CategoryOrderProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CategoryOrderProperty, (object)value);
		}
	}

	public Style PropertyContainerStyle
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Style)((DependencyObject)this).GetValue(PropertyContainerStyleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PropertyContainerStyleProperty, (object)value);
		}
	}

	public CategoryEditorRegistry CategoryEditors
	{
		get
		{
			return (CategoryEditorRegistry)((DependencyObject)this).GetValue(CategoryEditorsProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CategoryEditorsProperty, (object)value);
		}
	}

	private bool IsKeyboardFocusWithin => _isKeyboardFocusWithin;

	internal FrameworkElement SelectionRoot
	{
		get
		{
			return _selectionRoot;
		}
		set
		{
			_selectionRoot = value;
			bool isEnabled = _selectionRoot != null && SelectionRootElement is IPropertyEdit;
			((Control)_selector).IsEnabled = isEnabled;
		}
	}

	private Element SelectionRootElement
	{
		get
		{
			if (_selectionRoot != null)
			{
				return DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_selectionRoot);
			}
			return null;
		}
	}

	private PropertyValue CreatePropertyValue(PropertyEntry entry)
	{
		if (TargetObjects.Count == 1)
		{
			return TargetObjects.First().GetPropertyValue(entry);
		}
		return new MultiPropertyValue(entry, TargetObjects.Select((IPropertyEdit propertyEdit) => propertyEdit.GetPropertyValue(entry)));
	}

	private void RegisterPropertyEntry(PropertyEntry entry)
	{
		PropertyValue propertyValue = CreatePropertyValue(entry);
		RegisterForPropertyValuePropertyChanged(propertyValue);
		_availablePropertyValues.Add(propertyValue);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool CanDisplayProperty(PropertyEntry entry)
	{
		if (entry.Browsable != EditorBrowsableState.Always)
		{
			return false;
		}
		if (entry.IsReadOnly)
		{
			return false;
		}
		if (entry.PropertyValueEditor == null)
		{
			return false;
		}
		return true;
	}

	private void BuildAvailableProperties()
	{
		foreach (PropertyValue availablePropertyValue in _availablePropertyValues)
		{
			UnregisterForPropertyValuePropertyChanged(availablePropertyValue);
		}
		_availablePropertyValues.Clear();
		IEnumerable<PropertyEntry> enumerable = FindPropertyIntersection();
		if (enumerable != null)
		{
			foreach (PropertyEntry item in enumerable)
			{
				RegisterPropertyEntry(item);
			}
		}
		BuildCategories();
		RunFilter();
	}

	private void UpdateNoPropertiesText()
	{
		if (SomeCategoryHasVisibleProps())
		{
			((UIElement)_noPropertiesText).Visibility = (Visibility)1;
			((UIElement)ValueDisplay).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)_noPropertiesText).Visibility = (Visibility)0;
			((UIElement)ValueDisplay).Visibility = (Visibility)1;
		}
	}

	private bool SomeCategoryHasVisibleProps()
	{
		foreach (Category category in _categories)
		{
			if (category.Properties.Any((PropertyValue prop) => prop.Parent.MatchesFilter))
			{
				return true;
			}
		}
		return false;
	}

	private void BuildCategories()
	{
		foreach (Category category3 in _categories)
		{
			category3.MarkAllPropertiesUnused();
		}
		IEnumerable<IGrouping<string, PropertyValue>> enumerable = from property in _availablePropertyValues
			group property by property.Parent.CategoryName;
		foreach (IGrouping<string, PropertyValue> item in enumerable)
		{
			Category category = _categories.FindCategory(item.Key);
			if (category == null)
			{
				category = CreateNewCategory(item.Key);
				_categories.Add(category);
			}
			category.SetPropeties(item);
			if (CategoryEditors != null)
			{
				category.SetCategoryEditors(CategoryEditors.GetCategoryEditorsForCategory(category));
			}
		}
		Category[] array = _categories.Where((Category category3) => category3.IsEmpty).ToArray();
		Category[] array2 = array;
		foreach (Category category2 in array2)
		{
			if (!IsSearching)
			{
				_categoryNormalOpenState[category2.CategoryName] = category2.IsOpened;
			}
			_categories.Remove(category2);
		}
	}

	private Category CreateNewCategory(string categoryName)
	{
		Category category = new Category(categoryName);
		bool value = false;
		if (IsSearching)
		{
			value = true;
		}
		else if (!_categoryNormalOpenState.TryGetValue(categoryName, out value))
		{
			value = false;
		}
		category.IsOpened = value;
		return category;
	}

	private IEnumerable<PropertyEntry> FindPropertyIntersection()
	{
		IEnumerable<PropertyEntry> enumerable = null;
		if (SingleTarget != null)
		{
			enumerable = from property in FindPropertyEditors(SingleTarget.Properties)
				where CanDisplayProperty(property)
				select property;
		}
		else
		{
			foreach (IPropertyEdit targetObject in TargetObjects)
			{
				IEnumerable<PropertyEntry> enumerable2 = from property in FindPropertyEditors(targetObject.Properties)
					where CanDisplayProperty(property)
					select property;
				enumerable = ((enumerable == null) ? enumerable2 : enumerable.Intersect(enumerable2));
			}
		}
		return enumerable;
	}

	private IEnumerable<PropertyEntry> FindPropertyEditors(IEnumerable<PropertyEntry> entries)
	{
		List<PropertyEntry> list = new List<PropertyEntry>();
		foreach (PropertyEntry entry in entries)
		{
			if (entry.PropertyValueEditor == null)
			{
				entry.PropertyValueEditor = PropertyValueEditorRegistry.GetPropertyValueEditorForType(entry.PropertyType);
			}
			list.Add(entry);
		}
		return list;
	}

	private void PropagateValue(PropertyEntry entry, object value)
	{
		using PropertyEditorTransaction propertyEditorTransaction = new PropertyEditorTransaction();
		List<IPropertyEdit> list = new List<IPropertyEdit>(TargetObjects);
		while (list.Count != 0)
		{
			IPropertyEdit propertyEdit = list.First();
			IPropertyEditContext propertyEditContext = propertyEdit.GetPropertyEditContext();
			if (propertyEditContext != null)
			{
				if (!propertyEditContext.CanBatch(propertyEdit))
				{
					throw new InvalidOperationException("target returned a context which it cannot handle");
				}
				propertyEditorTransaction.BeginCurrent(propertyEditContext);
			}
			PushEdits(entry, value, propertyEditContext, list);
			if (propertyEditContext != null)
			{
				propertyEditorTransaction.CommitCurrent();
			}
		}
		propertyEditorTransaction.Commit();
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void PushEdits(PropertyEntry entry, object value, IPropertyEditContext context, List<IPropertyEdit> targets)
	{
		IPropertyEdit[] array = targets.ToArray();
		IPropertyEdit[] array2 = array;
		foreach (IPropertyEdit propertyEdit in array2)
		{
			if (context == null)
			{
				targets.Remove(propertyEdit);
				propertyEdit.SetPropertyValue(entry, value);
				break;
			}
			if (context.CanBatch(propertyEdit))
			{
				targets.Remove(propertyEdit);
				propertyEdit.SetPropertyValue(entry, value);
			}
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "This is a good place to catch exceptions from property sets")]
	private void OnPropertyValuePropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!(e.PropertyName == "Value"))
		{
			return;
		}
		PropertyValue propertyValue = sender as PropertyValue;
		_currentUpdatingProperty = propertyValue.Parent.PropertyName;
		try
		{
			PropagateValue(propertyValue.Parent, propertyValue.Value);
		}
		catch (Exception)
		{
			propertyValue.PropertyChanged -= OnPropertyValuePropertyChanged;
			MultiPropertyValue mpv = propertyValue as MultiPropertyValue;
			if (mpv != null)
			{
				mpv.Refresh(TargetObjects.Select((IPropertyEdit propertyEdit) => propertyEdit.GetPropertyValue(mpv.Parent)));
			}
			else
			{
				propertyValue.Value = TargetObjects.First().GetPropertyValue(propertyValue.Parent).Value;
			}
			propertyValue.PropertyChanged += OnPropertyValuePropertyChanged;
		}
		finally
		{
			_currentUpdatingProperty = null;
		}
	}

	private void OnNameChanged(object sender, PropertyChangedEventArgs e)
	{
		if (SingleTarget is INameable nameable)
		{
			nameable.SetName(_nameSource.Value);
			_nameSource.PropertyChanged -= OnNameChanged;
			_nameSource.Value = nameable.GetName();
			_nameSource.PropertyChanged += OnNameChanged;
		}
	}

	private IEnumerable<Type> GetInspectedTypesWithDupes()
	{
		foreach (IPropertyEdit pe in TargetObjects)
		{
			yield return pe.ReflectedType;
		}
	}

	private IEnumerable<Type> GetInspectedTypes()
	{
		IEnumerable<Type> inspectedTypesWithDupes = GetInspectedTypesWithDupes();
		if (inspectedTypesWithDupes.Count() == 0)
		{
			return Enumerable.Empty<Type>();
		}
		return inspectedTypesWithDupes.Distinct();
	}

	private void UpdateTypeNameDisplay()
	{
		IEnumerable<Type> inspectedTypes = GetInspectedTypes();
		int num = inspectedTypes.Count();
		string text;
		switch (num)
		{
		case 1:
			text = inspectedTypes.First().Name;
			break;
		case 0:
			text = string.Empty;
			break;
		default:
		{
			string format = (string)((FrameworkElement)this).Resources[(object)"MultiTypeMessage"];
			text = string.Format(CultureInfo.InvariantCulture, format, new object[1] { num });
			break;
		}
		}
		UpdateHeaderImage(inspectedTypes);
		TypeNameDisplay.Text = text;
	}

	private void UpdateNameSource()
	{
		try
		{
			_nameSource.PropertyChanged -= OnNameChanged;
			if (SingleTarget is INameable nameable)
			{
				_nameSource.Value = nameable.GetName();
				return;
			}
			string value;
			if (Enumerable.Count(TargetObjects) == 0)
			{
				value = string.Empty;
			}
			else
			{
				string format = (string)((FrameworkElement)this).Resources[(object)"MultiObjectMessage"];
				value = string.Format(CultureInfo.InvariantCulture, format, new object[1] { Enumerable.Count(TargetObjects) });
			}
			_nameSource.Value = value;
		}
		finally
		{
			_nameSource.PropertyChanged += OnNameChanged;
		}
	}

	private void UpdateObjectNameDisplay()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		BindingMode mode;
		if (SingleTarget is INameable)
		{
			ObjectNameDisplay.IsReadOnly = false;
			mode = (BindingMode)3;
		}
		else
		{
			ObjectNameDisplay.IsReadOnly = true;
			mode = (BindingMode)1;
		}
		Binding val = new Binding("Value");
		val.Source = _nameSource;
		val.Mode = mode;
		((FrameworkElement)ObjectNameDisplay).SetBinding(TextBox.TextProperty, val);
	}

	private void RegisterForCollectionChanged(INotifyCollectionChanged ncc)
	{
		if (ncc != null)
		{
			ncc.CollectionChanged += OnCollectionOfTargetObjectsChanged;
		}
	}

	private void UnregisterForCollectionChanged(INotifyCollectionChanged ncc)
	{
		if (ncc != null)
		{
			ncc.CollectionChanged -= OnCollectionOfTargetObjectsChanged;
		}
	}

	private void RegisterForPropertyValuePropertyChanged(PropertyValue value)
	{
		value.PropertyChanged += OnPropertyValuePropertyChanged;
	}

	private void UnregisterForPropertyValuePropertyChanged(PropertyValue value)
	{
		value.PropertyChanged -= OnPropertyValuePropertyChanged;
	}

	private void OnInspectedObjectsChanged(DependencyPropertyChangedEventArgs e)
	{
		UnregisterForCollectionChanged(e.OldValue as INotifyCollectionChanged);
		RegisterForCollectionChanged(e.NewValue as INotifyCollectionChanged);
		Refresh();
	}

	private void RefreshTargetObjects()
	{
		TargetObjects.ForEach((IPropertyEdit p) =>
		{
			p.PropertyChanged -= OnInspectedObjectPropertyChanged;
		});
		TargetObjects.Clear();
		if (InspectedObjects != null)
		{
			_propertyTargets.AddRange(InspectedObjects);
		}
		TargetObjects.ForEach((IPropertyEdit p) =>
		{
			p.PropertyChanged += OnInspectedObjectPropertyChanged;
		});
	}

	private void UpdateHeaderImage(IEnumerable<Type> inspectedTypes)
	{
		ImageSource val = null;
		val = ((IconRegistry == null) ? null : (inspectedTypes.Count() switch
		{
			0 => IconRegistry.DefaultImage, 
			1 => IconRegistry.GetImageForType(inspectedTypes.First()), 
			_ => IconRegistry.MultiTypeImage, 
		}));
		_headerImage.Source = val;
	}

	private void OnCollectionOfTargetObjectsChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		Refresh();
	}

	private void OnInspectedObjectPropertyChanged(object sender, PropertyChangedEventArgs args)
	{
		if (object.ReferenceEquals(sender, SingleTarget) && args.PropertyName == "Name")
		{
			UpdateNameSource();
		}
		if (!(args.PropertyName != _currentUpdatingProperty))
		{
			return;
		}
		try
		{
			PropertyValue propertyValue = _availablePropertyValues.FirstOrDefault((PropertyValue prop) => prop.Parent.PropertyName == args.PropertyName);
			if (propertyValue == null)
			{
				return;
			}
			propertyValue.PropertyChanged -= OnPropertyValuePropertyChanged;
			MultiPropertyValue mpv = propertyValue as MultiPropertyValue;
			if (mpv != null)
			{
				mpv.Refresh(TargetObjects.Select((IPropertyEdit propertyEdit) => propertyEdit.GetPropertyValue(mpv.Parent)));
			}
			else
			{
				propertyValue.Value = TargetObjects.First().GetPropertyValue(propertyValue.Parent).Value;
			}
			propertyValue.PropertyChanged += OnPropertyValuePropertyChanged;
		}
		catch (InvalidOperationException)
		{
		}
	}

	private void Refresh()
	{
		if (IsKeyboardFocusWithin)
		{
			_refreshPendingFocusChange = true;
			((Control)this).IsEnabled = false;
			return;
		}
		RefreshTargetObjects();
		UpdateNameSource();
		UpdateObjectNameDisplay();
		UpdateTypeNameDisplay();
		BuildAvailableProperties();
	}

	private void OnSearchChanged(object sender, TextChangedEventArgs e)
	{
		TextBox val = (TextBox)((sender is TextBox) ? sender : null);
		if (val == null)
		{
			return;
		}
		bool flag = !string.IsNullOrEmpty(val.Text);
		bool flag2 = !string.IsNullOrEmpty(_search.SearchString);
		_search.SearchString = val.Text;
		RunFilter();
		if (!flag2 && flag)
		{
			OnStartedSearching();
		}
		else if (flag2 && !flag)
		{
			OnStoppedSearching();
		}
		if (flag)
		{
			_categories.ForEach((Category category) =>
			{
				category.IsOpened = true;
			});
		}
	}

	private void OnStartedSearching()
	{
		foreach (Category category in _categories)
		{
			_categoryNormalOpenState[category.CategoryName] = category.IsOpened;
		}
	}

	private void OnStoppedSearching()
	{
		foreach (Category category in _categories)
		{
			if (_categoryNormalOpenState.TryGetValue(category.CategoryName, out var value))
			{
				category.IsOpened = value;
			}
		}
	}

	private void HandleLostFocus(object sender, RoutedEventArgs e)
	{
		if (_refreshPendingFocusChange)
		{
			Verifier.Verify(!IsKeyboardFocusWithin, () =>
			{
				throw new InvalidOperationException();
			});
			_refreshPendingFocusChange = false;
			Refresh();
			((Control)this).IsEnabled = true;
		}
	}

	public PropertyEditor()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected Obj, but got Unknown
		((UIElement)this).AddHandler(UIElement.KeyDownEvent, (Delegate)new KeyEventHandler(HandleKeyDown), true);
		InitializeComponent();
		_propertyTargets = new List<IPropertyEdit>();
		_filter = new PropertyFilter();
		_search = new SearchStringFilterPredicate();
		_filter.Predicates.Add(_search);
		_availablePropertyValues = new List<PropertyValue>();
		_nameSource = new DataModel<string>(string.Empty);
		_nameSource.PropertyChanged += OnNameChanged;
		((UIElement)this).LostFocus += HandleLostFocus;
		ValueDisplay.ItemsSource = _categories;
	}

	private void RunFilter()
	{
		foreach (Category category in _categories)
		{
			category.ApplyFilter(_filter);
		}
		UpdateNoPropertiesText();
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "o", Justification = "TODO")]
	public static IPropertyEdit[] GetSelectedObjects(DependencyObject o)
	{
		while (o != null)
		{
			if (o is PropertyEditor)
			{
				return ((PropertyEditor)(object)o).TargetObjects.ToArray();
			}
			o = VisualTreeHelper.GetParent(o);
		}
		return new IPropertyEdit[0];
	}

	private void OnCategoryOrderChanged(DependencyPropertyChangedEventArgs e)
	{
		IComparer<Category> comparer = e.NewValue as IComparer<Category>;
		CategoryCollection categories = _categories;
		if (comparer != null)
		{
			_categories = new CategoryCollection(comparer);
		}
		else
		{
			_categories = new CategoryCollection();
		}
		_categories.AddMany(categories);
		ValueDisplay.ItemsSource = _categories;
	}

	private void HandleKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)e.Key == 3)
		{
			object originalSource = ((RoutedEventArgs)e).OriginalSource;
			TextBox val = (TextBox)((originalSource is TextBox) ? originalSource : null);
			if (val != null && !val.AcceptsReturn)
			{
				((Control)this).Focus();
			}
		}
	}

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		_isKeyboardFocusWithin = true;
		base.OnGotFocus(e);
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		_isKeyboardFocusWithin = false;
		base.OnLostFocus(e);
	}

	private bool ElementIsSelected(Element e)
	{
		if (SelectionRoot != null)
		{
			DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)SelectionRoot);
			IEnumerable<FrameworkElement> source = editSite.UserInterface.ActiveSelection.Select((IDesignerItem item) => item.View);
			if (!source.Any())
			{
				return object.ReferenceEquals(e, SelectionRootElement);
			}
			return source.Any((FrameworkElement visual) => object.ReferenceEquals(DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)visual), e));
		}
		return false;
	}

	private Divelements.SandRibbon.MenuItem BuildMenuItem(Element e, string marginString)
	{
		Divelements.SandRibbon.MenuItem menuItem = new Divelements.SandRibbon.MenuItem();
		menuItem.IsChecked = ElementIsSelected(e);
		if (e is IQualifiedObject qualifiedObject)
		{
			menuItem.Text = marginString + qualifiedObject.Name.ToString();
		}
		else
		{
			menuItem.Text = marginString + e.ToString();
		}
		((FrameworkElement)menuItem).Tag = e;
		return menuItem;
	}

	private void PreOrderHierarchyWalk(Element e, string marginString)
	{
		if (e == null)
		{
			return;
		}
		if (e is IPropertyEdit propertyEdit && propertyEdit is IViewElement { Selectable: not false })
		{
			Divelements.SandRibbon.MenuItem menuItem = BuildMenuItem(e, marginString);
			((Control)menuItem).IsTabStop = false;
			menuItem.Activate += OnSelectedItemActivate;
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)_selector).Items).Add((object)menuItem);
			marginString += "    ";
		}
		foreach (Element child in e.Children)
		{
			PreOrderHierarchyWalk(child, marginString);
		}
	}

	private void OnSelectedItemActivate(object sender, ActivateEventArgs e)
	{
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)SelectionRoot);
		SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)editSite.UserInterface.ActiveDocumentEditor.Designer);
		if (selectionTool != null)
		{
			Element element = ((FrameworkElement)(Divelements.SandRibbon.MenuItem)sender).Tag as Element;
			if (object.ReferenceEquals(SelectionRootElement, element))
			{
				selectionTool.DeselectAll();
			}
			else
			{
				selectionTool.SelectItem(element, deselectOthers: true);
			}
		}
	}

	private void OnSelectorDropDownOpened(object sender, EventArgs e)
	{
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)_selector).Items).Clear();
		PreOrderHierarchyWalk(SelectionRootElement, string.Empty);
	}

	[DebuggerNonUserCode]
	static PropertyEditor()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
	}
}
