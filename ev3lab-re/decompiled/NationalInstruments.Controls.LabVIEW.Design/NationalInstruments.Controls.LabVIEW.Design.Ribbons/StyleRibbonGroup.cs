using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Shapes;
using Divelements.SandRibbon;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.Windows.Media;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[Export(typeof(IStyleRibbonGroup))]
public partial class StyleRibbonGroup : NationalInstruments.ShellControls.Ribbon.RibbonGroup, INotifyPropertyChanged, IWeakEventListener, IStyleRibbonGroup
{
	private Shape[] _shape;
	private NationalInstruments.ShellControls.Ribbon.RibbonPopup[] _pickerPopup;
	private RibbonColorPicker _picker;

	private const int MaxButtons = 6;

	private static PropertyIdentifier _fontFamilyIdentifier = new PropertyIdentifier("FontFamily");

	private static PropertyIdentifier _fontSizeIdentifier = new PropertyIdentifier("FontSize");

	private static PropertyIdentifier _fontWeightIdentifier = new PropertyIdentifier("FontWeight");

	private static PropertyIdentifier _fontStyleIdentifier = new PropertyIdentifier("FontStyle");

	private static Dictionary<string, Brush> _lastBrushes = new Dictionary<string, Brush>();

	private List<XamlElement> _models = new List<XamlElement>();

	private IList<StyleInfoBrushEntry> _brushStyleInfo;

	private IList<StyleInfoValueEntry> _valueStyleInfo;

	private bool _lastValuesInitialized;

	private Brush[] _lastColor;

	private bool[] _colorMixed;



	private Brush[] _brushes;


	private RibbonButton[] _recentColorButtons;

	private object[] _lastValue;

	private bool[] _valueMixed;

	private IRibbonStyleValueEditor[] _valueElements;

	public static readonly DependencyProperty ShowFontInfoProperty = DependencyProperty.Register("ShowFontInfo", typeof(Visibility), typeof(StyleRibbonGroup), new PropertyMetadata((object)(Visibility)0));

	private NationalInstruments.ShellControls.Ribbon.RibbonPopup _lastPopup;








	public IList<XamlElement> Models => _models;

	public Visibility ShowFontInfo
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(ShowFontInfoProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(ShowFontInfoProperty, (object)value);
			NotifyPropertyChanged("ShowFontInfo");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public StyleRibbonGroup()
	{
		InitializeComponent();
		PopulateFontCombo();
	}

	public void UpdateFromElements(IList<FrameworkElement> selectedElements, XamlElementStyleInfo info)
	{
		UnregisterForPropertyChanges();
		_models.Clear();
		selectedElements.ForEach((FrameworkElement s) =>
		{
			_models.Add((XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)s));
		});
		_brushStyleInfo = info.BrushProperties;
		_valueStyleInfo = info.ValueProperties;
		ShowFontInfo = (!info.ShowFontInfo ? Visibility.Collapsed : Visibility.Visible);
		RegisterForPropertyChanges();
		SetButtons();
		SetValues();
		InitializeAllRibbonControls();
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		InitializeAllRibbonControls();
		RegisterForPropertyChanges();
	}

	private void UnregisterForPropertyChanges()
	{
		foreach (XamlElement model in _models)
		{
			PropertyChangedEventManager.RemoveListener(model, this, string.Empty);
		}
	}

	private void RegisterForPropertyChanges()
	{
		foreach (XamlElement model in _models)
		{
			PropertyChangedEventManager.AddListener(model, this, string.Empty);
		}
	}

	private void InitializeAllRibbonControls()
	{
		_lastValuesInitialized = false;
		InitializeFontWeight();
		InitializeFontStyle();
		InitializeFontFamily();
		InitializeFontSize();
		InitializeColors();
		InitializeValues();
		_lastValuesInitialized = true;
	}

	private void InitializeColors()
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected Obj, but got Unknown
		bool flag = true;
		_colorMixed.ForEach((bool v) =>
		{
			v = false;
		});
		foreach (XamlElement model in _models)
		{
			int num = 0;
			foreach (StyleInfoBrushEntry item in _brushStyleInfo)
			{
				object valueProperty = model.GetValueProperty(item.Id);
				Brush val = (Brush)((valueProperty is Brush) ? valueProperty : null);
				if (flag)
				{
					_lastColor[num] = val;
					_brushes[num] = val;
				}
				else if (!_colorMixed[num] && val != _lastColor[num])
				{
					_colorMixed[num] = true;
					_brushes[num] = (Brush)new SolidColorBrush(Colors.Transparent);
				}
				if (_lastBrushes.ContainsKey(item.Id.Name))
				{
					_shape[num].Fill = _lastBrushes[item.Id.Name];
				}
				else
				{
					_lastBrushes.Add(item.Id.Name, val);
					_shape[num].Fill = val;
				}
				num++;
			}
			flag = false;
		}
	}

	private void InitializeValues()
	{
		bool flag = true;
		for (int i = 0; i < _valueMixed.Length; i++)
		{
			_valueMixed[i] = false;
		}
		foreach (XamlElement model in _models)
		{
			int num = 0;
			foreach (StyleInfoValueEntry item in _valueStyleInfo)
			{
				if (!model.PropertyExists(item.Id) || _valueElements[num] == null)
				{
					num++;
					continue;
				}
				object valueProperty = model.GetValueProperty(item.Id);
				if (flag)
				{
					_lastValue[num] = valueProperty;
					_valueElements[num].Value = valueProperty;
				}
				else if (!_valueMixed[num] && !valueProperty.Equals(_lastValue[num]))
				{
					_valueMixed[num] = true;
					_valueElements[num].SetMixed();
				}
				num++;
			}
			flag = false;
		}
	}

	public void SetValue(IRibbonStyleValueEditor editor, object value)
	{
		if (!_lastValuesInitialized)
		{
			return;
		}
		int num = 0;
		IRibbonStyleValueEditor[] valueElements = _valueElements;
		foreach (IRibbonStyleValueEditor ribbonStyleValueEditor in valueElements)
		{
			if (ribbonStyleValueEditor.Equals(editor))
			{
				SetValue(_valueStyleInfo[num].Id, value);
				break;
			}
			num++;
		}
	}

	private void SetValue(PropertyIdentifier id, object value)
	{
		try
		{
			using IActiveTransaction activeTransaction = _models[0].TransactionManager.BeginTransaction("Set value", TransactionPurpose.User);
			foreach (XamlElement model in _models)
			{
				if (model.PropertyExists(id))
				{
					model.SetValueProperty(id, value);
				}
			}
			activeTransaction.Commit();
		}
		catch (ArgumentException)
		{
			InitializeAllRibbonControls();
		}
	}

	private void SetRecentColor(int colorIndex)
	{
		SetColor(_brushStyleInfo[colorIndex].Id, _lastBrushes[_brushStyleInfo[colorIndex].Id.Name]);
	}

	private void SetColor(int colorIndex, Brush color)
	{
		if (_lastValuesInitialized)
		{
			SetColor(_brushStyleInfo[colorIndex].Id, color);
			_lastBrushes[_brushStyleInfo[colorIndex].Id.Name] = color;
			_shape[colorIndex].Fill = color;
		}
	}

	private void SetColor(PropertyIdentifier id, Brush color)
	{
		using IActiveTransaction activeTransaction = _models[0].TransactionManager.BeginTransaction("Set color", TransactionPurpose.User);
		foreach (XamlElement model in _models)
		{
			if (model.PropertyExists(id))
			{
				model.SetValueProperty(id, color);
			}
		}
		activeTransaction.Commit();
	}

	private void InitializeFontFamily()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		if ((int)ShowFontInfo == 1)
		{
			return;
		}
		FontFamily val = null;
		bool flag = true;
		foreach (XamlElement model in _models)
		{
			FontFamily val2 = (FontFamily)model.GetValueProperty(_fontFamilyIdentifier);
			if (flag)
			{
				val = val2;
				flag = false;
			}
			else if (val == null || val2 == null || val.Source != val2.Source)
			{
				val = null;
				break;
			}
		}
		SendFontFamilyToUI(val);
	}

	private void InitializeFontSize()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)ShowFontInfo == 1)
		{
			return;
		}
		double? num = null;
		bool flag = true;
		foreach (XamlElement model in _models)
		{
			double? num2 = (double?)model.GetValueProperty(_fontSizeIdentifier);
			if (flag)
			{
				num = num2;
				flag = false;
			}
			else if (num != num2)
			{
				num = null;
				break;
			}
		}
		SendFontSizeToUI(num);
	}

	private void InitializeFontWeight()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if ((int)ShowFontInfo == 1)
		{
			return;
		}
		FontWeight? val = null;
		bool flag = true;
		foreach (XamlElement model in _models)
		{
			FontWeight? val2 = (FontWeight?)model.GetValueProperty(_fontWeightIdentifier);
			if (flag)
			{
				val = val2;
				flag = false;
				continue;
			}
			FontWeight? val3 = val;
			FontWeight? val4 = val2;
			if (val3.HasValue == val4.HasValue && (!val3.HasValue || !(val3.GetValueOrDefault() != val4.GetValueOrDefault())))
			{
				continue;
			}
			val = null;
			break;
		}
		SendFontBoldStateToUI(val);
	}

	private void InitializeFontStyle()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if ((int)ShowFontInfo == 1)
		{
			return;
		}
		FontStyle? val = null;
		bool flag = true;
		foreach (XamlElement model in _models)
		{
			FontStyle? val2 = (FontStyle?)model.GetValueProperty(_fontStyleIdentifier);
			if (flag)
			{
				val = val2;
				flag = false;
				continue;
			}
			FontStyle? val3 = val;
			FontStyle? val4 = val2;
			if (val3.HasValue == val4.HasValue && (!val3.HasValue || !(val3.GetValueOrDefault() != val4.GetValueOrDefault())))
			{
				continue;
			}
			val = null;
			break;
		}
		SendFontStyleStateToUI(val);
	}

	private void SendFontSizeToUI(double? fontSize)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected Obj, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		try
		{
			((Selector)_fontSizeCombo).SelectionChanged -= OnFontSizeComboSelectionChanged;
			if (fontSize.HasValue)
			{
				int num = ((IList<object>)((ItemsControl)_fontSizeCombo).Items).FindIndex((object item) => (double)item == fontSize);
				if (num == -1)
				{
					((PresentationFrameworkCollection<object>)(object)((ItemsControl)_fontSizeCombo).Items).Insert(0, (object)fontSize);
					((Selector)_fontSizeCombo).SelectedIndex = 0;
				}
				else
				{
					((Selector)_fontSizeCombo).SelectedIndex = num;
				}
			}
			else
			{
				((Selector)_fontSizeCombo).SelectedIndex = -1;
				((Selector)_fontSizeCombo).SelectedItem = null;
			}
		}
		finally
		{
			((Selector)_fontSizeCombo).SelectionChanged += OnFontSizeComboSelectionChanged;
		}
	}

	private FontFamily GetFirstFontFamily(FontFamily family)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		string[] array = family.Source.Split(new char[1] { ',' });
		if (array.Length == 1)
		{
			return family;
		}
		return new FontFamily(array[0]);
	}

	private void SendFontFamilyToUI(FontFamily fontFamily)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		try
		{
			((Selector)_familyComboBox).SelectionChanged -= OnFamilyComboSelectionChanged;
			if (fontFamily == null)
			{
				((Selector)_familyComboBox).SelectedIndex = -1;
				((Selector)_familyComboBox).SelectedItem = null;
				return;
			}
			FontFamily firstFamily = GetFirstFontFamily(fontFamily);
			int selectedIndex = ((IList<object>)((ItemsControl)_familyComboBox).Items).FindIndex((object family) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return ((FontFamily)family).Source == firstFamily.Source;
			});
			((Selector)_familyComboBox).SelectedIndex = selectedIndex;
		}
		finally
		{
			((Selector)_familyComboBox).SelectionChanged += OnFamilyComboSelectionChanged;
		}
	}

	private void SendFontStyleStateToUI(FontStyle? style)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			_italicToggle.Activate -= OnItalicToggled;
			if (style.HasValue)
			{
				Divelements.SandRibbon.Button italicToggle = _italicToggle;
				FontStyle italic = FontStyles.Italic;
				FontStyle? val = style;
				italicToggle.IsChecked = val.HasValue && italic == val.GetValueOrDefault();
			}
			else
			{
				_italicToggle.IsChecked = false;
			}
		}
		finally
		{
			_italicToggle.Activate += OnItalicToggled;
		}
	}

	private void SendFontBoldStateToUI(FontWeight? weight)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			_boldToggle.Activate -= OnBoldToggled;
			if (weight.HasValue)
			{
				Divelements.SandRibbon.Button boldToggle = _boldToggle;
				FontWeight bold = FontWeights.Bold;
				FontWeight? val = weight;
				boldToggle.IsChecked = val.HasValue && bold == val.GetValueOrDefault();
			}
			else
			{
				_boldToggle.IsChecked = false;
			}
		}
		finally
		{
			_boldToggle.Activate += OnBoldToggled;
		}
	}

	private void SetItalic(FontStyle newStyle)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		using IActiveTransaction activeTransaction = _models[0].TransactionManager.BeginTransaction("Set italic", TransactionPurpose.User);
		foreach (XamlElement model in _models)
		{
			if (model.PropertyExists(_fontStyleIdentifier))
			{
				model.SetValueProperty(_fontStyleIdentifier, newStyle);
			}
		}
		activeTransaction.Commit();
	}

	private void SetBold(FontWeight newWeight)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		using IActiveTransaction activeTransaction = _models[0].TransactionManager.BeginTransaction("Set bold", TransactionPurpose.User);
		foreach (XamlElement model in _models)
		{
			if (model.PropertyExists(_fontWeightIdentifier))
			{
				model.SetValueProperty(_fontWeightIdentifier, newWeight);
			}
		}
		activeTransaction.Commit();
	}

	private void SetFontSize(object newSize)
	{
		using IActiveTransaction activeTransaction = _models[0].TransactionManager.BeginTransaction("Set font size", TransactionPurpose.User);
		foreach (XamlElement model in _models)
		{
			if (model.PropertyExists(_fontSizeIdentifier))
			{
				model.SetValueProperty(_fontSizeIdentifier, newSize);
			}
		}
		activeTransaction.Commit();
	}

	private void SetFontFamily(object newFamily)
	{
		using IActiveTransaction activeTransaction = _models[0].TransactionManager.BeginTransaction("Set font family", TransactionPurpose.User);
		foreach (XamlElement model in _models)
		{
			if (model.PropertyExists(_fontFamilyIdentifier))
			{
				model.SetValueProperty(_fontFamilyIdentifier, newFamily);
			}
		}
		activeTransaction.Commit();
	}

	private void PopulateFontCombo()
	{
		ICollection<FontFamily> systemFontFamilies = System.Windows.Media.Fonts.SystemFontFamilies;
		foreach (FontFamily item in systemFontFamilies)
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)_familyComboBox).Items).Add((object)item);
		}
	}

	private void NotifyPropertyChanged(string propname)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propname));
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			OnModelPropertyChanged(sender, (PropertyChangedEventArgs)e);
			return true;
		}
		return false;
	}

	private void OnModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "FontStyle")
		{
			InitializeFontStyle();
			return;
		}
		if (e.PropertyName == "FontFamily")
		{
			InitializeFontFamily();
			return;
		}
		if (e.PropertyName == "FontSize")
		{
			InitializeFontSize();
			return;
		}
		if (e.PropertyName == "FontWeight")
		{
			InitializeFontWeight();
			return;
		}
		bool flag = false;
		foreach (StyleInfoBrushEntry item in _brushStyleInfo)
		{
			if (e.PropertyName == item.Id.Name)
			{
				_lastValuesInitialized = false;
				InitializeColors();
				_lastValuesInitialized = true;
				flag = true;
				break;
			}
		}
		if (flag)
		{
			return;
		}
		foreach (StyleInfoValueEntry item2 in _valueStyleInfo)
		{
			if (e.PropertyName == item2.Id.Name)
			{
				_lastValuesInitialized = false;
				InitializeValues();
				_lastValuesInitialized = true;
				break;
			}
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		((FrameworkElement)this).DataContext = this;
	}

	private void InitButtons()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected Obj, but got Unknown
		_recentColorButtons = new RibbonButton[6];
		_shape = new Shape[6];
		_lastColor = new Brush[6];
		_colorMixed = new bool[6];
		_pickerPopup = new NationalInstruments.ShellControls.Ribbon.RibbonPopup[6];
		_brushes = new Brush[6];
		for (int i = 0; i < 6; i++)
		{
			DataTemplate val = (DataTemplate)((FrameworkElement)this).Resources[(object)"ColorButtonTemplate"];
			if (val == null)
			{
				continue;
			}
			FrameworkElement val2 = (FrameworkElement)val.LoadContent();
			if (val2 != null)
			{
				_pickerPopup[i] = (NationalInstruments.ShellControls.Ribbon.RibbonPopup)val2.FindName("_pickerPopup");
				_pickerPopup[i].BeforeOpen += PopupBeforeOpen;
				_pickerPopup[i].Closed += PopupClosed;
				Shape val3 = (Shape)val2.FindName("_shape");
				if (val3 != null)
				{
					_shape[i] = val3;
				}
				RibbonButton ribbonButton = (RibbonButton)val2.FindName("_recent");
				if (ribbonButton != null)
				{
					ribbonButton.Activate += RecentColorActivate;
					_recentColorButtons[i] = ribbonButton;
				}
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)_colorPanel).Children).Add((UIElement)(object)val2);
			}
		}
	}

	private void PopupBeforeOpen(object sender, BeforeOpenEventArgs args)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		if (_picker == null)
		{
			DataTemplate val = (DataTemplate)((FrameworkElement)this).Resources[(object)"ColorPopup"];
			if (val != null)
			{
				FrameworkElement val2 = (FrameworkElement)val.LoadContent();
				if (val2 != null)
				{
					_picker = (RibbonColorPicker)(object)val2;
				}
			}
			if (_picker == null)
			{
				throw new ArgumentException("Cannot find ribbon color picker");
			}
		}
		if (_lastPopup != null && ((PresentationFrameworkCollection<object>)(object)((ItemsControl)_lastPopup).Items).Contains((object)_picker))
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)_lastPopup).Items).Remove((object)_picker);
		}
		NationalInstruments.ShellControls.Ribbon.RibbonPopup popup = (NationalInstruments.ShellControls.Ribbon.RibbonPopup)sender;
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)popup).Items).Add((object)_picker);
		_lastPopup = popup;
		_picker.BrushPicked -= OnButtonColorPicked;
		_picker.Brush = _brushes[_pickerPopup.FindIndex((NationalInstruments.ShellControls.Ribbon.RibbonPopup p) => p == popup)];
		_picker.BrushPicked += OnButtonColorPicked;
	}

	private void PopupClosed(object sender, EventArgs args)
	{
		NationalInstruments.ShellControls.Ribbon.RibbonPopup ribbonPopup = (NationalInstruments.ShellControls.Ribbon.RibbonPopup)sender;
		if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)ribbonPopup).Items).Contains((object)_picker))
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)ribbonPopup).Items).Remove((object)_picker);
			if (ribbonPopup == _lastPopup)
			{
				_lastPopup = null;
			}
		}
	}

	private void SetButtons()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
		int i = 0;
		if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)_colorPanel).Children).Count == 0)
		{
			InitButtons();
		}
		foreach (StyleInfoBrushEntry item in _brushStyleInfo)
		{
			FrameworkElement val = (FrameworkElement)((PresentationFrameworkCollection<UIElement>)(object)((Panel)_colorPanel).Children)[i];
			RibbonButton ribbonButton = (RibbonButton)val.FindName("_button");
			if (ribbonButton != null)
			{
				ribbonButton.Text = item.Name;
			}
			((UIElement)val).Visibility = (Visibility)0;
			i++;
		}
		for (; i < 6; i++)
		{
			FrameworkElement val2 = (FrameworkElement)((PresentationFrameworkCollection<UIElement>)(object)((Panel)_colorPanel).Children)[i];
			((UIElement)val2).Visibility = (Visibility)1;
		}
	}

	private void RecentColorActivate(object sender, ActivateEventArgs e)
	{
		int recentColor = _recentColorButtons.FindIndex((RibbonButton r) => r == (RibbonButton)sender);
		SetRecentColor(recentColor);
	}

	private void SetValues()
	{
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected Obj, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected Obj, but got Unknown
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		int num = 0;
		if (_valueElements != null)
		{
			for (num = 0; num < _valueElements.Length; num++)
			{
				if (_valueElements[num] != null)
				{
					_valueElements[num].Cleanup();
				}
			}
		}
		num = 0;
		bool flag = false;
		if (_models.Cast<FrontPanelModelElement>().All((FrontPanelModelElement m) => m.GetOwnerElement() != null))
		{
			flag = true;
		}
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)_valuePanel).Children).Clear();
		_valueElements = new IRibbonStyleValueEditor[_valueStyleInfo.Count];
		_lastValue = new object[_valueStyleInfo.Count];
		_valueMixed = new bool[_valueStyleInfo.Count];
		foreach (StyleInfoValueEntry item in _valueStyleInfo)
		{
			if ((object)item.ValueType == typeof(TextAlignment) && flag)
			{
				continue;
			}
			IRibbonStyleValueEditor ribbonStyleValueEditor = MakeValueEditor(item.ValueType, item.Name);
			_valueElements[num] = ribbonStyleValueEditor;
			DataTemplate val = (DataTemplate)((FrameworkElement)this).Resources[(object)ribbonStyleValueEditor.DataTemplateName];
			if (val != null)
			{
				FrameworkElement val2 = (FrameworkElement)val.LoadContent();
				if (val2 != null)
				{
					ribbonStyleValueEditor.Initialize(val2);
					TextBlock val3 = (TextBlock)val2.FindName("_label");
					if (val3 != null)
					{
						val3.Text = item.Name;
					}
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)_valuePanel).Children).Add((UIElement)(object)val2);
				}
			}
			num++;
		}
	}

	private void OnButtonColorPicked(object sender, BrushEventArgs e)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		NationalInstruments.ShellControls.Ribbon.RibbonPopup parent = (NationalInstruments.ShellControls.Ribbon.RibbonPopup)(object)((FrameworkElement)(RibbonColorPicker)sender).Parent;
		int num = _pickerPopup.FindIndex((NationalInstruments.ShellControls.Ribbon.RibbonPopup r) => r == parent);
		SetColor(num, e.Brush);
		BrushEditor.AddToRecentColors((FrameworkElement)_models[0].ProxiedObject, _brushStyleInfo[num].Id.Name, e.Brush);
	}

	private void OnItalicToggled(object sender, ActivateEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		FontStyle italic = (_italicToggle.IsChecked ? FontStyles.Italic : FontStyles.Normal);
		SetItalic(italic);
	}

	private void OnBoldToggled(object sender, ActivateEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		FontWeight bold = (_boldToggle.IsChecked ? FontWeights.Bold : FontWeights.Normal);
		SetBold(bold);
	}

	private void OnFamilyComboSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems != null && e.AddedItems.Count > 0)
		{
			SetFontFamily(e.AddedItems[0]);
		}
	}

	private void OnFontSizeComboSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems != null && e.AddedItems.Count > 0)
		{
			SetFontSize(e.AddedItems[0]);
		}
	}

	public IRibbonStyleValueEditor MakeValueEditor(Type t, string name)
	{
		if ((object)t == typeof(double))
		{
			return new DoubleRibbonStyleValueEditor(this, name);
		}
		if ((object)t == typeof(int))
		{
			return new Int32RibbonStyleValueEditor(this);
		}
		if ((object)t == typeof(bool))
		{
			return new BoolRibbonStyleValueEditor(this);
		}
		if ((object)t == typeof(Thickness))
		{
			return new ThicknessRibbonStyleValueEditor(this);
		}
		if ((object)t == typeof(TextAlignment))
		{
			return new TextAlignmentStyleValueEditor(this);
		}
		if (t.IsEnum)
		{
			return new EnumRibbonStyleValueEditor(this, t);
		}
		return null;
	}

	[DebuggerNonUserCode]
	static StyleRibbonGroup()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
	}
}
