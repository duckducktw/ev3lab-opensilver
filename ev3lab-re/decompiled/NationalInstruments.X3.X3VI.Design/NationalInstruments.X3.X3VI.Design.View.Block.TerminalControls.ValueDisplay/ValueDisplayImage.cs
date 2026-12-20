using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Model.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

public partial class ValueDisplayImage : UserControl, IValueDisplay, IMultiValueDisplay
{
	public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(string), typeof(ValueDisplayImage), new PropertyMetadata((PropertyChangedCallback)OnRefreshRequiringChange));

	public static readonly DependencyProperty MultiValueProperty = DependencyProperty.Register("MultiValue", typeof(Dictionary<string, string>), typeof(ValueDisplayImage), new PropertyMetadata((PropertyChangedCallback)OnMultiValueChange));

	public static readonly DependencyProperty MouseOverProperty = DependencyProperty.Register("MouseOver", typeof(bool), typeof(ValueDisplayImage), new PropertyMetadata((PropertyChangedCallback)OnRefreshRequiringChange));

	public static readonly DependencyProperty WiredProperty = DependencyProperty.Register("Wired", typeof(bool), typeof(ValueDisplayImage), new PropertyMetadata((PropertyChangedCallback)OnRefreshRequiringChange));

	private bool _isReallyArray;

	private Dictionary<ValueDisplayPoint, Image> _dynamicImages;




	public MEFPerformanceCache MEFPerformanceCache { get; set; }

	public DefinitionParser ValueDisplayDefinitionParser { get; set; }

	public IClient Client { get; set; }

	public string Value
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(ValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValueProperty, (object)value);
		}
	}

	public Dictionary<string, string> MultiValue
	{
		get
		{
			return (Dictionary<string, string>)((DependencyObject)this).GetValue(MultiValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MultiValueProperty, (object)value);
		}
	}

	public bool MouseOver
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(MouseOverProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MouseOverProperty, (object)value);
		}
	}

	public bool Wired
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(WiredProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(WiredProperty, (object)value);
		}
	}

	private ValueDisplayDefinition ValueDisplayDefinition { get; set; }

	private void InitializeFromMEFPerformanceCache(MEFPerformanceCache mefPerformanceCache)
	{
		MEFPerformanceCache = mefPerformanceCache;
		Client = MEFPerformanceCache.Client;
		ValueDisplayDefinitionParser = MEFPerformanceCache.ValueDisplayDefinitionParser;
	}

	private static void OnRefreshRequiringChange(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		ValueDisplayImage valueDisplayImage = (ValueDisplayImage)(object)sender;
		valueDisplayImage.RefreshImage();
	}

	private static void OnMultiValueChange(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		ValueDisplayImage valueDisplayImage = (ValueDisplayImage)(object)sender;
		if (valueDisplayImage.ValueDisplayDefinition.ThisOrSubDefinitionSpecifiesTerminalName)
		{
			valueDisplayImage.RefreshImage();
		}
	}

	private string GetImagePath(ValueDisplayDefinition definition)
	{
		string terminalName = definition.TerminalName;
		string configuredValue = null;
		if (string.IsNullOrEmpty(terminalName))
		{
			configuredValue = Value;
		}
		else if (MultiValue != null && MultiValue.ContainsKey(terminalName))
		{
			configuredValue = MultiValue[terminalName];
		}
		ValueDisplayEntry valueDisplayEntry = definition.FindFirstEntryMatch(configuredValue, Wired);
		if (valueDisplayEntry == null)
		{
			return null;
		}
		if (valueDisplayEntry.SubDefinition == null)
		{
			return definition.GetImagePath(valueDisplayEntry);
		}
		return GetImagePath(valueDisplayEntry.SubDefinition);
	}

	private void RefreshImage()
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected Obj, but got Unknown
		if (Client == null)
		{
			return;
		}
		if (_isReallyArray)
		{
			IEnumerable<string> enumerable = X3Serialization.GetArrayEntries(Value);
			if (enumerable == null)
			{
				enumerable = Enumerable.Empty<string>();
			}
			{
				foreach (KeyValuePair<ValueDisplayPoint, Image> entryImagePair in _dynamicImages)
				{
					IEnumerable<string> source = enumerable;
					Func<string, bool> predicate = (string t) =>
					{
						KeyValuePair<ValueDisplayPoint, Image> keyValuePair5 = entryImagePair;
						return keyValuePair5.Key.Contains(t);
					};
					bool flag = source.Where(predicate).Any();
					ValueDisplayDefinition valueDisplayDefinition = ValueDisplayDefinition;
					KeyValuePair<ValueDisplayPoint, Image> keyValuePair = entryImagePair;
					string imagePath = valueDisplayDefinition.GetImagePath(keyValuePair.Key);
					string suffixToAdd = (flag ? "Selected" : "Unselected");
					string path = BlockImageHelpers.ConstructImageVariantPath(imagePath, suffixToAdd);
					if (Client.FileExistsCached(path))
					{
						KeyValuePair<ValueDisplayPoint, Image> keyValuePair2 = entryImagePair;
						keyValuePair2.Value.Source = (ImageSource)new BitmapImage(Client.GetUriForFileRead(path));
					}
					else if (flag)
					{
						KeyValuePair<ValueDisplayPoint, Image> keyValuePair3 = entryImagePair;
						keyValuePair3.Value.Source = X3ViewHelper.NameToImageSource("Value_Unknown");
					}
					else
					{
						KeyValuePair<ValueDisplayPoint, Image> keyValuePair4 = entryImagePair;
						keyValuePair4.Value.Source = null;
					}
				}
				return;
			}
		}
		SetImage(GetImagePath(ValueDisplayDefinition));
	}

	private void SetImage(string imagePath)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		if (MouseOver)
		{
			imagePath = BlockImageHelpers.ConstructMouseOverImagePath(imagePath);
		}
		if (Client.FileExistsCached(imagePath))
		{
			_icon.Source = (ImageSource)new BitmapImage(Client.GetUriForFileRead(imagePath));
		}
		else
		{
			_icon.Source = X3ViewHelper.NameToImageSource("Value_Unknown");
		}
	}

	public ValueDisplayImage(string definitionPath, bool isArray, MEFPerformanceCache mefPerformanceCache)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
		InitializeFromMEFPerformanceCache(mefPerformanceCache);
		InitializeComponent();
		ValueDisplayDefinition = ValueDisplayDefinitionParser.ParseValueDisplayDefinition(definitionPath);
		_isReallyArray = isArray && ValueDisplayDefinition.Entries.Where((ValueDisplayEntry t) => t is ValueDisplayPoint).Any();
		if (_isReallyArray)
		{
			_dynamicImages = new Dictionary<ValueDisplayPoint, Image>();
			foreach (ValueDisplayEntry entry in ValueDisplayDefinition.Entries)
			{
				if (entry is ValueDisplayPoint)
				{
					Image val = new Image();
					((FrameworkElement)val).HorizontalAlignment = (HorizontalAlignment)1;
					((FrameworkElement)val).VerticalAlignment = (VerticalAlignment)1;
					val.Stretch = (Stretch)0;
					Image val2 = val;
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children).Add((UIElement)(object)val2);
					_dynamicImages[(ValueDisplayPoint)entry] = val2;
				}
			}
		}
		RefreshImage();
	}

	public void SetValueBinding(Binding b)
	{
		if (b != null)
		{
			((FrameworkElement)this).SetBinding(ValueProperty, b);
		}
		else
		{
			((DependencyObject)this).ClearValue(ValueProperty);
		}
	}

	public void SetMultiValueBinding(Binding b)
	{
		if (b != null)
		{
			((FrameworkElement)this).SetBinding(MultiValueProperty, b);
		}
		else
		{
			((DependencyObject)this).ClearValue(MultiValueProperty);
		}
	}

	[DebuggerNonUserCode]
	static ValueDisplayImage()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected Obj, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
	}
}
