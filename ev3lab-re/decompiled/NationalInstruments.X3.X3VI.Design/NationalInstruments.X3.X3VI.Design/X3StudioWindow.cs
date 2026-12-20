using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Divelements.SandDock;
using NationalInstruments.ContextHelp;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.GuidedHelpFramework.ViewModel;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.Shell;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Common;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.ActivityEditor.Design.View;
using NationalInstruments.X3.App;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.DataLogExperiment.DataServices;
using NationalInstruments.X3.DataLogExperiment.ViewModels;
using NationalInstruments.X3.DataLogExperiment.Views.DataLoggingPortal;
using NationalInstruments.X3.DataLogExperiment.Views.Design;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.X3VI.Design.View.App;
using NationalInstruments.X3.X3VI.Design.View.DeviceManager;
using NationalInstruments.X3.X3VI.Design.View.FirmwareUpdater;
using NationalInstruments.X3.X3VI.Design.View.Palette;
using NationalInstruments.X3.X3VI.Design.View.ToolBar;

namespace NationalInstruments.X3.X3VI.Design;

[TemplateVisualState(Name = "SectionContent_Documents", GroupName = "VSG_SectionContent")]
[TemplateVisualState(Name = "RibbonState_Visible", GroupName = "VSG_RibbonState")]
[TemplateVisualState(Name = "RibbonState_Hidden", GroupName = "VSG_RibbonState")]
public class X3StudioWindow : StudioWindow, IGraphProgrammingWindow, IWeakEventListener, IShowX3PopupOverlay, IShowHideSheetOfGlass, IHaveActivityControl, ICreatePrintImage
{
	private const int RevertTimeWindow = 500;

	public static readonly RibbonCommand TabThroughTool = new RibbonCommand("TabThroughTool", typeof(X3StudioWindow));

	public static readonly RibbonCommand ShowHideActivity = new RibbonCommand("ShowHideActivity", typeof(X3StudioWindow));

	public static readonly RibbonCommand NewComment = new RibbonCommand("NewComment", typeof(X3StudioWindow));

	public static readonly RibbonCommand UpArrow = new RibbonCommand("UpArrow", typeof(X3StudioWindow));

	public static readonly RibbonCommand DownArrow = new RibbonCommand("DownArrow", typeof(X3StudioWindow));

	public static readonly RibbonCommand LeftArrow = new RibbonCommand("LeftArrow", typeof(X3StudioWindow));

	public static readonly RibbonCommand RightArrow = new RibbonCommand("RightArrow", typeof(X3StudioWindow));

	public static readonly RibbonCommand ActivityPreviousSlide = new RibbonCommand("ActivityPreviousSlide", typeof(X3StudioWindow));

	public static readonly RibbonCommand ActivityNextSlide = new RibbonCommand("ActivityNextSlide", typeof(X3StudioWindow));

	public static readonly RibbonCommand ActivityPreviousInstruction = new RibbonCommand("ActivityPreviousInstruction", typeof(X3StudioWindow));

	public static readonly RibbonCommand ActivityNextInstruction = new RibbonCommand("ActivityNextInstruction", typeof(X3StudioWindow));

	public static readonly RibbonCommand ActivityFirstSlide = new RibbonCommand("ActivityFirstSlide", typeof(X3StudioWindow));

	public static readonly RibbonCommand ActivityLastSlide = new RibbonCommand("ActivityLastSlide", typeof(X3StudioWindow));

	public static readonly RibbonCommand ShowHideHardwarePage = new RibbonCommand("ShowHideHardwarePage", typeof(X3StudioWindow));

	public static readonly RibbonCommand DownloadToEV3 = new RibbonCommand("DownloadToEV3", typeof(X3StudioWindow));

	public static readonly RibbonCommand DownloadAndRun = new RibbonCommand("DownloadAndRun", typeof(X3StudioWindow));

	public static readonly RibbonCommand StopEV3 = new RibbonCommand("StopEV3", typeof(X3StudioWindow));

	public static readonly RibbonCommand Screenshot = new RibbonCommand("Screenshot", typeof(X3StudioWindow));

	public static readonly RibbonCommand Prediction = new RibbonCommand("Prediction", typeof(X3StudioWindow));

	public static readonly RibbonCommand PointAnalysis = new RibbonCommand("PointAnalysis", typeof(X3StudioWindow));

	public static readonly RibbonCommand SectionAnalysis = new RibbonCommand("SectionAnalysis", typeof(X3StudioWindow));

	private bool _revertToActivityFocus;

	private bool _revertToActivityFocus2;

	private DateTime _revertStartTime;

	private DateTime _revertStartTime2;

	private bool _mouseDownHandlerSet;

	private X3PopupOverlay _x3popupOverlay;

	[Import]
	public StudioWindowModel StudioWindowModel { get; set; }

	[Import]
	public DeviceModel DeviceModel { get; set; }

	[Import]
	public IApplicationFeatureSet ApplicationFeatureSet { get; set; }

	[Import]
	public InternalGuidedHelpAPI ActivityAPI { get; set; }

	[Import]
	public ContextHelpFramework ContextHelp { get; set; }

	[Import]
	public GuidedHelpJavascriptEngine GuidedHelpJavascriptEngine { get; set; }

	public ActivityWindow ActivityWindow { get; private set; }

	public ActivityControl ActivityControl
	{
		get
		{
			if (ActivityWindow != null)
			{
				return ActivityWindow.ActivityControl;
			}
			return null;
		}
	}

	public GraphProgrammingWindow GraphProgrammingWindow { get; private set; }

	public X3DiagramPaletteDesign Palette { get; private set; }

	public PaletteEquivalent PaletteEquivalent { get; private set; }

	private Grid GraphProgrammingGrid { get; set; }

	private X3DiagramPaletteDesign GraphProgrammingWindowPalette { get; set; }

	private Border GraphProgrammingBackground { get; set; }

	private Grid BelowDocumentsGrid { get; set; }

	private Grid DocumentsGrid { get; set; }

	public NationalInstruments.X3.X3VI.Design.View.ToolBar.ToolBar ToolBar { get; private set; }

	public DeviceControl DeviceControl { get; private set; }

	private Grid SheetOfGlass { get; set; }

	private Grid SheetOfGlass2 { get; set; }

	private Rectangle GraphProgrammingSheetOfGlass { get; set; }

	private Rectangle SpecialWhiteLine { get; set; }

	protected override DockingRules DockingRules
	{
		get
		{
			DockingRules dockingRules = new DockingRules(allowDock: false, allowTab: false, allowFloat: false);
			dockingRules.AllowMerge = false;
			return dockingRules;
		}
	}

	[Import]
	public EditorHelpers EditorHelpers { get; set; }

	public X3StudioWindow()
	{
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(X3StudioWindow);
		RegisterActivityCommandBindings((UIElement)(object)this, allowElsewhere: true);
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(TabThroughTool, OnTabThroughTool));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(TabThroughTool, new KeyGesture(Key.G, System.Windows.Input.ModifierKeys.Control)));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(TabThroughTool, new KeyGesture(Key.G, System.Windows.Input.ModifierKeys.Windows)));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(ShowHideHardwarePage, OnShowHideHardwarePage));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(ShowHideHardwarePage, new KeyGesture(Key.M, System.Windows.Input.ModifierKeys.Control)));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(ShowHideHardwarePage, new KeyGesture(Key.M, System.Windows.Input.ModifierKeys.Windows)));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(DownloadToEV3, OnDownloadToEV3));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(DownloadToEV3, new KeyGesture(Key.D, System.Windows.Input.ModifierKeys.Control)));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(DownloadToEV3, new KeyGesture(Key.D, System.Windows.Input.ModifierKeys.Windows)));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(DownloadAndRun, OnDownloadAndRun));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(DownloadAndRun, new KeyGesture(Key.R, System.Windows.Input.ModifierKeys.Control)));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(DownloadAndRun, new KeyGesture(Key.R, System.Windows.Input.ModifierKeys.Windows)));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(StopEV3, OnStopEV3));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(StopEV3, new KeyGesture(Key.B, System.Windows.Input.ModifierKeys.Control)));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(StopEV3, new KeyGesture(Key.B, System.Windows.Input.ModifierKeys.Windows)));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(NewComment, OnNewComment));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(NewComment, new KeyGesture(Key.J, System.Windows.Input.ModifierKeys.Control)));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(NewComment, new KeyGesture(Key.J, System.Windows.Input.ModifierKeys.Windows)));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(Screenshot, OnScreenshot));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(Screenshot, new KeyGesture(Key.F, System.Windows.Input.ModifierKeys.Control)));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(Screenshot, new KeyGesture(Key.F, System.Windows.Input.ModifierKeys.Windows)));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(Prediction, OnPrediction));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(Prediction, new KeyGesture(Key.T, System.Windows.Input.ModifierKeys.Control)));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(Prediction, new KeyGesture(Key.T, System.Windows.Input.ModifierKeys.Windows)));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(PointAnalysis, OnPointAnalysis));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(PointAnalysis, new KeyGesture(Key.P, System.Windows.Input.ModifierKeys.Control | System.Windows.Input.ModifierKeys.Shift)));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(PointAnalysis, new KeyGesture(Key.P, System.Windows.Input.ModifierKeys.Shift | System.Windows.Input.ModifierKeys.Windows)));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(SectionAnalysis, OnSectionAnalysis));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(SectionAnalysis, new KeyGesture(Key.A, System.Windows.Input.ModifierKeys.Control | System.Windows.Input.ModifierKeys.Shift)));
		((UIElement)(object)this).GetInputBindings().Add(new InputBinding(SectionAnalysis, new KeyGesture(Key.A, System.Windows.Input.ModifierKeys.Shift | System.Windows.Input.ModifierKeys.Windows)));
		((FrameworkElement)this).Loaded += X3StudioWindow_Loaded;
	}

	public void RegisterActivityCommandBindings(UIElement forWho, bool allowElsewhere)
	{
		forWho.GetCommandBindings().Add(new CommandBinding(ShowHideActivity, OnShowHideActivity));
		forWho.GetInputBindings().Add(new InputBinding(ShowHideActivity, new KeyGesture(Key.H, System.Windows.Input.ModifierKeys.Control | System.Windows.Input.ModifierKeys.Shift)));
		forWho.GetInputBindings().Add(new InputBinding(ShowHideActivity, new KeyGesture(Key.H, System.Windows.Input.ModifierKeys.Shift | System.Windows.Input.ModifierKeys.Windows)));
		forWho.GetCommandBindings().Add(new CommandBinding(UpArrow, (object sender, ExecutedRoutedEventArgs e) =>
		{
			ArrowPressed(Key.Up, allowElsewhere);
		}));
		forWho.GetInputBindings().Add(new InputBinding(UpArrow, new KeyGesture(Key.Up, System.Windows.Input.ModifierKeys.None)));
		forWho.GetInputBindings().Add(new InputBinding(UpArrow, new KeyGesture(Key.Up, System.Windows.Input.ModifierKeys.Shift)));
		forWho.GetCommandBindings().Add(new CommandBinding(DownArrow, (object sender, ExecutedRoutedEventArgs e) =>
		{
			ArrowPressed(Key.Down, allowElsewhere);
		}));
		forWho.GetInputBindings().Add(new InputBinding(DownArrow, new KeyGesture(Key.Down, System.Windows.Input.ModifierKeys.None)));
		forWho.GetInputBindings().Add(new InputBinding(DownArrow, new KeyGesture(Key.Down, System.Windows.Input.ModifierKeys.Shift)));
		forWho.GetCommandBindings().Add(new CommandBinding(LeftArrow, (object sender, ExecutedRoutedEventArgs e) =>
		{
			ArrowPressed(Key.Left, allowElsewhere);
		}));
		forWho.GetInputBindings().Add(new InputBinding(LeftArrow, new KeyGesture(Key.Left, System.Windows.Input.ModifierKeys.None)));
		forWho.GetInputBindings().Add(new InputBinding(LeftArrow, new KeyGesture(Key.Left, System.Windows.Input.ModifierKeys.Shift)));
		forWho.GetCommandBindings().Add(new CommandBinding(RightArrow, (object sender, ExecutedRoutedEventArgs e) =>
		{
			ArrowPressed(Key.Right, allowElsewhere);
		}));
		forWho.GetInputBindings().Add(new InputBinding(RightArrow, new KeyGesture(Key.Right, System.Windows.Input.ModifierKeys.None)));
		forWho.GetInputBindings().Add(new InputBinding(RightArrow, new KeyGesture(Key.Right, System.Windows.Input.ModifierKeys.Shift)));
		forWho.GetCommandBindings().Add(new CommandBinding(ActivityPreviousSlide, OnActivityPreviousSlide));
		forWho.GetInputBindings().Add(new InputBinding(ActivityPreviousSlide, new KeyGesture(Key.PageUp, System.Windows.Input.ModifierKeys.None)));
		forWho.GetInputBindings().Add(new InputBinding(ActivityPreviousSlide, new KeyGesture(Key.Up, System.Windows.Input.ModifierKeys.Control)));
		forWho.GetInputBindings().Add(new InputBinding(ActivityPreviousSlide, new KeyGesture(Key.Up, System.Windows.Input.ModifierKeys.Windows)));
		forWho.GetCommandBindings().Add(new CommandBinding(ActivityNextSlide, OnActivityNextSlide));
		forWho.GetInputBindings().Add(new InputBinding(ActivityNextSlide, new KeyGesture(Key.PageDown, System.Windows.Input.ModifierKeys.None)));
		forWho.GetInputBindings().Add(new InputBinding(ActivityNextSlide, new KeyGesture(Key.Down, System.Windows.Input.ModifierKeys.Control)));
		forWho.GetInputBindings().Add(new InputBinding(ActivityNextSlide, new KeyGesture(Key.Down, System.Windows.Input.ModifierKeys.Windows)));
		forWho.GetCommandBindings().Add(new CommandBinding(ActivityPreviousInstruction, OnActivityPreviousInstruction));
		forWho.GetInputBindings().Add(new InputBinding(ActivityPreviousInstruction, new KeyGesture(Key.Left, System.Windows.Input.ModifierKeys.Control)));
		forWho.GetInputBindings().Add(new InputBinding(ActivityPreviousInstruction, new KeyGesture(Key.Left, System.Windows.Input.ModifierKeys.Windows)));
		forWho.GetCommandBindings().Add(new CommandBinding(ActivityNextInstruction, OnActivityNextInstruction));
		forWho.GetInputBindings().Add(new InputBinding(ActivityNextInstruction, new KeyGesture(Key.Right, System.Windows.Input.ModifierKeys.Control)));
		forWho.GetInputBindings().Add(new InputBinding(ActivityNextInstruction, new KeyGesture(Key.Right, System.Windows.Input.ModifierKeys.Windows)));
		forWho.GetCommandBindings().Add(new CommandBinding(ActivityFirstSlide, OnActivityFirstSlide));
		forWho.GetInputBindings().Add(new InputBinding(ActivityFirstSlide, new KeyGesture(Key.Home, System.Windows.Input.ModifierKeys.None)));
		forWho.GetCommandBindings().Add(new CommandBinding(ActivityLastSlide, OnActivityLastSlide));
		forWho.GetInputBindings().Add(new InputBinding(ActivityLastSlide, new KeyGesture(Key.End, System.Windows.Input.ModifierKeys.None)));
	}

	private void X3StudioWindow_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		((FrameworkElement)this).DataContext = StudioWindowModel;
		((FrameworkElement)this).Loaded -= X3StudioWindow_Loaded;
	}

	public override void OnApplyTemplate()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected Obj, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected Obj, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected Obj, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected Obj, but got Unknown
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected Obj, but got Unknown
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		ActivityWindow = (ActivityWindow)(object)base.GetTemplateChild("_activityWindow");
		_x3popupOverlay = (X3PopupOverlay)(object)base.GetTemplateChild("_x3PopupOverlay");
		Palette = (X3DiagramPaletteDesign)(object)base.GetTemplateChild("Part_palette");
		PaletteEquivalent = (PaletteEquivalent)(object)base.GetTemplateChild("Part_paletteEquivalent");
		GraphProgrammingWindow = (GraphProgrammingWindow)(object)base.GetTemplateChild("_graphProgrammingWindow");
		GraphProgrammingGrid = (Grid)base.GetTemplateChild("_graphProgrammingGrid");
		GraphProgrammingWindowPalette = (X3DiagramPaletteDesign)(object)base.GetTemplateChild("_graphProgrammingWindowPalette");
		GraphProgrammingBackground = (Border)base.GetTemplateChild("_graphProgrammingBackground");
		BelowDocumentsGrid = (Grid)base.GetTemplateChild("_belowDocumentsGrid");
		DocumentsGrid = (Grid)base.GetTemplateChild("_documentsGrid");
		ToolBar = (NationalInstruments.X3.X3VI.Design.View.ToolBar.ToolBar)(object)base.GetTemplateChild("_toolbar");
		DeviceControl = (DeviceControl)(object)base.GetTemplateChild("_deviceControl");
		SheetOfGlass = (Grid)base.GetTemplateChild("SheetOfGlass");
		SheetOfGlass2 = (Grid)base.GetTemplateChild("SheetOfGlass2");
		GraphProgrammingSheetOfGlass = (Rectangle)base.GetTemplateChild("_graphProgrammingSheetOfGlass");
		SpecialWhiteLine = (Rectangle)base.GetTemplateChild("_specialWhiteLine");
		GraphProgrammingWindow.PaletteEquivalent = PaletteEquivalent;
		GraphProgrammingWindow.ExpandCanvasEvent += GraphProgrammingWindow_ExpandCanvasEvent;
		GraphProgrammingWindow.ResizeGraphProgrammingEvent += GraphProgrammingWindow_ResizeCanvasEvent;
		((UIElement)DocumentsGrid).GotFocus += DocumentsGrid_GotFocus;
		VisualStateManager.GoToState((Control)(object)this, Enum.GetName(typeof(RibbonState), StudioWindowModel.RibbonState), false);
		RefreshForActiveDocument();
	}

	public void SetRevertToActivityFocus()
	{
		_revertToActivityFocus = true;
		_revertToActivityFocus2 = true;
	}

	private void DocumentsGrid_GotFocus(object sender, RoutedEventArgs e)
	{
		if ((DateTime.Now - _revertStartTime).TotalMilliseconds < 500.0 && ActivityControl != null && ActivityControl.MagicFocusButton != null)
		{
			((Control)ActivityControl.MagicFocusButton).Focus();
		}
		if (_revertToActivityFocus2)
		{
			_revertStartTime2 = DateTime.Now;
			_revertToActivityFocus2 = false;
		}
		if (_revertToActivityFocus && (DateTime.Now - _revertStartTime2).TotalMilliseconds < 500.0 && ActivityControl != null && ActivityControl.MagicFocusButton != null)
		{
			((Control)ActivityControl.MagicFocusButton).Focus();
		}
	}

	public void ShowPopUpSheetOfGlass()
	{
		((UIElement)SheetOfGlass).Visibility = (Visibility)0;
		((UIElement)SheetOfGlass2).Visibility = (Visibility)0;
		((UIElement)((IRootView)UIHelpers.RootVisual).RootView.SheetOfGlassRoot).Visibility = (Visibility)0;
	}

	public void HidePopUpSheetOfGlass()
	{
		((UIElement)SheetOfGlass).Visibility = (Visibility)1;
		((UIElement)SheetOfGlass2).Visibility = (Visibility)1;
		((UIElement)((IRootView)UIHelpers.RootVisual).RootView.SheetOfGlassRoot).Visibility = (Visibility)1;
	}

	public void SetGraphProgrammingSheetVisibility(bool isVisible)
	{
		if (isVisible)
		{
			((UIElement)GraphProgrammingSheetOfGlass).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)GraphProgrammingSheetOfGlass).Visibility = (Visibility)1;
		}
	}

	private void OnTabThroughTool(object sender, ExecutedRoutedEventArgs e)
	{
		ToolBar.TabThroughTools();
	}

	private void OnNewComment(object sender, ExecutedRoutedEventArgs e)
	{
		ToolBar.MakeComment();
		DataLogExperimentViewModel dataLogExperimentViewModel = GetDataLogExperimentViewModel();
		if (dataLogExperimentViewModel != null && !DeviceModel.LockUI)
		{
			ToolBar.MakeDataloggerComment();
		}
	}

	private void OnShowHideActivity(object sender, ExecutedRoutedEventArgs e)
	{
		GuidedHelpViewModel guidedHelpViewModel = GuidedHelpHelper.GetGuidedHelpViewModel(DocumentManager);
		guidedHelpViewModel.Minimized = !guidedHelpViewModel.Minimized;
	}

	private VIDocument GetActiveVIDocument()
	{
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)Application.Current.RootVisual);
		if (editSite == null)
		{
			return null;
		}
		return editSite.UserInterface.ActiveDocument as VIDocument;
	}

	private bool ShouldArrowKeyActivity()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		object focusedElement = FocusManager.GetFocusedElement();
		FrameworkElement val = (FrameworkElement)((focusedElement is FrameworkElement) ? focusedElement : null);
		if (val == null)
		{
			return true;
		}
		if ((val is TextBox && !((TextBox)val).IsReadOnly) || (val is RichTextBox && !((RichTextBox)val).IsReadOnly))
		{
			return false;
		}
		if (VisualTreeWalker.FindAncestorOfType<ActivityWindow>((DependencyObject)(object)val) != null)
		{
			return true;
		}
		return false;
	}

	private void ArrowPressed(Key key, bool allowElsewhere)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected I4, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected I4, but got Unknown
		if (ShouldArrowKeyActivity())
		{
			GuidedHelpViewModel guidedHelpViewModel = GuidedHelpHelper.GetGuidedHelpViewModel(DocumentManager);
			switch ((int)key - 14)
			{
			case 1:
				guidedHelpViewModel.GoToPreviousSlide();
				break;
			case 3:
				guidedHelpViewModel.GoToNextSlide();
				break;
			case 0:
				guidedHelpViewModel.GoToPreviousInstruction();
				break;
			case 2:
				guidedHelpViewModel.GoToNextInstruction();
				break;
			}
			return;
		}
		VIDocument activeVIDocument = GetActiveVIDocument();
		if (activeVIDocument != null)
		{
			switch ((int)key - 14)
			{
			case 1:
				activeVIDocument.UpArrowPressed();
				break;
			case 3:
				activeVIDocument.DownArrowPressed();
				break;
			case 0:
				activeVIDocument.LeftArrowPressed();
				break;
			case 2:
				activeVIDocument.RightArrowPressed();
				break;
			}
		}
	}

	private void OnActivityPreviousSlide(object sender, ExecutedRoutedEventArgs e)
	{
		GuidedHelpViewModel guidedHelpViewModel = GuidedHelpHelper.GetGuidedHelpViewModel(DocumentManager);
		if (!guidedHelpViewModel.Loading)
		{
			guidedHelpViewModel.GoToPreviousSlide();
		}
	}

	private void OnActivityNextSlide(object sender, ExecutedRoutedEventArgs e)
	{
		GuidedHelpViewModel guidedHelpViewModel = GuidedHelpHelper.GetGuidedHelpViewModel(DocumentManager);
		if (!guidedHelpViewModel.Loading)
		{
			guidedHelpViewModel.GoToNextSlide();
		}
	}

	private void OnActivityPreviousInstruction(object sender, ExecutedRoutedEventArgs e)
	{
		GuidedHelpViewModel guidedHelpViewModel = GuidedHelpHelper.GetGuidedHelpViewModel(DocumentManager);
		if (!guidedHelpViewModel.Loading)
		{
			guidedHelpViewModel.GoToPreviousInstruction();
		}
	}

	private void OnActivityNextInstruction(object sender, ExecutedRoutedEventArgs e)
	{
		GuidedHelpViewModel guidedHelpViewModel = GuidedHelpHelper.GetGuidedHelpViewModel(DocumentManager);
		if (!guidedHelpViewModel.Loading)
		{
			guidedHelpViewModel.GoToNextInstruction();
		}
	}

	private void OnActivityFirstSlide(object sender, ExecutedRoutedEventArgs e)
	{
		GuidedHelpViewModel guidedHelpViewModel = GuidedHelpHelper.GetGuidedHelpViewModel(DocumentManager);
		if (!guidedHelpViewModel.Loading)
		{
			guidedHelpViewModel.GoToFirstSlide();
		}
	}

	private void OnActivityLastSlide(object sender, ExecutedRoutedEventArgs e)
	{
		GuidedHelpViewModel guidedHelpViewModel = GuidedHelpHelper.GetGuidedHelpViewModel(DocumentManager);
		if (!guidedHelpViewModel.Loading)
		{
			guidedHelpViewModel.GoToLastSlide();
		}
	}

	private void OnShowHideHardwarePage(object sender, ExecutedRoutedEventArgs e)
	{
		DeviceControl.ToggleHardwarePageExpand();
	}

	private void OnDownloadToEV3(object sender, ExecutedRoutedEventArgs e)
	{
		if (!DeviceModel.LockUI)
		{
			DeviceControl.DownloadProgram();
		}
	}

	private void OnDownloadAndRun(object sender, ExecutedRoutedEventArgs e)
	{
		DeviceControl.DownloadAndRun();
	}

	private void OnStopEV3(object sender, ExecutedRoutedEventArgs e)
	{
		DeviceControl.StopProgram();
	}

	private void OnScreenshot(object sender, ExecutedRoutedEventArgs e)
	{
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
		{
			GetDataLogExperimentViewModel()?.TakeSnapshot();
		}));
	}

	private void OnPrediction(object sender, ExecutedRoutedEventArgs e)
	{
		DataLogExperimentViewModel dataLogExperimentViewModel = GetDataLogExperimentViewModel();
		if (dataLogExperimentViewModel != null && !DeviceModel.LockUI)
		{
			dataLogExperimentViewModel.ToggleEditPredictionMode();
		}
	}

	private void OnSectionAnalysis(object sender, ExecutedRoutedEventArgs e)
	{
		DataLogExperimentViewModel dataLogExperimentViewModel = GetDataLogExperimentViewModel();
		if (dataLogExperimentViewModel != null && !DeviceModel.LockUI)
		{
			dataLogExperimentViewModel.AddDatalogGraphChild(DatalogGraphChildType.RangeCursor);
		}
	}

	private void OnPointAnalysis(object sender, ExecutedRoutedEventArgs e)
	{
		DataLogExperimentViewModel dataLogExperimentViewModel = GetDataLogExperimentViewModel();
		if (dataLogExperimentViewModel != null && !DeviceModel.LockUI)
		{
			dataLogExperimentViewModel.AddDatalogGraphChild(DatalogGraphChildType.MultiPlotCursor);
		}
	}

	private DataLogExperimentViewModel GetDataLogExperimentViewModel()
	{
		if (DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			return null;
		}
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		Document activeDocument = editSite.UserInterface.ActiveDocument;
		if (activeDocument is DataLogExperimentDocument)
		{
			foreach (DocumentEditControl editor in activeDocument.Editors)
			{
				if (editor is DataLogExperimentDocumentEditControl)
				{
					return (DataLogExperimentViewModel)((FrameworkElement)(DataLogExperimentDocumentEditControl)editor).DataContext;
				}
			}
		}
		return null;
	}

	private void SetWorkAreaStuff()
	{
		_ = ActivityAPI.CurrentData;
		if (!string.IsNullOrEmpty(ActivityAPI.CurrentData))
		{
			EditorHelpers.OpenDocumentInEditor(ActivityAPI.CurrentData);
			SetRevertToActivityFocus();
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(GuidedHelpStateChangedEventManager))
		{
			if (sender is InternalGuidedHelpAPI)
			{
				ActivityAPI_ActivityStateChanged(sender, (GuidedHelpStateChangedEventArgs)e);
			}
		}
		else if ((object)managerType == typeof(PropertyChangedEventManager) && sender == DeviceModel)
		{
			DeviceModel_PropertyChanged(sender, (PropertyChangedEventArgs)e);
		}
		return true;
	}

	private void ActivityAPI_ActivityStateChanged(object sender, GuidedHelpStateChangedEventArgs e)
	{
		StudioWindowModel.ActivityWindowMode = ((e.Mode != GuidedHelpStateMode.SlideViewMode) ? ActivityWindowMode.ActivityWindowMode_Edit : ActivityWindowMode.ActivityWindowMode_View);
		if (e.Mode == GuidedHelpStateMode.SlideViewMode)
		{
			GuidedHelpSize size = e.Size;
			if (size == GuidedHelpSize.Full)
			{
				((FrameworkElement)ActivityWindow).HorizontalAlignment = (HorizontalAlignment)3;
				((FrameworkElement)ActivityWindow).VerticalAlignment = (VerticalAlignment)3;
			}
			else
			{
				((FrameworkElement)ActivityWindow).HorizontalAlignment = (HorizontalAlignment)2;
				((FrameworkElement)ActivityWindow).VerticalAlignment = (VerticalAlignment)0;
			}
			SetWorkAreaStuff();
		}
		else
		{
			((FrameworkElement)ActivityWindow).HorizontalAlignment = (HorizontalAlignment)2;
			((FrameworkElement)ActivityWindow).VerticalAlignment = (VerticalAlignment)0;
		}
	}

	public override void OnImportsSatisfied()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected Obj, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected Obj, but got Unknown
		base.OnImportsSatisfied();
		WeakEventManagerBase<IGuidedHelpStateChanged, GuidedHelpStateChangedEventManager>.AddListener(ActivityAPI, this);
		Binding val = new Binding("SectionContent");
		val.Source = StudioWindowModel;
		((FrameworkElement)this).SetBinding(StudioWindowStateManager.SectionContentProperty, val);
		Binding val2 = new Binding("ConnectionCenterState");
		val2.Source = StudioWindowModel;
		((FrameworkElement)this).SetBinding(StudioWindowStateManager.ConnectionCenterStateProperty, val2);
		Binding val3 = new Binding("ActivityWindowState");
		val3.Source = StudioWindowModel;
		((FrameworkElement)this).SetBinding(StudioWindowStateManager.ActivityWindowStateProperty, val3);
		Binding val4 = new Binding("RibbonState");
		val4.Source = StudioWindowModel;
		((FrameworkElement)this).SetBinding(StudioWindowStateManager.RibbonStateProperty, val4);
		Binding val5 = new Binding("ActivityWindowMode");
		val5.Source = StudioWindowModel;
		((FrameworkElement)this).SetBinding(StudioWindowStateManager.ActivityWindowModeProperty, val5);
		Binding val6 = new Binding("PaletteStateExpandedCollapsed");
		val6.Source = StudioWindowModel;
		((FrameworkElement)this).SetBinding(StudioWindowStateManager.PaletteStateExpandedCollapsedProperty, val6);
		PropertyChanged += X3StudioWindow_PropertyChanged;
		PropertyChangedEventManager.AddListener(DeviceModel, this, string.Empty);
		UpdateFeatureSetTargetFromDeviceModel();
	}

	private void X3StudioWindow_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "ActiveDocument")
		{
			RefreshForActiveDocument();
		}
	}

	private void RefreshForActiveDocument()
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (_revertToActivityFocus)
		{
			_revertStartTime = DateTime.Now;
			_revertToActivityFocus = false;
			_revertToActivityFocus2 = false;
		}
		if (ActiveDocument != null)
		{
			((FrameworkElement)DocumentsGrid).Margin = new Thickness(0.0, 0.0, 0.0, 120.0);
			((UIElement)BelowDocumentsGrid).Visibility = (Visibility)0;
			((UIElement)SpecialWhiteLine).Visibility = (Visibility)0;
		}
		else
		{
			((FrameworkElement)DocumentsGrid).Margin = new Thickness(0.0, 0.0, 0.0, 0.0);
			((UIElement)BelowDocumentsGrid).Visibility = (Visibility)1;
			((UIElement)SpecialWhiteLine).Visibility = (Visibility)1;
		}
		if (ActiveDocument is DataLogExperimentDocument || (ActiveDocument is X3VIDocument && ((X3VIDocument)ActiveDocument).IsGraphProgrammingDocument))
		{
			((UIElement)PaletteEquivalent).Visibility = (Visibility)0;
			((UIElement)Palette).Visibility = (Visibility)1;
		}
		else if (ActiveDocument is VIDocument)
		{
			((UIElement)PaletteEquivalent).Visibility = (Visibility)1;
			((UIElement)Palette).Visibility = (Visibility)0;
			((UIElement)GraphProgrammingGrid).Visibility = (Visibility)1;
		}
	}

	private void DeviceModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		switch (e.PropertyName)
		{
		case "ConnectedDevice":
			UpdateFeatureSetTargetFromDeviceModel();
			break;
		case "IsDeviceVersionOld":
			if (DeviceModel.IsDeviceVersionOld && DeviceModel.RuntimeType != "NXT" && !DeviceModel.FirmwareUpdaterShowing)
			{
				SimpleUpdateFirmware();
			}
			break;
		}
	}

	public void SimpleUpdateFirmware()
	{
		if (!DeviceModel.CanUpdateFirmware())
		{
			return;
		}
		string filePath = DeviceModel.MostRecentFirmwareFile();
		if (string.IsNullOrEmpty(filePath))
		{
			return;
		}
		MessageDialog.ShowMessage(string.Format(MLS.FirmwareUpdateCheckUpdatesAvailable, System.IO.Path.GetFileNameWithoutExtension(filePath)), MLS.FirmwareUpdateRemindLater, null, MLS.FirmwareUpdate, () =>
		{
			if (DeviceModel.IsDeviceSelected)
			{
				ToolChildWindow toolChildWindow = new ToolChildWindow();
				NationalInstruments.X3.X3VI.Design.View.FirmwareUpdater.FirmwareUpdater content = new NationalInstruments.X3.X3VI.Design.View.FirmwareUpdater.FirmwareUpdater(filePath);
				toolChildWindow.ShowAndInitWindow(content);
			}
			else
			{
				MessageDialog.ShowError(MessagesWarningsErrors.FirmwareNoUSBError);
			}
		}, null);
	}

	private void UpdateFeatureSetTargetFromDeviceModel()
	{
		Project activeProject = ((DocumentManager)DocumentManager).ActiveProject;
		X3ApplicationFeatureSet x3ApplicationFeatureSet = (X3ApplicationFeatureSet)ApplicationFeatureSet;
		if (x3ApplicationFeatureSet != null && activeProject != null)
		{
			x3ApplicationFeatureSet.RefreshViLibForNewTarget(DeviceModel.ConnectedDevice.RuntimeType, activeProject);
		}
	}

	public void ShowGraphProgramming()
	{
		GraphProgrammingWindow.UpdateForShowWindow();
		((UIElement)GraphProgrammingGrid).Visibility = (Visibility)0;
		((UIElement)GraphProgrammingBackground).Visibility = (Visibility)1;
	}

	public void HideGraphProgramming()
	{
		((UIElement)GraphProgrammingGrid).Visibility = (Visibility)1;
	}

	private void GraphProgrammingWindow_ExpandCanvasEvent(object sender, EventArgs e)
	{
		ExpandGraphProgramming();
	}

	private void ExpandGraphProgramming()
	{
		GraphProgrammingWindow.UpdateForExpandWindow();
		((FrameworkElement)GraphProgrammingGrid).Height = 300.0;
		((UIElement)GraphProgrammingWindowPalette).Visibility = (Visibility)0;
		((UIElement)GraphProgrammingBackground).Visibility = (Visibility)0;
		AddShrinkGraphProgrammingHandler();
	}

	private void GraphProgrammingWindow_ResizeCanvasEvent(object sender, ResizeGraphProgrammingEventArgs e)
	{
		GraphProgrammingWindow.UpdateForExpandWindow();
		((FrameworkElement)GraphProgrammingGrid).Height = e.Height;
	}

	private void ShrinkGraphProgramming()
	{
		GraphProgrammingWindow.UpdateForShrinkWindow();
		((FrameworkElement)GraphProgrammingGrid).Height = 91.0;
		((UIElement)GraphProgrammingWindowPalette).Visibility = (Visibility)1;
		((UIElement)GraphProgrammingBackground).Visibility = (Visibility)1;
	}

	public void SetGraphProgrammingDocument(string fileName)
	{
		GraphProgrammingWindow.SetGraphProgrammingDocument(fileName);
	}

	private void AddShrinkGraphProgrammingHandler()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		if (!_mouseDownHandlerSet)
		{
			UIHelpers.RootVisual.AddHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(OnAnyLeftClick_ShrinkGraphProgramming), true);
		}
		_mouseDownHandlerSet = true;
	}

	private void RemoveShrinkGraphProgrammingHandler()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		_mouseDownHandlerSet = false;
		UIHelpers.RootVisual.RemoveHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(OnAnyLeftClick_ShrinkGraphProgramming));
	}

	private void OnAnyLeftClick_ShrinkGraphProgramming(object sender, MouseButtonEventArgs e)
	{
		object originalSource = ((RoutedEventArgs)e).OriginalSource;
		UIElement visualAboveTarget = PlatformSupport.GetVisualAboveTarget((DependencyObject)((originalSource is DependencyObject) ? originalSource : null));
		if (visualAboveTarget != null && !((DependencyObject)(object)GraphProgrammingGrid).IsAncestorOf((DependencyObject)(object)visualAboveTarget) && VisualTreeWalker.FindAncestorOfType<X3PopupOverlay>((DependencyObject)(object)visualAboveTarget) == null && ((DependencyObject)(object)UIHelpers.RootVisual).IsAncestorOf((DependencyObject)(object)visualAboveTarget))
		{
			ShrinkGraphProgramming();
			RemoveShrinkGraphProgrammingHandler();
		}
	}

	public X3PopupOverlay ShowX3Popup(FrameworkElement popup, UIElement relativeTo, Placement preferredPlacement, MouseButtonEventArgs initialMouseEventArgs)
	{
		DisableMouseWheel();
		_x3popupOverlay.PopupClosed += _x3popupOverlay_PopupClosed;
		_x3popupOverlay.ShowPopup(popup, relativeTo, preferredPlacement, initialMouseEventArgs);
		return _x3popupOverlay;
	}

	public void CloseX3Popup(bool cancel)
	{
		_x3popupOverlay.ClosePopup(cancel);
	}

	private void _x3popupOverlay_PopupClosed(object sender, PopupClosedEventArgs e)
	{
		((X3PopupOverlay)sender).PopupClosed -= _x3popupOverlay_PopupClosed;
		EnableMouseWheel();
	}

	private void DisableMouseWheel()
	{
		DesignerEditControl activeDesigner = DesignerEditControl.GetActiveDesigner(Host);
		if (activeDesigner != null)
		{
			activeDesigner.IgnoreMouseWheel = true;
		}
	}

	private void EnableMouseWheel()
	{
		DesignerEditControl activeDesigner = DesignerEditControl.GetActiveDesigner(Host);
		if (activeDesigner != null)
		{
			((Control)activeDesigner).Focus();
			bool flag = activeDesigner.DocumentEditor is X3VIDiagramControl x3VIDiagramControl && x3VIDiagramControl.X3VIDocument.IsGraphProgrammingDocument;
			activeDesigner.IgnoreMouseWheel = (flag ? true : false);
		}
	}

	public FrameworkElement GetActivityControl()
	{
		return (FrameworkElement)(object)ActivityControl;
	}

	public bool ActivityHasSlides()
	{
		if (ActivityControl != null)
		{
			return ActivityControl.ActivityHasSlides();
		}
		return false;
	}

	public bool HasBuildingInstructionSlides()
	{
		if (ActivityControl != null)
		{
			return ActivityControl.HasBuildingInstructionSlides();
		}
		return false;
	}

	public SavedSlidePosition GetCurrentSlideIndex()
	{
		if (ActivityControl != null)
		{
			return ActivityControl.GetCurrentSlideIndex();
		}
		return null;
	}

	public void SetCurrentSlideIndex(SavedSlidePosition savedSlidePosition)
	{
		if (ActivityControl != null)
		{
			ActivityControl.SetCurrentSlideIndex(savedSlidePosition);
		}
	}

	public WriteableBitmap CreatePrintPreviewImage(Grid pageVisual)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		WriteableBitmap val;
		if (pageVisual == null)
		{
			val = new WriteableBitmap(1, 1);
			val.Invalidate();
			return val;
		}
		Grid val2 = (Grid)base.GetTemplateChild("Part_layoutRoot");
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children).Add((UIElement)(object)pageVisual);
		((UIElement)val2).UpdateLayout();
		val = new WriteableBitmap((int)((FrameworkElement)pageVisual).ActualWidth, (int)((FrameworkElement)pageVisual).ActualHeight);
		val.Render((UIElement)(object)pageVisual, (Transform)new TransformGroup());
		val.Invalidate();
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children).Remove((UIElement)(object)pageVisual);
		return val;
	}

	public string PrintCurrentPage(PrintOptions options, string currentPageTempFolder)
	{
		if (ActivityControl != null)
		{
			return ActivityControl.PrintCurrentPage(options, currentPageTempFolder);
		}
		return null;
	}

	public void PrintActivityImages(FrameworkElement activityControl, PrintOptions options, string activityImagesFolder, List<int> specificPages, int maxImages, Action<int, int> updateUIActionValueMax, bool currentSlideWithBuildInstructions, SavedSlidePosition currentSlide)
	{
		if (activityControl == null)
		{
			return;
		}
		if (options[PrintOption.CurrentPage])
		{
			if (!currentSlideWithBuildInstructions)
			{
				throw new NotImplementedException();
			}
			((ActivityControl)(object)activityControl).PrintActivityImages(options, activityImagesFolder, specificPages, maxImages, updateUIActionValueMax, currentSlideWithBuildInstructions, currentSlide);
		}
		else
		{
			((ActivityControl)(object)activityControl).PrintActivityImages(options, activityImagesFolder, specificPages, maxImages, updateUIActionValueMax, currentSlideWithBuildInstructions, currentSlide);
		}
	}

	public List<int> ParseSpecificPages(string pages)
	{
		if (ActivityControl != null)
		{
			return ActivityControl.ParseSpecificPages(pages);
		}
		return null;
	}
}
