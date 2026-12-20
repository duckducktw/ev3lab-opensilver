using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Design;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.SourceModel.SilverlightSupport;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class MethodCallControl : UserControl
{
	private BindingHelper _modelBinding;

	private BindingHelper _iconBinding;



	private MethodCall MethodCall => ((FrameworkElement)this).DataContext as MethodCall;

	public VirtualInstrument VI
	{
		get
		{
			if (MethodCall != null)
			{
				return MethodCall.SelectedMethod as VirtualInstrument;
			}
			return null;
		}
	}

	public MethodCallControl()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		InitializeComponent();
		DesigntimeCanvas.AddPreviewMouseDoubleClick((DependencyObject)(object)this, MethodCallControl_MouseDoubleClick);
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
		_modelBinding = new BindingHelper();
		_modelBinding.PropertyChanged += MethodCallPropertyChanged;
		_iconBinding = new BindingHelper();
		_iconBinding.PropertyChanged += Icon_PropertyChanged;
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		_modelBinding.Value = null;
		_iconBinding.Value = null;
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		_modelBinding.Value = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)this);
		if (VI != null)
		{
			_iconBinding.Value = VI.Icon;
		}
		UpdateIcon();
	}

	private void MethodCallPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "SelectedMethod")
		{
			if (sender is MethodCall { SelectedMethod: VirtualInstrument selectedMethod })
			{
				_iconBinding.Value = selectedMethod.Icon;
			}
			UpdateIcon();
		}
	}

	private void UpdateIcon()
	{
		_iconPresenter.Content = CreateIcon();
	}

	private FrameworkElement CreateIcon()
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected Obj, but got Unknown
		if (DesignerEditControl.GetDesigner((DependencyObject)(object)this) != null)
		{
			if (!(DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)this) is MethodCall methodCall))
			{
				return null;
			}
			if (methodCall.SelectedMethod is VirtualInstrument virtualInstrument)
			{
				return virtualInstrument.Icon.GetDisplayPanel();
			}
			if (methodCall.SelectedMethod is BuiltinMethodInfo builtinMethodInfo)
			{
				string empty = string.Empty;
				empty = ((!(Attribute.GetCustomAttribute(builtinMethodInfo.CompiledMethod, typeof(VirtualInstrumentAttribute)) is VirtualInstrumentAttribute virtualInstrumentAttribute)) ? (builtinMethodInfo.CompiledMethod.DeclaringType.FullName + "." + builtinMethodInfo.CompiledMethod.Name) : virtualInstrumentAttribute.IconResource);
				if (!string.IsNullOrEmpty(empty))
				{
					DocumentEditSite.GetEditSite((DependencyObject)(object)this);
				}
			}
			return (FrameworkElement)((DataTemplate)((FrameworkElement)(object)this).FindResource("MissingIcon")).LoadContent();
		}
		return null;
	}

	private void Icon_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "RuntimeXaml")
		{
			UpdateIcon();
		}
	}

	private Document GetDocument()
	{
		Document result = null;
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		Element element = MethodCall.SelectedMethod as Element;
		if (editSite != null && element != null)
		{
			IDocumentManager exportedValue = editSite.Host.CompositionContainer.GetExportedValue<IDocumentManager>();
			try
			{
				result = exportedValue.BindDocument(element.File);
			}
			catch (ArgumentException)
			{
			}
		}
		return result;
	}

	internal void HandleMouseDoubleClick()
	{
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		if (editSite == null)
		{
			return;
		}
		Document document = GetDocument();
		if (document != null)
		{
			IDocumentManager documentManager = editSite.Host.CompositionContainer.GetExportedValue<IDocumentManager>();
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				documentManager.EditDocument(document, activateExisting: true);
			}));
		}
	}

	private void MethodCallControl_MouseDoubleClick(object sender, MouseButtonEventArgs e)
	{
		HandleMouseDoubleClick();
	}

}
