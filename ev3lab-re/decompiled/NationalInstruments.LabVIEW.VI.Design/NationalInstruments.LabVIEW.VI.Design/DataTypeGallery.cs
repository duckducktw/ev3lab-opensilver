using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;
using NationalInstruments.Controls;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class DataTypeGallery : UserControl
{
	private List<DataTypeGalleryItem> _typeItems = new List<DataTypeGalleryItem>();

	private bool _showArray = true;

	private bool _showMultiDimArray = true;

	public static readonly DependencyProperty GalleryEditorProperty = DependencyProperty.Register("GalleryEditor", typeof(IDataTypeEditor), typeof(DataTypeGallery), new PropertyMetadata((object)null, (PropertyChangedCallback)GalleryEditorChanged));

	public static readonly DependencyProperty GalleryEditorSelectedDataTypesProperty = DependencyProperty.Register("GalleryEditorSelectedDataTypes", typeof(HashSet<Type>), typeof(DataTypeGallery), new PropertyMetadata((object)null, (PropertyChangedCallback)GalleryEditorSelectedDataTypesChanged));

	private static readonly IEnumerable<Type> _standardTypeSet = GenerateStandardTypeSet();












	public IDataTypeEditor GalleryEditor
	{
		get
		{
			return (IDataTypeEditor)((DependencyObject)this).GetValue(GalleryEditorProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(GalleryEditorProperty, (object)value);
		}
	}

	private HashSet<Type> GalleryEditorSelectedDataTypes
	{
		get
		{
			return (HashSet<Type>)((DependencyObject)this).GetValue(GalleryEditorSelectedDataTypesProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(GalleryEditorSelectedDataTypesProperty, (object)value);
		}
	}

	private IEnumerable<DataTypeGalleryItem> Types => _typeItems;

	public bool ShowAdaptToType
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			return (int)((UIElement)_adaptToType).Visibility == 0;
		}
		set
		{
			((UIElement)_adaptToType).Visibility = (!value ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	public bool ShowArray
	{
		get
		{
			return _showArray;
		}
		set
		{
			_showArray = value;
		}
	}

	public bool ShowArrayDimEdit
	{
		get
		{
			return _showMultiDimArray;
		}
		set
		{
			_showMultiDimArray = value;
		}
	}

	public bool ShowUsed
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			return (int)((UIElement)_used).Visibility == 0;
		}
		set
		{
			((UIElement)_used).Visibility = (!value ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	public DataTypeGallery()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		InitializeComponent();
		InitializeTypeMap();
		((FrameworkElement)this).Loaded += DataTypeGallery_Loaded;
	}

	private static void GalleryEditorChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		DataTypeGallery dataTypeGallery = (DataTypeGallery)sender;
		dataTypeGallery.OnGalleryEditorChanged((IDataTypeEditor)args.NewValue);
	}

	private void OnGalleryEditorChanged(IDataTypeEditor newValue)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		Binding val = new Binding("SelectedDataTypes");
		val.Source = newValue;
		((FrameworkElement)this).SetBinding(GalleryEditorSelectedDataTypesProperty, val);
	}

	private static void GalleryEditorSelectedDataTypesChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		DataTypeGallery dataTypeGallery = (DataTypeGallery)sender;
		dataTypeGallery.OnGalleryEditorSelectedDataTypesChanged((HashSet<Type>)args.NewValue);
	}

	private void OnGalleryEditorSelectedDataTypesChanged(HashSet<Type> newValue)
	{
		InitializeButtons();
	}

	private RibbonButton GenerateStandardRibbonButton(Type type)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		ImageSource smallImage = DataTypeImages.GetSmallImage(type);
		RibbonButton ribbonButton = new RibbonButton();
		ribbonButton.SmallImage = smallImage;
		((FrameworkElement)ribbonButton).HorizontalAlignment = (HorizontalAlignment)3;
		ribbonButton.Text = TypeToUserDisplayableStringConverter.ToDisplayString(type, TypeStringFormat.Long);
		ribbonButton.Click += HandleSetType;
		return ribbonButton;
	}

	private static IEnumerable<Type> GenerateStandardTypeSet()
	{
		List<Type> list = new List<Type>();
		list.Add(typeof(double));
		list.Add(typeof(float));
		list.Add(typeof(long));
		list.Add(typeof(int));
		list.Add(typeof(short));
		list.Add(typeof(sbyte));
		list.Add(typeof(ulong));
		list.Add(typeof(uint));
		list.Add(typeof(ushort));
		list.Add(typeof(byte));
		list.Add(typeof(bool));
		list.Add(typeof(string));
		return list.OrderBy((Type t) => TypeToUserDisplayableStringConverter.TypeMenuOrder(t));
	}

	private void InitializeTypeMap()
	{
		foreach (Type item in _standardTypeSet)
		{
			RibbonButton ribbonButton = GenerateStandardRibbonButton(item);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_fixedTypesPanel).Children).Add((UIElement)(object)ribbonButton);
			_typeItems.Add(new DataTypeGalleryItem(ribbonButton, item));
		}
	}

	private void DataTypeGallery_Loaded(object sender, RoutedEventArgs e)
	{
		InitializeButtons();
	}

	private void InitializeButtons()
	{
		if (GalleryEditor == null)
		{
			return;
		}
		_numDimensions.ValueChanged -= NumDimensionsValueChanged;
		bool flag = false;
		bool flag2 = false;
		int? value = 0;
		HashSet<Type> hashSet = new HashSet<Type>();
		foreach (Type selectedDataType in GalleryEditor.SelectedDataTypes)
		{
			if (selectedDataType.IsArray)
			{
				flag = true;
				if (value.HasValue)
				{
					if (value.Value == 0)
					{
						value = selectedDataType.GetArrayRank();
					}
					else if (value.Value != selectedDataType.GetArrayRank())
					{
						value = null;
					}
				}
				hashSet.Add(selectedDataType.GetElementType());
			}
			else
			{
				flag2 = true;
				hashSet.Add(selectedDataType);
			}
		}
		if (value.HasValue && value.Value == 0)
		{
			value = 1;
		}
		bool? flag3;
		if (flag2)
		{
			flag3 = (flag ? ((bool?)null) : new bool?(false));
		}
		else
		{
			flag3 = flag;
		}
		((ToggleButton)_array).IsChecked = flag3;
		_numDimensions.Value = value;
		((Control)_numDimensions).IsEnabled = ((ToggleButton)_array).IsChecked.HasValue && ((ToggleButton)_array).IsChecked.Value;
		foreach (DataTypeGalleryItem typeItem in _typeItems)
		{
			typeItem.Checked = hashSet.Contains(typeItem.DataType);
		}
		if (ShowUsed)
		{
			DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
			if (editSite != null)
			{
				IEnumerable<IDataType> source = (from terminal in editSite.UserInterface.ActiveDocument.Envoy.RootScope.GetDescendantsDepthFirst(null).OfType<Terminal>()
					select terminal.DataType).Distinct();
				_typeItems.DeleteWhere((DataTypeGalleryItem t) => ((PresentationFrameworkCollection<object>)(object)_used.Items).Contains((object)t.Visual));
				((PresentationFrameworkCollection<object>)(object)_used.Items).Clear();
				foreach (IDataType item in source.OrderBy((IDataType t) => TypeToUserDisplayableStringConverter.TypeMenuOrder(t.CompiledType)))
				{
					if (item != null && item != BuiltinDataType.Void && (!item.IsArray || item.GetElementType() != BuiltinDataType.Void))
					{
						Type elementType = item.CompiledType;
						if (item.IsArray)
						{
							elementType = item.GetElementType().CompiledType;
						}
						if (_typeItems.FirstOrDefault((DataTypeGalleryItem typeItem) => (object)typeItem.DataType == elementType) == null)
						{
							RibbonButton ribbonButton = GenerateStandardRibbonButton(elementType);
							((FrameworkElement)ribbonButton).Tag = elementType;
							ribbonButton.IsChecked = hashSet.Contains(elementType);
							_typeItems.Add(new DataTypeGalleryItem(ribbonButton, elementType));
							((PresentationFrameworkCollection<object>)(object)_used.Items).Add((object)ribbonButton);
						}
					}
				}
			}
		}
		UpdateActualShowArray(flag3);
		UpdateTypeMapVisibility();
		_numDimensions.ValueChanged += NumDimensionsValueChanged;
	}

	private void UpdateActualShowArray(bool? isArray)
	{
		bool flag;
		bool isEnabled;
		if (GalleryEditor == null || !ShowArray)
		{
			flag = ShowArray;
			isEnabled = true;
		}
		else if (isArray.HasValue && isArray.Value)
		{
			flag = true;
			isEnabled = true;
		}
		else
		{
			flag = false;
			isEnabled = true;
			foreach (Type selectedDataType in GalleryEditor.SelectedDataTypes)
			{
				if (selectedDataType.IsArray)
				{
					flag = true;
					continue;
				}
				Type type = selectedDataType.MakeArrayType();
				PropertyTypeCompatibility propertyTypeCompatibility = GalleryEditor.IsCompatibleType(type);
				if (propertyTypeCompatibility != PropertyTypeCompatibility.IsNotCompatible)
				{
					flag = true;
				}
				if (propertyTypeCompatibility != PropertyTypeCompatibility.IsCompatible)
				{
					isEnabled = false;
				}
			}
		}
		((UIElement)_arrayGrid).Visibility = (!flag ? Visibility.Collapsed : Visibility.Visible);
		if (flag)
		{
			((UIElement)_arrayDim).Visibility = (!ShowArrayDimEdit ? Visibility.Collapsed : Visibility.Visible);
		}
		((Control)_numDimensions).IsEnabled = isEnabled;
		((Control)_array).IsEnabled = isEnabled;
	}

	private void UpdateTypeMapVisibility()
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		IDataTypeEditor galleryEditor = GalleryEditor;
		foreach (DataTypeGalleryItem typeItem in _typeItems)
		{
			PropertyTypeCompatibility propertyTypeCompatibility = galleryEditor.IsCompatibleType(typeItem.DataType);
			((UIElement)typeItem.Visual).Visibility = (propertyTypeCompatibility == PropertyTypeCompatibility.IsNotCompatible ? Visibility.Collapsed : Visibility.Visible);
			((Control)typeItem.Visual).IsEnabled = propertyTypeCompatibility == PropertyTypeCompatibility.IsCompatible;
		}
		if (!ShowUsed)
		{
			return;
		}
		bool isEnabled = false;
		if (_used.Items != null)
		{
			foreach (object item in (PresentationFrameworkCollection<object>)(object)_used.Items)
			{
				Control val = (Control)((item is Control) ? item : null);
				if (val != null && val.IsEnabled && (int)((UIElement)val).Visibility == 0)
				{
					isEnabled = true;
					break;
				}
			}
		}
		((Control)_used).IsEnabled = isEnabled;
	}

	private void HandleSetType(object sender, RoutedEventArgs e)
	{
		Type dataType = _typeItems.First((DataTypeGalleryItem item) => item.Visual == sender).DataType;
		IDataType elementDataType = BuiltinDataType.FromType(dataType);
		GalleryEditor.SetElementDataType(elementDataType);
		InitializeButtons();
	}

	private void HandleArrayChecked(object sender, RoutedEventArgs e)
	{
		if (((ToggleButton)_array).IsChecked.HasValue)
		{
			if (((ToggleButton)_array).IsChecked.Value)
			{
				GalleryEditor.SetArrayMinimumRank1();
			}
			else
			{
				GalleryEditor.SetArrayRank(0);
			}
			InitializeButtons();
		}
	}

	private void NumDimensionsValueChanged(object sender, ValueChangedEventArgs<int?> e)
	{
		if (e.NewValue.HasValue)
		{
			GalleryEditor.SetArrayRank(e.NewValue.Value);
			InitializeButtons();
		}
	}

	[DebuggerNonUserCode]
	static DataTypeGallery()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
	}
}
