using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.LabVIEW.VI.Design.CommandBar;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class VIIconEditorControl : VIXamlDocumentEditControl
{
	public override DesignerEditControl Designer => _designer;

	public static readonly RibbonCommand ShowIconPropertiesCommand = DocumentCommands.CreateRibbonCommand("VI Data", typeof(VIIconEditorControl), "Designer/Resources/ShowVIData_32x32.png", "Designer/Resources/ShowVIData_32x32.png");

	public static readonly RibbonCommand IncreaseIconWidthCommand = DocumentCommands.CreateRibbonCommand("Increase Width", typeof(VIIconEditorControl), "Designer/Resources/IncreaseIconWidth_16x16.png", "Designer/Resources/IncreaseIconWidth_16x16.png");

	public static readonly RibbonCommand IncreaseIconHeightCommand = DocumentCommands.CreateRibbonCommand("Increase Height", typeof(VIIconEditorControl), "Designer/Resources/IncreaseIconHeight_16x16.png", "Designer/Resources/IncreaseIconHeight_16x16.png");

	public static readonly RibbonCommand DecreaseIconWidthCommand = DocumentCommands.CreateRibbonCommand("Decrease Width", typeof(VIIconEditorControl), "Designer/Resources/DecreaseIconWidth_16x16.png", "Designer/Resources/DecreaseIconWidth_16x16.png");

	public static readonly RibbonCommand DecreaseIconHeightCommand = DocumentCommands.CreateRibbonCommand("Decrease Height", typeof(VIIconEditorControl), "Designer/Resources/DecreaseIconHeight_16x16.png", "Designer/Resources/DecreaseIconHeight_16x16.png");

	public static readonly RibbonCommand ResetToDefaultCommand = DocumentCommands.CreateRibbonCommand("Reset to Default", typeof(VIIconEditorControl), "Designer/Resources/ResetToDefaultIcon_32x32.png", "Designer/Resources/ResetToDefaultIcon_16x16.png");

	public static readonly RibbonCommand AlignLeftCommand = DocumentCommands.CreateRibbonCommand("Left", typeof(VIIconEditorControl), null, null);

	public static readonly RibbonCommand AlignCenterHorizontalCommand = DocumentCommands.CreateRibbonCommand("Center", typeof(VIIconEditorControl), null, null);

	public static readonly RibbonCommand AlignRightCommand = DocumentCommands.CreateRibbonCommand("Right", typeof(VIIconEditorControl), null, null);

	public static readonly RibbonCommand AlignStretchHorizontalCommand = DocumentCommands.CreateRibbonCommand("Stretch", typeof(VIIconEditorControl), null, null);

	public static readonly RibbonCommand AlignTopCommand = DocumentCommands.CreateRibbonCommand("Top", typeof(VIIconEditorControl), null, null);

	public static readonly RibbonCommand AlignCenterVerticalCommand = DocumentCommands.CreateRibbonCommand("Center", typeof(VIIconEditorControl), null, null);

	public static readonly RibbonCommand AlignBottomCommand = DocumentCommands.CreateRibbonCommand("Bottom", typeof(VIIconEditorControl), null, null);

	public static readonly RibbonCommand AlignStretchVerticalCommand = DocumentCommands.CreateRibbonCommand("Stretch", typeof(VIIconEditorControl), null, null);

	private FrontPanelHelpers _frontPanelHelper;

	private Lazy<StandardShowPropertiesRibbonGroup> _standardShowPropertiesRibbonGroup = new Lazy<StandardShowPropertiesRibbonGroup>();







	public VirtualInstrument VI => (VirtualInstrument)((VIDocument)EditorInfo.Document).SourceFile.MainDefinition;

	public VIIconEditorControl()
	{
		InitializeComponent();
		_frontPanelHelper = new FrontPanelHelpers();
		_frontPanelHelper.EditControl = this;
		AddCommandBindings();
		SelectionTool.SetClickSelectionThreshold((DependencyObject)(object)this, 0.1);
	}

	protected override void Dispose(bool disposing)
	{
		if (_frontPanelHelper.EditCanvas != null)
		{
			DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)_frontPanelHelper.EditCanvas);
			Panel val = (Panel)(object)((parent is Panel) ? parent : null);
			XamlElement xamlElement = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_frontPanelHelper.EditCanvas) as XamlElement;
			xamlElement.RemoveView((DependencyObject)(object)val);
			((PresentationFrameworkCollection<UIElement>)(object)val.Children).Remove((UIElement)(object)_frontPanelHelper.EditCanvas);
		}
		base.Dispose(disposing);
	}

	private void AddCommandBindings()
	{
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ResetToDefaultCommand, ResetToDefault));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(DocumentCommands.Group, _frontPanelHelper.OnGroup, _frontPanelHelper.OnUpdateGroup));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(DocumentCommands.Ungroup, _frontPanelHelper.OnUngroup, _frontPanelHelper.OnUpdateUngroup));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(DocumentCommands.MoveToFront, _frontPanelHelper.OnMoveToFront, _frontPanelHelper.OnUpdateMoveToFront));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(DocumentCommands.BringForward, _frontPanelHelper.OnBringForward, _frontPanelHelper.OnUpdateBringForward));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(DocumentCommands.MoveToBack, _frontPanelHelper.OnMoveToBack, _frontPanelHelper.OnUpdateMoveToBack));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(DocumentCommands.SendBackwards, _frontPanelHelper.OnSendBackwards, _frontPanelHelper.OnUpdateSendBackwards));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ShowIconPropertiesCommand, ShowIconProperties));
	}

	protected override void Initialize()
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		base.Initialize();
		VIDocument vIDocument = (VIDocument)EditorInfo.Document;
		VirtualInstrument vI = VI;
		_ = vIDocument.Host;
		((FrameworkElement)this).DataContext = vI.Icon.IconCanvasProxy;
		object? obj = Activator.CreateInstance(vI.Icon.IconCanvasProxy.ReflectedType);
		Panel val = (Panel)((obj is Panel) ? obj : null);
		((FrameworkElement)val).Name = "IconCanvas";
		((FrameworkElement)val).VerticalAlignment = (VerticalAlignment)0;
		_frontPanelHelper.EditCanvas = val;
		((FrameworkElement)val).Loaded += HandleCanvasLoaded;
		TerminalDisplayTool terminalDisplayTool = new TerminalDisplayTool(vI);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)terminalDisplayTool._iconEditorGrid).Children).Add((UIElement)(object)val);
		Designer.EditPanel = (Panel)(object)terminalDisplayTool;
		vI.Icon.IconCanvasProxy.AddProxiedObject(val);
		((FrameworkElement)_subVIPreview).DataContext = vI;
		((FrameworkElement)_unplacedItems).DataContext = vI.Icon;
	}

	private void HandleCanvasLoaded(object sender, RoutedEventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		FrameworkElement val = (FrameworkElement)((sender is FrameworkElement) ? sender : null);
		((UIElement)(object)this).RaiseEvent(new ModelVisualAddedEventArgs((DependencyObject)(object)val, null));
		val.Loaded -= HandleCanvasLoaded;
	}

	protected override Control CreateDefaultTool()
	{
		AutoTool autoTool = new AutoTool();
		Collection<IDesignerTool> collection = new Collection<IDesignerTool>();
		collection.Add(new PlacementTool());
		collection.Add(new TextTool());
		collection.Add(new SelectionTool());
		autoTool.Tools = collection;
		return (Control)(object)autoTool;
	}

	public override ICollection<Control> CreateRibbonBars()
	{
		List<Control> list = new List<Control>();
		if ((object)VI.Icon.IconCanvasProxy.ReflectedType != typeof(Canvas))
		{
			IconTemplateRibbonGroup item = new IconTemplateRibbonGroup(this);
			list.Add((Control)(object)item);
		}
		list.Add((Control)(object)new IconAppearanceRibbonGroup(new IconEditor(VI.Icon.IconCanvasProxy)));
		list.Add((Control)(object)new VIOptionsRibbonBar());
		list.Add((Control)(object)new IconShowPropertiesRibbonGroup());
		return list;
	}

	public override IEnumerable<Control> CreateRibbonContent(IEnumerable<IDesignerItem> selection)
	{
		List<Control> list = new List<Control>();
		IEnumerable<Control> enumerable = base.CreateRibbonContent(selection);
		if (enumerable != null)
		{
			list.AddRange(enumerable);
		}
		AddStyleRibbonContent(list, selection.Select((IDesignerItem item) => item.View).ToArray());
		AddAdvancedPropertiesRibbonContent(list);
		if (selection.All((IDesignerItem x) => ((DependencyObject)(object)VI.Icon.IconCanvas).IsAncestorOf((DependencyObject)(object)x.View)))
		{
			StandardArrangementRibbonGroup standardArrangementRibbonGroup = new StandardArrangementRibbonGroup();
			RibbonPlacementProperties.SetContextualTabName((DependencyObject)(object)standardArrangementRibbonGroup, VIXamlDocumentEditControl.FrontPanelEditingContext);
			RibbonPlacementProperties.SetContextualTabIndex((DependencyObject)(object)standardArrangementRibbonGroup, 1);
			list.Add((Control)(object)standardArrangementRibbonGroup);
		}
		return list;
	}

	public void ResetToDefault(object sender, ExecutedRoutedEventArgs e)
	{
		using IActiveTransaction activeTransaction = VI.Icon.TransactionManager.BeginTransaction("Reset icon to default", TransactionPurpose.User);
		VI.Icon.ResetToDefault();
		activeTransaction.Commit();
	}

	public void ShowIconProperties(object sender, ExecutedRoutedEventArgs e)
	{
		DocumentEditSite.GetEditSite((DependencyObject)(object)this).ShowToolWindow(DataItemsGrid.WindowID, activate: true);
	}

	public void ApplyIconTemplate(object sender, ExecutedRoutedEventArgs e)
	{
		if (e.Command is ApplyTemplateCommand { Template: var template })
		{
			Panel template2 = (Panel)(object)((template is Panel) ? template : null);
			using IActiveTransaction activeTransaction = VI.Icon.TransactionManager.BeginTransaction("Apply icon template", TransactionPurpose.User);
			VI.Icon.ApplyIconTemplate(template2);
			activeTransaction.Commit();
		}
	}

}
