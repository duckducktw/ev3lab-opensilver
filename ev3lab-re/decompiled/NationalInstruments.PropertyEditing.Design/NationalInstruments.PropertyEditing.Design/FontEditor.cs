using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using NationalInstruments.Windows.Media;

namespace NationalInstruments.PropertyEditing.Design;

public partial class FontEditor : UserControl
{
	private ObservableCollection<EnumInfo> _infos;

	private static Collection<FontStretch> _stretches;

	private static Collection<FontWeight> _weights;

	public static readonly DependencyProperty FontPropValueProperty = DependencyProperty.Register("FontPropValue", typeof(object), typeof(FontEditor), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is FontEditor fontEditor)
		{
			fontEditor.HandleFontPropValueChanged();
		}
	})));

	public static readonly DependencyProperty FontPropTypeProperty = DependencyProperty.Register("FontPropType", typeof(Type), typeof(FontEditor), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is FontEditor fontEditor)
		{
			fontEditor.OnEnumTypeChanged();
		}
	})));



	public object FontPropValue
	{
		get
		{
			return ((DependencyObject)this).GetValue(FontPropValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FontPropValueProperty, value);
		}
	}

	public Type FontPropType
	{
		get
		{
			return (Type)((DependencyObject)this).GetValue(FontPropTypeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FontPropTypeProperty, (object)value);
		}
	}

	public FontEditor()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		InitializeComponent();
		((ItemsControl)_Combo).DisplayMemberPath = "Name";
		((Selector)_Combo).SelectionChanged += OnSelectionChanged;
		_infos = new ObservableCollection<EnumInfo>();
		((ItemsControl)_Combo).ItemsSource = _infos;
		_stretches = new Collection<FontStretch>();
		_weights = new Collection<FontWeight>();
	}

	private void HandleFontPropValueChanged()
	{
		UpdateComboBoxValue();
	}

	private void UpdateComboBoxValue()
	{
		if (FontPropValue == null)
		{
			((Selector)_Combo).SelectedItem = null;
			return;
		}
		foreach (EnumInfo item in (PresentationFrameworkCollection<object>)(object)((ItemsControl)_Combo).Items)
		{
			if (item.Value.Equals(FontPropValue))
			{
				((Selector)_Combo).SelectedItem = item;
				break;
			}
		}
	}

	private void OnEnumTypeChanged()
	{
		InitComboBox();
		UpdateComboBoxValue();
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private object GetPropertyAtIndex(int index, DependencyProperty prop)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		TextBlock val = new TextBlock();
		Style val2 = new Style(typeof(TextBlock));
		Setter val3 = new Setter(prop, (object)index);
		((PresentationFrameworkCollection<SetterBase>)(object)val2.Setters).Add((SetterBase)(object)val3);
		((FrameworkElement)val).Style = val2;
		return ((DependencyObject)val).GetValue(prop);
	}

	private void InitComboBox()
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		switch (FontPropType.Name)
		{
		case "FontStretch":
		{
			for (int j = 1; j <= 9; j++)
			{
				FontStretch val2;
				if (_stretches.Count >= j)
				{
					val2 = _stretches[j - 1];
				}
				else
				{
					val2 = (FontStretch)GetPropertyAtIndex(j, TextBlock.FontStretchProperty);
					_stretches.Insert(j - 1, val2);
				}
				_infos.Add(new EnumInfo(((object)val2/*cast due to constrained. prefix*/).ToString(), val2));
			}
			break;
		}
		case "FontStyle":
			_infos.Add(new EnumInfo(((object)FontStyles.Italic/*cast due to constrained. prefix*/).ToString(), FontStyles.Italic));
			_infos.Add(new EnumInfo(((object)FontStyles.Normal/*cast due to constrained. prefix*/).ToString(), FontStyles.Normal));
			break;
		case "FontWeight":
		{
			for (int i = 1; i <= 9; i++)
			{
				FontWeight val;
				if (_weights.Count > i)
				{
					val = _weights[i - 1];
				}
				else
				{
					val = (FontWeight)GetPropertyAtIndex(i * 100, TextBlock.FontWeightProperty);
					_weights.Insert(i - 1, val);
				}
				_infos.Add(new EnumInfo(((object)val/*cast due to constrained. prefix*/).ToString(), val));
			}
			break;
		}
		case "FontFamily":
		{
			ICollection<FontFamily> systemFontFamilies = System.Windows.Media.Fonts.SystemFontFamilies;
			{
				foreach (FontFamily item in systemFontFamilies)
				{
					_infos.Add(new EnumInfo(((object)item).ToString(), item));
				}
				break;
			}
		}
		}
	}

	private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)_Combo).SelectedItem is EnumInfo enumInfo && !object.Equals(enumInfo.Value, FontPropValue))
		{
			FontPropValue = enumInfo.Value;
		}
	}

	[DebuggerNonUserCode]
	static FontEditor()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
	}
}
