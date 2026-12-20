using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using NationalInstruments.Core;
using NationalInstruments.Core.Restricted;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.X3VI.Design.Designer;
using NationalInstruments.X3.X3VI.Design.View.Palette;

namespace NationalInstruments.X3.X3VI.Design;

public class X3VIDiagramControl : VIDiagramControl
{
	private const double VerticalArrowScroll = 90.0;

	private const double HorizontalArrowScroll = 160.0;

	public static readonly DependencyProperty DiagramScrollViewerVerticalOffsetProperty = DependencyProperty.Register("DiagramScrollViewerVerticalOffset", typeof(double), typeof(X3VIDiagramControl), new PropertyMetadata((PropertyChangedCallback)OnChangeUpdateArrows));

	public static readonly DependencyProperty DiagramScrollViewerHorizontalOffsetProperty = DependencyProperty.Register("DiagramScrollViewerHorizontalOffsetProperty", typeof(double), typeof(X3VIDiagramControl), new PropertyMetadata((PropertyChangedCallback)OnChangeUpdateArrows));

	public static readonly DependencyProperty DocumentNodesRectProperty = DependencyProperty.Register("DocumentNodesRect", typeof(Rect), typeof(X3VIDiagramControl), new PropertyMetadata((PropertyChangedCallback)OnChangeUpdateArrows));

	private bool _disposed;

	[Import]
	public StudioWindowModel StudioWindowModel { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public DeviceModel DeviceModel { get; set; }

	[Import]
	public AdobeAnalyticsLogger Logger { get; set; }

	public HighlightHelper Highlighter { get; set; }

	public X3VIDocument X3VIDocument => VIDocument as X3VIDocument;

	// OpenSilver port: null-safe if accessed before EditorInfo is attached
	private bool IsGraphProgrammingDocument => X3VIDocument?.IsGraphProgrammingDocument ?? false;

	private ImageButton TopDiagramArrow { get; set; }

	private ImageButton BottomDiagramArrow { get; set; }

	private ImageButton LeftDiagramArrow { get; set; }

	private ImageButton RightDiagramArrow { get; set; }

	public X3DiagramCanvasHelper X3DiagramCanvasHelper { get; private set; }

	public double DiagramScrollViewerVerticalOffset
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(DiagramScrollViewerVerticalOffsetProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DiagramScrollViewerVerticalOffsetProperty, (object)value);
		}
	}

	public double DiagramScrollViewerHorizontalOffset
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(DiagramScrollViewerHorizontalOffsetProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DiagramScrollViewerHorizontalOffsetProperty, (object)value);
		}
	}

	public Rect DocumentNodesRect
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Rect)((DependencyObject)this).GetValue(DocumentNodesRectProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(DocumentNodesRectProperty, (object)value);
		}
	}

	public override bool EnableDefaultEditorAnimations => false;

	public override float AnimationTimeMilliseconds
	{
		get
		{
			if (ConfigTokens.AnimationTimeInMS <= 0f)
			{
				return 500f;
			}
			return ConfigTokens.AnimationTimeInMS;
		}
	}

	public X3VIDiagramControl()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		X3DiagramCanvasHelper = new X3DiagramCanvasHelper();
		base.DefaultStyleKey = typeof(X3VIDiagramControl);
		((FrameworkElement)this).Loaded += X3VIDiagramControl_Loaded;
		((UIElement)this).KeyDown += X3VIDiagramControl_KeyDown;
	}

	private void X3VIDiagramControl_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Invalid comparison between Unknown and I4
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Invalid comparison between Unknown and I4
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Invalid comparison between Unknown and I4
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Invalid comparison between Unknown and I4
		if ((int)Keyboard.Modifiers == 0)
		{
			if (e.Key == System.Windows.Input.Key.D1 && !IsATextBoxFocused())
			{
				X3StudioWindow x3StudioWindow = VisualTreeWalker.FindAncestorOrSelfOfType<X3StudioWindow>((DependencyObject)(object)this);
				x3StudioWindow.Palette.GoToPalette(PaletteType.Action);
			}
			else if (e.Key == System.Windows.Input.Key.D2 && !IsATextBoxFocused())
			{
				X3StudioWindow x3StudioWindow2 = VisualTreeWalker.FindAncestorOrSelfOfType<X3StudioWindow>((DependencyObject)(object)this);
				x3StudioWindow2.Palette.GoToPalette(PaletteType.Flow);
			}
			else if (e.Key == System.Windows.Input.Key.D3 && !IsATextBoxFocused())
			{
				X3StudioWindow x3StudioWindow3 = VisualTreeWalker.FindAncestorOrSelfOfType<X3StudioWindow>((DependencyObject)(object)this);
				x3StudioWindow3.Palette.GoToPalette(PaletteType.Sensor);
			}
			else if (e.Key == System.Windows.Input.Key.D4 && !IsATextBoxFocused())
			{
				X3StudioWindow x3StudioWindow4 = VisualTreeWalker.FindAncestorOrSelfOfType<X3StudioWindow>((DependencyObject)(object)this);
				x3StudioWindow4.Palette.GoToPalette(PaletteType.Data);
			}
			else if (e.Key == System.Windows.Input.Key.D5 && !IsATextBoxFocused())
			{
				X3StudioWindow x3StudioWindow5 = VisualTreeWalker.FindAncestorOrSelfOfType<X3StudioWindow>((DependencyObject)(object)this);
				x3StudioWindow5.Palette.GoToPalette(PaletteType.Advanced);
			}
			else if (e.Key == System.Windows.Input.Key.D6 && !IsATextBoxFocused())
			{
				X3StudioWindow x3StudioWindow6 = VisualTreeWalker.FindAncestorOrSelfOfType<X3StudioWindow>((DependencyObject)(object)this);
				x3StudioWindow6.Palette.GoToPalette(PaletteType.MyBlock);
			}
		}
	}

	private bool IsATextBoxFocused()
	{
		object focusedElement = FocusManager.GetFocusedElement();
		return VisualTreeWalker.FindAncestorOrSelfOfType<TextBox>((DependencyObject)((focusedElement is FrameworkElement) ? focusedElement : null)) != null;
	}

	private void X3VIDiagramControl_Loaded(object sender, RoutedEventArgs e)
	{
		if (!_disposed)
		{
			if (!IsGraphProgrammingDocument)
			{
				SetupDiagramArrowBindings();
			}
			else
			{
				Designer.IgnoreMouseWheel = true;
			}
		}
	}

	public override void OnApplyTemplate()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		if (!IsGraphProgrammingDocument)
		{
			TopDiagramArrow = (ImageButton)(object)base.GetTemplateChild("TopDiagramArrow");
			if (TopDiagramArrow != null)
			{
				((ButtonBase)TopDiagramArrow).Click += TopDiagramArrow_Click;
				MarkButtonsAsOverlayElements((Button)(object)TopDiagramArrow);
			}
			BottomDiagramArrow = (ImageButton)(object)base.GetTemplateChild("BottomDiagramArrow");
			if (BottomDiagramArrow != null)
			{
				((ButtonBase)BottomDiagramArrow).Click += BottomDiagramArrow_Click;
				MarkButtonsAsOverlayElements((Button)(object)BottomDiagramArrow);
			}
			LeftDiagramArrow = (ImageButton)(object)base.GetTemplateChild("LeftDiagramArrow");
			if (LeftDiagramArrow != null)
			{
				((ButtonBase)LeftDiagramArrow).Click += LeftDiagramArrow_Click;
				MarkButtonsAsOverlayElements((Button)(object)LeftDiagramArrow);
			}
			RightDiagramArrow = (ImageButton)(object)base.GetTemplateChild("RightDiagramArrow");
			if (RightDiagramArrow != null)
			{
				((ButtonBase)RightDiagramArrow).Click += RightDiagramArrow_Click;
				MarkButtonsAsOverlayElements((Button)(object)RightDiagramArrow);
			}
			((FrameworkElement)this).SizeChanged += Content_Resized;
		}
	}

	private void MarkButtonsAsOverlayElements(Button arrow)
	{
		foreach (FrameworkElement item in VisualTreeWalker.FindVisualChildren<FrameworkElement>((DependencyObject)(object)arrow))
		{
			UIHelpers.SetHitTestOverlay((DependencyObject)(object)item, hitTestOverlay: true);
		}
		UIHelpers.SetHitTestOverlay((DependencyObject)(object)arrow, hitTestOverlay: true);
	}

	private void SetupDiagramArrowBindings()
	{
		if (Designer?.ScrollViewer == null)
		{
			return;
		}
		Binding val = new Binding("VerticalOffset");
		val.Source = Designer.ScrollViewer;
		((FrameworkElement)this).SetBinding(DiagramScrollViewerVerticalOffsetProperty, val);
		Binding val2 = new Binding("HorizontalOffset");
		val2.Source = Designer.ScrollViewer;
		((FrameworkElement)this).SetBinding(DiagramScrollViewerHorizontalOffsetProperty, val2);
		Binding val3 = new Binding("NodesRect");
		val3.Source = X3VIDocument;
		((FrameworkElement)this).SetBinding(DocumentNodesRectProperty, val3);
	}

	private static void OnChangeUpdateArrows(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		X3VIDiagramControl x3VIDiagramControl = (X3VIDiagramControl)(object)d;
		x3VIDiagramControl.UpdateArrows();
	}

	private void Content_Resized(object sender, EventArgs e)
	{
		UpdateArrows();
	}

	private void UpdateArrows()
	{
		// OpenSilver port: guard against bindings firing before template parts are resolved
		ScrollViewer scrollViewer = Designer?.ScrollViewer;
		if (scrollViewer == null || TopDiagramArrow == null || BottomDiagramArrow == null || LeftDiagramArrow == null || RightDiagramArrow == null)
		{
			return;
		}
		((UIElement)TopDiagramArrow).Visibility = (Visibility)1;
		((UIElement)BottomDiagramArrow).Visibility = (Visibility)1;
		((UIElement)LeftDiagramArrow).Visibility = (Visibility)1;
		((UIElement)RightDiagramArrow).Visibility = (Visibility)1;
		Rect documentNodesRect = DocumentNodesRect;
		if (documentNodesRect.Width == 0.0)
		{
			Rect documentNodesRect2 = DocumentNodesRect;
			if (documentNodesRect2.Height == 0.0)
			{
				return;
			}
		}
		Rect documentNodesRect3 = DocumentNodesRect;
		if (documentNodesRect3.Top < DiagramScrollViewerVerticalOffset)
		{
			((UIElement)TopDiagramArrow).Visibility = (Visibility)0;
		}
		Rect documentNodesRect4 = DocumentNodesRect;
		if (documentNodesRect4.Bottom > DiagramScrollViewerVerticalOffset + ((FrameworkElement)scrollViewer).ActualHeight)
		{
			((UIElement)BottomDiagramArrow).Visibility = (Visibility)0;
		}
		Rect documentNodesRect5 = DocumentNodesRect;
		if (documentNodesRect5.Left < DiagramScrollViewerHorizontalOffset)
		{
			((UIElement)LeftDiagramArrow).Visibility = (Visibility)0;
		}
		Rect documentNodesRect6 = DocumentNodesRect;
		if (documentNodesRect6.Right > DiagramScrollViewerHorizontalOffset + ((FrameworkElement)scrollViewer).ActualWidth)
		{
			((UIElement)RightDiagramArrow).Visibility = (Visibility)0;
		}
	}

	private void TopDiagramArrow_Click(object sender, RoutedEventArgs e)
	{
		ScrollViewer scrollViewer = Designer.ScrollViewer;
		scrollViewer.ScrollToVerticalOffset(Math.Round(scrollViewer.VerticalOffset - 90.0));
	}

	private void BottomDiagramArrow_Click(object sender, RoutedEventArgs e)
	{
		ScrollViewer scrollViewer = Designer.ScrollViewer;
		scrollViewer.ScrollToVerticalOffset(Math.Round(Math.Min(scrollViewer.VerticalOffset + 90.0, scrollViewer.ScrollableHeight)));
	}

	private void LeftDiagramArrow_Click(object sender, RoutedEventArgs e)
	{
		ScrollViewer scrollViewer = Designer.ScrollViewer;
		scrollViewer.ScrollToHorizontalOffset(Math.Round(scrollViewer.HorizontalOffset - 160.0));
	}

	private void RightDiagramArrow_Click(object sender, RoutedEventArgs e)
	{
		ScrollViewer scrollViewer = Designer.ScrollViewer;
		scrollViewer.ScrollToHorizontalOffset(Math.Round(Math.Min(scrollViewer.HorizontalOffset + 160.0, scrollViewer.ScrollableWidth)));
	}

	public override IEnumerable<ControlAdorner> CreateWireAdorners(FrameworkElement child, WireableTerminal terminal)
	{
		return null;
	}

	protected override void Initialize()
	{
		base.Initialize();
		Highlighter = new HighlightHelper(DeviceModel, this);
	}

	protected override Control CreateDefaultTool()
	{
		AutoTool autoTool = new AutoTool();
		List<IDesignerTool> list = new List<IDesignerTool>();
		list.Add(new PlacementTool());
		if (!IsGraphProgrammingDocument)
		{
			list.Add(new NavigateTool(autoTool));
			list.Add(new WiringTool
			{
				WireDraggingOnly = true
			});
		}
		list.Add(new TextTool());
		list.Add(new X3SelectionTool());
		list.Add(new ToolTipTool());
		list.Add(new ProbeTool());
		autoTool.Tools = list;
		return (Control)(object)autoTool;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public Control GetToolControl(X3Tool toolType)
	{
		if (toolType == X3Tool.Navigate)
		{
			return (Control)(object)new NavigateTool(null);
		}
		return CreateDefaultTool();
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public X3Tool GetCurrentToolType(Control toolControl)
	{
		X3Tool result = X3Tool.None;
		if (toolControl is AutoTool && ((List<IDesignerTool>)((AutoTool)(object)toolControl).Tools).Count > 1)
		{
			result = X3Tool.Auto;
		}
		else if (toolControl is NavigateTool)
		{
			result = X3Tool.Navigate;
		}
		return result;
	}

	protected override void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			_disposed = true;
			if (disposing && Highlighter != null)
			{
				Highlighter.Dispose();
				Highlighter = null;
			}
			base.Dispose(disposing);
		}
	}

	static X3VIDiagramControl()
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
	}
}
