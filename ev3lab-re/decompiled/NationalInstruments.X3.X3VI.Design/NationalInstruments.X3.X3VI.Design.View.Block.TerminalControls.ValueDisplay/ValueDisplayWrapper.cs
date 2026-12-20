using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Model;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

public partial class ValueDisplayWrapper : UserControl
{
	public static readonly DependencyProperty DefinitionPathProperty = DependencyProperty.Register("DefinitionPath", typeof(string), typeof(ValueDisplayWrapper), new PropertyMetadata((PropertyChangedCallback)OnRefreshRequiringChange));

	public static readonly DependencyProperty X3TypeProperty = DependencyProperty.Register("X3Type", typeof(X3Type), typeof(ValueDisplayWrapper), new PropertyMetadata((PropertyChangedCallback)OnRefreshRequiringChange));

	public static readonly DependencyProperty BindingPathProperty = DependencyProperty.Register("BindingPath", typeof(string), typeof(ValueDisplayWrapper), new PropertyMetadata((PropertyChangedCallback)OnRefreshBindingsRequiringChange));

	public static readonly DependencyProperty InMemoryBindingPathProperty = DependencyProperty.Register("InMemoryBindingPath", typeof(string), typeof(ValueDisplayWrapper), new PropertyMetadata((PropertyChangedCallback)OnRefreshBindingsRequiringChange));

	public static readonly DependencyProperty MultiBindingPathProperty = DependencyProperty.Register("MultiBindingPath", typeof(string), typeof(ValueDisplayWrapper), new PropertyMetadata((PropertyChangedCallback)OnRefreshBindingsRequiringChange));

	public static readonly DependencyProperty ValueDisplayFilterProperty = DependencyProperty.Register("ValueDisplayFilter", typeof(string), typeof(ValueDisplayWrapper), new PropertyMetadata((PropertyChangedCallback)OnRefreshRequiringChange));

	public static readonly DependencyProperty MouseOverProperty = DependencyProperty.Register("MouseOver", typeof(bool), typeof(ValueDisplayWrapper), (PropertyMetadata)null);

	public static readonly DependencyProperty WiredProperty = DependencyProperty.Register("Wired", typeof(bool), typeof(ValueDisplayWrapper), (PropertyMetadata)null);


	public MEFPerformanceCache MEFPerformanceCache { get; set; }

	public IEnumerable<Lazy<IValueDisplayType, IValueDisplayTypeInfo>> ValueDisplayTypes { get; set; }

	public ICompositionHost Host { get; set; }

	public IClient Client { get; set; }

	public DefinitionParser ValueDisplayDefinitionParser { get; set; }

	public string DefinitionPath
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(DefinitionPathProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DefinitionPathProperty, (object)value);
		}
	}

	public X3Type X3Type
	{
		get
		{
			return (X3Type)((DependencyObject)this).GetValue(X3TypeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(X3TypeProperty, (object)value);
		}
	}

	public string BindingPath
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(BindingPathProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BindingPathProperty, (object)value);
		}
	}

	public string InMemoryBindingPath
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(InMemoryBindingPathProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(InMemoryBindingPathProperty, (object)value);
		}
	}

	public string MultiBindingPath
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(MultiBindingPathProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MultiBindingPathProperty, (object)value);
		}
	}

	public string ValueDisplayFilter
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(ValueDisplayFilterProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValueDisplayFilterProperty, (object)value);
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

	private void InitializeFromMEFPerformanceCache(MEFPerformanceCache mefPerforamceCache)
	{
		MEFPerformanceCache = mefPerforamceCache;
		Host = MEFPerformanceCache.Host;
		ValueDisplayTypes = MEFPerformanceCache.ValueDisplayTypes;
		Client = MEFPerformanceCache.Client;
		ValueDisplayDefinitionParser = MEFPerformanceCache.ValueDisplayDefinitionParser;
	}

	public ValueDisplayWrapper()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += ValueDisplayWrapper_FirstLoaded;
		((FrameworkElement)this).DataContextChanged += ValueDisplayWrapper_DataContextChanged;
	}

	private void ValueDisplayWrapper_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		Refresh();
	}

	private void ValueDisplayWrapper_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			MEFPerformanceCache exportedValue = DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.GetExportedValue<MEFPerformanceCache>();
			InitializeFromMEFPerformanceCache(exportedValue);
			((FrameworkElement)this).Loaded -= ValueDisplayWrapper_FirstLoaded;
			Refresh();
		}
	}

	private static void OnRefreshRequiringChange(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		ValueDisplayWrapper valueDisplayWrapper = (ValueDisplayWrapper)(object)sender;
		valueDisplayWrapper.Refresh();
	}

	private static void OnRefreshBindingsRequiringChange(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		ValueDisplayWrapper valueDisplayWrapper = (ValueDisplayWrapper)(object)sender;
		valueDisplayWrapper.RefreshBindings();
	}

	private void RefreshBindings()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		if (((UserControl)this).Content is IValueDisplay && BindingPath != null)
		{
			IValueDisplay valueDisplay = (IValueDisplay)((UserControl)this).Content;
			Binding val = new Binding(BindingPath);
			val.Source = ((FrameworkElement)this).DataContext;
			valueDisplay.SetValueBinding(val);
		}
		if (((UserControl)this).Content is IMultiValueDisplay && MultiBindingPath != null)
		{
			IMultiValueDisplay multiValueDisplay = (IMultiValueDisplay)((UserControl)this).Content;
			Binding val2 = new Binding(MultiBindingPath);
			val2.Source = ((FrameworkElement)this).DataContext;
			multiValueDisplay.SetMultiValueBinding(val2);
		}
		if (((UserControl)this).Content is IInMemoryValueDisplay && InMemoryBindingPath != null)
		{
			IInMemoryValueDisplay inMemoryValueDisplay = (IInMemoryValueDisplay)((UserControl)this).Content;
			Binding val3 = new Binding(InMemoryBindingPath);
			val3.Source = ((FrameworkElement)this).DataContext;
			inMemoryValueDisplay.SetInMemoryValueBinding(val3);
		}
	}

	private void ClearBindings()
	{
		if (((UserControl)this).Content is IValueDisplay)
		{
			IValueDisplay valueDisplay = (IValueDisplay)((UserControl)this).Content;
			valueDisplay.SetValueBinding(null);
		}
		if (((UserControl)this).Content is IMultiValueDisplay)
		{
			IMultiValueDisplay multiValueDisplay = (IMultiValueDisplay)((UserControl)this).Content;
			multiValueDisplay.SetMultiValueBinding(null);
		}
		if (((UserControl)this).Content is IInMemoryValueDisplay)
		{
			IInMemoryValueDisplay inMemoryValueDisplay = (IInMemoryValueDisplay)((UserControl)this).Content;
			inMemoryValueDisplay.SetInMemoryValueBinding(null);
		}
	}

	private void Refresh()
	{
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected Obj, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		if (ValueDisplayTypes == null || BindingPath == null)
		{
			return;
		}
		IValueDisplay valueDisplay = null;
		if (!string.IsNullOrEmpty(DefinitionPath) && Path.GetExtension(DefinitionPath).Equals(".custom", StringComparison.OrdinalIgnoreCase))
		{
			string nameWithoutExtension = Path.GetFileNameWithoutExtension(DefinitionPath);
			Lazy<IValueDisplayType, IValueDisplayTypeInfo> lazy = ValueDisplayTypes.Where((Lazy<IValueDisplayType, IValueDisplayTypeInfo> t) =>
			{
				if (!t.Metadata.Identifier.Equals(nameWithoutExtension, StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}
				return (!string.IsNullOrEmpty(t.Metadata.Filter) && !string.IsNullOrEmpty(ValueDisplayFilter)) ? t.Metadata.Filter.Equals(ValueDisplayFilter, StringComparison.Ordinal) : (string.IsNullOrEmpty(t.Metadata.Filter) == string.IsNullOrEmpty(ValueDisplayFilter));
			}).FirstOrDefault();
			if (lazy != null)
			{
				valueDisplay = lazy.Value.Create();
			}
		}
		if (valueDisplay == null)
		{
			bool isArray = X3Type == X3Type.X3BooleanArray || X3Type == X3Type.X3NumericArray;
			valueDisplay = new ValueDisplayImage(DefinitionPath, isArray, MEFPerformanceCache);
			FrameworkElement val = (FrameworkElement)valueDisplay;
			DependencyProperty mouseOverProperty = ValueDisplayImage.MouseOverProperty;
			Binding val2 = new Binding("MouseOver");
			val2.Source = this;
			val.SetBinding(mouseOverProperty, val2);
			FrameworkElement val3 = (FrameworkElement)valueDisplay;
			DependencyProperty wiredProperty = ValueDisplayImage.WiredProperty;
			Binding val4 = new Binding("Wired");
			val4.Source = this;
			val3.SetBinding(wiredProperty, val4);
		}
		if (valueDisplay != null)
		{
			ClearBindings();
			((UserControl)this).Content = (UIElement)valueDisplay;
			RefreshBindings();
		}
	}

	[DebuggerNonUserCode]
	static ValueDisplayWrapper()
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
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected Obj, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected Obj, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected Obj, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected Obj, but got Unknown
	}
}
