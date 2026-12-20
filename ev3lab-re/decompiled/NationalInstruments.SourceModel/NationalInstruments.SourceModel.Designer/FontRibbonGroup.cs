using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Shapes;
using Divelements.SandRibbon;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.Windows.Media;

namespace NationalInstruments.SourceModel.Designer;

public partial class FontRibbonGroup : NationalInstruments.ShellControls.Ribbon.RibbonGroup, IWeakEventListener
{
	private static PropertyIdentifier _fontFamilyIdentifier = new PropertyIdentifier("FontFamily");

	private static PropertyIdentifier _fontSizeIdentifier = new PropertyIdentifier("FontSize");

	private static PropertyIdentifier _fontWeightIdentifier = new PropertyIdentifier("FontWeight");

	private static PropertyIdentifier _fontStyleIdentifier = new PropertyIdentifier("FontStyle");

	private static PropertyIdentifier _foregroundIdentifier = new PropertyIdentifier("Foreground");

	private static Brush _lastFontBrush = (Brush)(object)Brushes.Black;

	private List<XamlElement> _selectedModels;

	private List<FrameworkElement> _selectedElements;









	private ITransactionManager TransactionManager => _selectedModels.First().TransactionManager;

	public FontRibbonGroup(IEnumerable<FrameworkElement> elements)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		_selectedModels = new List<XamlElement>(elements.Select((FrameworkElement element) => (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)element)));
		_selectedElements = new List<FrameworkElement>(elements);
		InitializeComponent();
		RegisterForPropertyChanges();
		PopulateFontCombo();
		((FrameworkElement)this).Loaded += OnLoaded;
	}

	private void RegisterForPropertyChanges()
	{
		foreach (XamlElement selectedModel in _selectedModels)
		{
			PropertyChangedEventManager.AddListener(selectedModel, this, string.Empty);
		}
	}

	private void OnFamilyComboSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems == null || e.AddedItems.Count <= 0)
		{
			return;
		}
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("change family", TransactionPurpose.User);
		foreach (XamlElement selectedModel in _selectedModels)
		{
			selectedModel.SetValueProperty(_fontFamilyIdentifier, e.AddedItems[0]);
		}
		activeTransaction.Commit();
	}

	private void OnFontSizeComboSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems == null || e.AddedItems.Count <= 0)
		{
			return;
		}
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("font size change", TransactionPurpose.User);
		foreach (XamlElement selectedModel in _selectedModels)
		{
			selectedModel.SetValueProperty(_fontSizeIdentifier, e.AddedItems[0]);
		}
		activeTransaction.Commit();
	}

	private void InitializeFontFamily()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		FontFamily val = null;
		bool flag = true;
		foreach (XamlElement selectedModel in _selectedModels)
		{
			FontFamily val2 = (FontFamily)selectedModel.GetValueProperty(_fontFamilyIdentifier);
			if (flag)
			{
				val = val2;
				flag = false;
			}
			else if (val.Source != val2.Source)
			{
				val = null;
				break;
			}
		}
		SendFontFamilyToUI(val);
	}

	private void InitializeFontSize()
	{
		double? num = null;
		bool flag = true;
		foreach (XamlElement selectedModel in _selectedModels)
		{
			double num2 = (double)selectedModel.GetValueProperty(_fontSizeIdentifier);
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
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		FontWeight? val = null;
		bool flag = true;
		foreach (XamlElement selectedModel in _selectedModels)
		{
			FontWeight val2 = (FontWeight)selectedModel.GetValueProperty(_fontWeightIdentifier);
			if (flag)
			{
				val = val2;
				flag = false;
				continue;
			}
			FontWeight? val3 = val;
			FontWeight val4 = val2;
			if (val3.HasValue && !(val3.GetValueOrDefault() != val4))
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
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		FontStyle? val = null;
		bool flag = true;
		foreach (XamlElement selectedModel in _selectedModels)
		{
			FontStyle val2 = (FontStyle)selectedModel.GetValueProperty(_fontStyleIdentifier);
			if (flag)
			{
				val = val2;
				flag = false;
				continue;
			}
			FontStyle? val3 = val;
			FontStyle val4 = val2;
			if (val3.HasValue && !(val3.GetValueOrDefault() != val4))
			{
				continue;
			}
			val = null;
			break;
		}
		SendFontStyleStateToUI(val);
	}

	private void InitializeFontColor()
	{
		((Shape)_shape).Fill = _lastFontBrush;
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		InitializeFontWeight();
		InitializeFontStyle();
		InitializeFontFamily();
		InitializeFontSize();
		InitializeFontColor();
	}

	private void SendFontSizeToUI(double? fontSize)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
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
			}
		}
		finally
		{
			((Selector)_fontSizeCombo).SelectionChanged += OnFontSizeComboSelectionChanged;
		}
	}

	private void SendFontFamilyToUI(FontFamily fontFamily)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		try
		{
			((Selector)_familyComboBox).SelectionChanged -= OnFamilyComboSelectionChanged;
			if (fontFamily == null)
			{
				((Selector)_familyComboBox).SelectedIndex = -1;
				((Selector)_familyComboBox).SelectedItem = null;
				return;
			}
			int selectedIndex = ((IList<object>)((ItemsControl)_familyComboBox).Items).FindIndex((object family) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return ((FontFamily)family).Source == fontFamily.Source;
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

	private void OnItalicToggled(object sender, ActivateEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		FontStyle val = (_italicToggle.IsChecked ? FontStyles.Italic : FontStyles.Normal);
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("toggle italic", TransactionPurpose.User);
		foreach (XamlElement selectedModel in _selectedModels)
		{
			selectedModel.SetValueProperty(_fontStyleIdentifier, val);
		}
		activeTransaction.Commit();
	}

	private void OnBoldToggled(object sender, ActivateEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		FontWeight val = (_boldToggle.IsChecked ? FontWeights.Bold : FontWeights.Normal);
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("toggle bold", TransactionPurpose.User);
		foreach (XamlElement selectedModel in _selectedModels)
		{
			selectedModel.SetValueProperty(_fontWeightIdentifier, val);
		}
		activeTransaction.Commit();
	}

	private void PopulateFontCombo()
	{
		foreach (FontFamily systemFontFamily in System.Windows.Media.Fonts.SystemFontFamilies)
		{
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)_familyComboBox).Items).Add((object)systemFontFamily);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnBrushPicked(object sender, BrushEventArgs e)
	{
		using (IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("foreground edit", TransactionPurpose.User))
		{
			foreach (XamlElement selectedModel in _selectedModels)
			{
				selectedModel.SetValueProperty(_foregroundIdentifier, e.Brush);
			}
			activeTransaction.Commit();
		}
		BrushEditor.AddToRecentColors(_selectedElements[0], _foregroundIdentifier.Name, e.Brush);
		_lastFontBrush = e.Brush;
		((Shape)_shape).Fill = e.Brush;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void SetCurrentColor(object sender, ActivateEventArgs e)
	{
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("foreground edit", TransactionPurpose.User);
		foreach (XamlElement selectedModel in _selectedModels)
		{
			selectedModel.SetValueProperty(_foregroundIdentifier, _lastFontBrush);
		}
		activeTransaction.Commit();
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnTransparentActivate(object sender, ActivateEventArgs e)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		using IActiveTransaction activeTransaction = TransactionManager.BeginTransaction("foreground edit", TransactionPurpose.User);
		foreach (XamlElement selectedModel in _selectedModels)
		{
			selectedModel.SetValueProperty(_foregroundIdentifier, (object)new SolidColorBrush(Colors.Transparent));
		}
		activeTransaction.Commit();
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
		}
		else if (e.PropertyName == "FontFamily")
		{
			InitializeFontFamily();
		}
		else if (e.PropertyName == "FontSize")
		{
			InitializeFontSize();
		}
		else if (e.PropertyName == "FontWeight")
		{
			InitializeFontWeight();
		}
	}

}
