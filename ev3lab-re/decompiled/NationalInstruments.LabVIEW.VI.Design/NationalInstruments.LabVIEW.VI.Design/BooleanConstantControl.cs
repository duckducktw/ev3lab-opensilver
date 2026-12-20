using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public class BooleanConstantControl : Control, IElementPresentation
{
	private ControlTemplate _trueTemplate;

	private ControlTemplate _falseTemplate;

	private FrameworkElement _root;

	public static readonly DependencyProperty DataProperty = DependencyProperty.Register("Data", typeof(bool), typeof(BooleanConstantControl), new PropertyMetadata((object)false, (PropertyChangedCallback)((DependencyObject d, DependencyPropertyChangedEventArgs a) =>
	{
		((BooleanConstantControl)(object)d).UpdateTemplates();
	})));

	private BooleanConstantControlViewModel ViewModel => (BooleanConstantControlViewModel)((FrameworkElement)this).DataContext;

	public bool Data
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(DataProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DataProperty, (object)value);
		}
	}

	public BooleanConstantControl()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded += HandleLoaded;
		DesigntimeCanvas.AddMouseLeftButtonUp((DependencyObject)(object)this, HandleMouseLeftButtonUp);
	}

	public IElementViewModel BindToElement(DesignerEditControl editControl, Element element)
	{
		BooleanConstantControlViewModel booleanConstantControlViewModel = new BooleanConstantControlViewModel((Literal)element);
		Data = booleanConstantControlViewModel.Data;
		booleanConstantControlViewModel.PropertyChanged += HandleViewModelPropertyChanged;
		((FrameworkElement)this).DataContext = booleanConstantControlViewModel;
		UpdateTemplates();
		return booleanConstantControlViewModel;
	}

	public void InitializeElement(Element element)
	{
	}

	private void HandleViewModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Data")
		{
			Data = ((BooleanConstantControlViewModel)sender).Data;
			UpdateTemplates();
		}
	}

	private void UpdateTemplates()
	{
		ControlTemplate val = (Data ? _trueTemplate : _falseTemplate);
		if (((Control)this).Template != val)
		{
			((Control)this).Template = val;
		}
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		if (_trueTemplate == null && _falseTemplate == null)
		{
			object obj = ((FrameworkElement)(object)this).TryFindResource("TrueBooleanConstant");
			_trueTemplate = (ControlTemplate)((obj is ControlTemplate) ? obj : null);
			object obj2 = ((FrameworkElement)(object)this).TryFindResource("FalseBooleanConstant");
			_falseTemplate = (ControlTemplate)((obj2 is ControlTemplate) ? obj2 : null);
		}
		UpdateTemplates();
	}

	public override void OnApplyTemplate()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		_root = (FrameworkElement)base.GetTemplateChild("_root");
		((UIElement)_root).MouseLeftButtonUp += HandleMouseLeftButtonUp;
	}

	private void HandleMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		ViewModel.Data = !ViewModel.Data;
	}

	static BooleanConstantControl()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
	}
}
