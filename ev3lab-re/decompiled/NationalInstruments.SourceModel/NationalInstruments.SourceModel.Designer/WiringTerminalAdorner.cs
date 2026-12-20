using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public class WiringTerminalAdorner : Adorner
{
	internal struct TerminalVisualInfo
	{
		public FrameworkElement Text { get; set; }

		public FrameworkElement Visual { get; set; }
	}

	private Connectable _connectable;

	private Grid _elementOverlay;

	private DispatcherTimer _heartbeatTimer;

	private WireableTerminal _highlightTerminal;

	private int _lastMoveTime;

	private bool _madeTextVisible;

	private bool _terminalTextShowing = true;

	private readonly TextBlock _terminalTip;

	private Dictionary<WireableTerminal, TerminalVisualInfo> _terminalVisuals;

	private readonly WiringTool _tool;

	private bool _updateTerminals;

	private bool _enableElementOverlayDuringWiring;

	private readonly VisualCollection _visualChildren;

	public static readonly DependencyProperty TextVisibilityProperty = DependencyProperty.Register("TextVisibility", typeof(double), typeof(WiringTerminalAdorner), new PropertyMetadata((object)0.0));

	private Image _cursor;

	private Point _cursorPosition;

	public double TextVisibility
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(TextVisibilityProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TextVisibilityProperty, (object)value);
		}
	}

	protected override int VisualChildrenCount => _visualChildren.Count;

	private ITransactionManager TransactionManager
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Expected Obj, but got Unknown
			Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(FrameworkElement)AdornedElement);
			return modelForVisual.TransactionManager;
		}
	}

	internal WireableTerminal MouseOverTerminal => _highlightTerminal;

	public WiringTerminalAdorner(UIElement adornedElement, WiringTool tool)
		: base(adornedElement)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected Obj, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected Obj, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected Obj, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected Obj, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected Obj, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected Obj, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected Obj, but got Unknown
		_tool = tool;
		((UIElement)(object)this).SetFocusable(focusable: false);
		_visualChildren = new VisualCollection((UIElement)(object)this);
		InitializeCursor();
		_terminalTip = new TextBlock();
		_terminalTip.Text = string.Empty;
		((UIElement)_terminalTip).IsHitTestVisible = false;
		((UIElement)_terminalTip).Visibility = (Visibility)1;
		_terminalTip.Foreground = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)153, (byte)153, (byte)153));
		_elementOverlay = new Grid();
		((Panel)_elementOverlay).Background = (Brush)(object)Brushes.Transparent;
		_visualChildren.Add((UIElement)(object)_elementOverlay);
		_visualChildren.Add((UIElement)(object)_terminalTip);
		DesignerNodeHelpers.ApplyAdornerCreateAnimation((UIElement)(object)this, 300.0);
		((UIElement)this).MouseLeftButtonDown += OnMouseLeftButtonDown;
		((UIElement)this).MouseMove += OnMouseMove;
		((UIElement)this).MouseLeave += OnMouseLeave;
		((UIElement)this).MouseEnter += OnMouseEnter;
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
		CreateTerminals();
		_heartbeatTimer = new DispatcherTimer();
		_heartbeatTimer.Interval = TimeSpan.FromMilliseconds(100.0);
		_heartbeatTimer.Tick += HandleHeartbeatTimerTick;
	}

	public static TerminalVisualPositioning DeterminePositioning(WireableTerminal terminal)
	{
		if (terminal.RelativeHotspotX == 0.5)
		{
			if (terminal.RelativeHotspotY < 0.5)
			{
				return TerminalVisualPositioning.Above;
			}
			return TerminalVisualPositioning.Below;
		}
		if (terminal.RelativeHotspotX < 0.5)
		{
			return TerminalVisualPositioning.LeftOf;
		}
		return TerminalVisualPositioning.RightOf;
	}

	public override GeneralTransform GetDesiredTransform(GeneralTransform transform)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		return (GeneralTransform)new TranslateTransform();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Showable", Justification = "TODO")]
	public static bool HasShowableTerminals(DependencyObject toTest)
	{
		Element modelForVisual = DesignerNodeHelpers.GetModelForVisual(toTest);
		if (!(modelForVisual is IViewConnectable viewConnectable))
		{
			return false;
		}
		if (modelForVisual is Structure)
		{
			return false;
		}
		foreach (Terminal visibleTerminal in viewConnectable.VisibleTerminals)
		{
			if (visibleTerminal.Parent == viewConnectable)
			{
				return true;
			}
		}
		return false;
	}

	internal void UpdateLastMouseMoveTime()
	{
		ShowTerminalText(showText: true);
		_lastMoveTime = Environment.TickCount;
	}

	internal void ProcessMouseMove(object originalSource, UIPosition position)
	{
		UpdateLastMouseMoveTime();
		if (_connectable.File != null)
		{
			WireableTerminal terminalFromPosition = GetTerminalFromPosition(originalSource, position);
			if (terminalFromPosition != null)
			{
				UpdateMouseOverTerminal(terminalFromPosition, position);
			}
			else
			{
				ClearMouseOverTerminal();
			}
		}
	}

	internal void ProcessMouseLeftButtonDown(object originalSource, UIPosition uipos)
	{
		WireableTerminal terminalFromPosition = GetTerminalFromPosition(originalSource, uipos);
		if (terminalFromPosition != null)
		{
			ShowTerminalText(showText: false);
			WiringTool tool = _tool;
			UIElement adornedElement = AdornedElement;
			tool.StartOrEndWiringFromTerminal(terminalFromPosition, (FrameworkElement)(object)((adornedElement is FrameworkElement) ? adornedElement : null));
		}
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		GeneralTransform adornerTransform = DesignerNodeHelpers.GetAdornerTransform((Adorner)this, AdornedElement);
		Rect val = new Rect(new Point(0.0, 0.0), AdornedElement.DesiredSize);
		val = adornerTransform.TransformBounds(val);
		((UIElement)_elementOverlay).Arrange(val);
		((UIElement)_elementOverlay).IsHitTestVisible = _tool.InWireOperation && _enableElementOverlayDuringWiring && _terminalVisuals.Count == 1;
		ArrangeNodeTerminals();
		PlatformArrangeOverride(finalSize);
		return finalSize;
	}

	protected override UIElement GetVisualChild(int index)
	{
		return _visualChildren[index];
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)_elementOverlay).Measure(availableSize);
		MeasureNodeTerminals(availableSize);
		((UIElement)_terminalTip).Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		return default;
	}

	private void ArrangeNodeTerminals()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		Rect visualRect = UIHelpers.GetVisualRect(AdornedElement, (FrameworkElement)(object)this);
		GeneralTransform adornerTransform = DesignerNodeHelpers.GetAdornerTransform((Adorner)this, AdornedElement);
		Rect val = new Rect(0.0, 0.0, 0.0, 0.0);
		bool flag = false;
		foreach (KeyValuePair<WireableTerminal, TerminalVisualInfo> terminalVisual2 in _terminalVisuals)
		{
			WireableTerminal key = terminalVisual2.Key;
			Point transformedHotspot = adornerTransform.Transform(key.ActualHotspot);
			TerminalVisualPositioning terminalVisualPositioning = DeterminePositioning(key);
			Size val2 = new Size(10.0, 10.0);
			if (terminalVisual2.Value.Visual != null)
			{
				val2 = ((UIElement)terminalVisual2.Value.Visual).DesiredSize;
			}
			Rect val3 = new Rect(default(Point), val2);
			switch (terminalVisualPositioning)
			{
			case TerminalVisualPositioning.LeftOf:
				val3.X = transformedHotspot.X - val2.Width;
				val3.Y = transformedHotspot.Y - val2.Height / 2.0;
				break;
			case TerminalVisualPositioning.RightOf:
				val3.X = transformedHotspot.X;
				val3.Y = transformedHotspot.Y - val2.Height / 2.0;
				break;
			case TerminalVisualPositioning.Above:
				val3.X = transformedHotspot.X - val2.Width / 2.0;
				val3.Y = transformedHotspot.Y - val2.Height;
				break;
			case TerminalVisualPositioning.Below:
				val3.X = transformedHotspot.X - val2.Width / 2.0;
				val3.Y = transformedHotspot.Y;
				break;
			}
			if (terminalVisual2.Value.Visual != null)
			{
				if (terminalVisual2.Value.Visual is ITerminalVisual terminalVisual)
				{
					val3 = terminalVisual.UpdateArrangeRect(val3, transformedHotspot, terminalVisualPositioning, key, key == _highlightTerminal);
				}
				((UIElement)terminalVisual2.Value.Visual).Arrange(val3);
			}
			if (flag)
			{
				val.Union(val3);
				continue;
			}
			flag = true;
			val = val3;
		}
		foreach (KeyValuePair<WireableTerminal, TerminalVisualInfo> terminalVisual3 in _terminalVisuals)
		{
			WireableTerminal key2 = terminalVisual3.Key;
			TerminalVisualPositioning terminalVisualPositioning2 = DeterminePositioning(key2);
			FrameworkElement text = terminalVisual3.Value.Text;
			Point val4 = adornerTransform.Transform(key2.ActualHotspot);
			Point val5 = val4;
			Size val6 = default;
			if (text != null)
			{
				val6 = ((UIElement)text).DesiredSize;
			}
			int num = 0;
			switch (terminalVisualPositioning2)
			{
			case TerminalVisualPositioning.LeftOf:
				val5.X = val.Left - val6.Width - (double)num;
				val5.Y = val4.Y - val6.Height / 2.0;
				break;
			case TerminalVisualPositioning.RightOf:
				val5.X = val.Right + (double)num;
				val5.Y = val4.Y - val6.Height / 2.0;
				break;
			case TerminalVisualPositioning.Above:
				val5.X = val.Left + (val.Width - val6.Width) / 2.0;
				val5.Y = val.Top - val6.Height - 4.0;
				break;
			case TerminalVisualPositioning.Below:
				val5.X = val.Left + (val.Width - val6.Width) / 2.0;
				val5.Y = val.Bottom + 4.0;
				break;
			}
			if (text != null)
			{
				((UIElement)text).Arrange(new Rect(val5, ((UIElement)text).DesiredSize));
			}
		}
		Point val7 = default;
		double left = visualRect.Left;
		double width = visualRect.Width;
		Size desiredSize = ((UIElement)_terminalTip).DesiredSize;
		val7.X = left + (width - desiredSize.Width) / 2.0;
		double num2 = visualRect.Top - 5.0;
		Size desiredSize2 = ((UIElement)_terminalTip).DesiredSize;
		val7.Y = num2 - desiredSize2.Height;
		((UIElement)_terminalTip).Arrange(new Rect(val7, ((UIElement)_terminalTip).DesiredSize));
	}

	private void ClearMouseOverTerminal()
	{
		if (_highlightTerminal != null)
		{
			object highlightTerminal = _highlightTerminal;
			_highlightTerminal = null;
			UpdateHighlightTerminal(highlightTerminal, null);
		}
	}

	private void ClearTerminals()
	{
		foreach (KeyValuePair<WireableTerminal, TerminalVisualInfo> terminalVisual in _terminalVisuals)
		{
			_visualChildren.Remove((UIElement)(object)terminalVisual.Value.Text);
			_visualChildren.Remove((UIElement)(object)terminalVisual.Value.Visual);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Remove((UIElement)(object)terminalVisual.Value.Text);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Remove((UIElement)(object)terminalVisual.Value.Visual);
		}
		_terminalVisuals = null;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
	private void CreateNodeTerminals()
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected Obj, but got Unknown
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected Obj, but got Unknown
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Expected Obj, but got Unknown
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Expected Obj, but got Unknown
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Expected Obj, but got Unknown
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Expected Obj, but got Unknown
		UIElement adornedElement = AdornedElement;
		Connectable connectable = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)((adornedElement is FrameworkElement) ? adornedElement : null)) as Connectable;
		_enableElementOverlayDuringWiring = !(connectable is Structure);
		if (!(connectable is IViewConnectable viewConnectable) || connectable.State != ContentState.Attached)
		{
			return;
		}
		IProvideTerminalVisuals visualProvider = GetVisualProvider();
		if ((visualProvider == null || visualProvider.ShouldShowTerminalNames) && !string.IsNullOrEmpty(connectable.Documentation.Name))
		{
			_terminalTip.Text = connectable.Documentation.Name;
			((UIElement)_terminalTip).Visibility = (Visibility)0;
		}
		foreach (WireableTerminal item in viewConnectable.VisibleTerminals.OfType<WireableTerminal>())
		{
			if (item.Parent != viewConnectable)
			{
				continue;
			}
			FrameworkElement val = null;
			val = CreateVisualForTerminal(visualProvider, item);
			ITerminalVisual terminalVisual = val as ITerminalVisual;
			terminalVisual?.HighlightTerminal(_highlightTerminal == item);
			Binding val2 = new Binding("Connected");
			val2.Source = item;
			val2.Converter = (IValueConverter)(object)new LatchedTerminalConnectedConverter(_tool);
			val.SetBinding(UIElement.VisibilityProperty, val2);
			Point actualHotspot = item.ActualHotspot;
			actualHotspot.X -= 4.0;
			actualHotspot.Y -= 4.0;
			string text = item.Name;
			if (string.IsNullOrEmpty(text))
			{
				text = string.Empty;
			}
			Grid val3 = null;
			bool flag = visualProvider?.ShouldShowTerminalNames ?? true;
			if (flag && terminalVisual != null)
			{
				flag = terminalVisual.ShouldShowTerminalNames;
			}
			if (flag)
			{
				val3 = new Grid();
				((Panel)val3).Background = (Brush)new SolidColorBrush(Color.FromArgb((byte)224, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				((UIElement)val3).IsHitTestVisible = false;
				TextBlock val4 = new TextBlock();
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)val3).Children).Add((UIElement)(object)val4);
				val4.FontFamily = new FontFamily("Tahoma");
				val4.FontSize = 12.0;
				val4.Foreground = (Brush)(object)Brushes.Black;
				((UIElement)val4).IsHitTestVisible = false;
				val4.Text = text;
				((FrameworkElement)val4).Margin = new Thickness(5.0, 0.0, 5.0, 0.0);
				Binding val5 = new Binding("TextVisibility");
				val5.Source = this;
				((FrameworkElement)val3).SetBinding(UIElement.OpacityProperty, val5);
			}
			TerminalVisualInfo value = new TerminalVisualInfo
			{
				Visual = val,
				Text = (FrameworkElement)(object)val3
			};
			_terminalVisuals.Add(item, value);
			if (val != null)
			{
				_visualChildren.Add((UIElement)(object)val);
				DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)this);
				Panel val6 = (Panel)(object)((parent is Panel) ? parent : null);
				if (val6 != null)
				{
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)val);
				}
			}
			if (val3 != null)
			{
				_visualChildren.Add((UIElement)(object)val3);
				DependencyObject parent2 = VisualTreeWalker.GetParent((DependencyObject)(object)this);
				Panel val7 = (Panel)(object)((parent2 is Panel) ? parent2 : null);
				if (val7 != null)
				{
					((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)val3);
				}
			}
		}
	}

	internal FrameworkElement GetVisualElementForTerminal(WireableTerminal terminal)
	{
		if (_terminalVisuals != null && _terminalVisuals.TryGetValue(terminal, out var value))
		{
			return value.Visual;
		}
		return null;
	}

	private void CreateTerminals()
	{
		_terminalVisuals = new Dictionary<WireableTerminal, TerminalVisualInfo>();
		CreateNodeTerminals();
	}

	private FrameworkElement CreateVisualForTerminal(IProvideTerminalVisuals visualProvider, WireableTerminal terminal)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		TerminalVisualPositioning positioning = DeterminePositioning(terminal);
		FrameworkElement val = null;
		if (visualProvider != null)
		{
			val = visualProvider.CreateTerminalVisual(terminal);
		}
		if (val == null)
		{
			object obj = ((FrameworkElement)AdornedElement).TryFindResource(TerminalVisualSupport.TerminalResourceName);
			DataTemplate val2 = (DataTemplate)((obj is DataTemplate) ? obj : null);
			if (val2 != null)
			{
				val = (FrameworkElement)val2.LoadContent();
			}
		}
		if (val == null)
		{
			val = (FrameworkElement)(object)new DefaultTerminalVisual();
		}
		val.DataContext = terminal;
		if (val is ITerminalVisual terminalVisual)
		{
			terminalVisual.Initialize(positioning);
		}
		return val;
	}

	private WireableTerminal GetTerminalFromPosition(object originalSource, UIPosition uipos)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		UIElement adornedElement = AdornedElement;
		Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)((adornedElement is FrameworkElement) ? adornedElement : null));
		if (!(modelForVisual is IViewConnectable viewConnectable))
		{
			return null;
		}
		WireableTerminal wireableTerminal = null;
		FrameworkElement val = (FrameworkElement)((originalSource is FrameworkElement) ? originalSource : null);
		if (val != null)
		{
			foreach (KeyValuePair<WireableTerminal, TerminalVisualInfo> terminalVisual in _terminalVisuals)
			{
				if (terminalVisual.Value.Visual != null && (terminalVisual.Value.Visual == val || ((DependencyObject)(object)terminalVisual.Value.Visual).IsAncestorOf((DependencyObject)(object)val)))
				{
					wireableTerminal = terminalVisual.Key;
					break;
				}
			}
		}
		if (wireableTerminal == null && viewConnectable != null)
		{
			Point position = uipos.GetPosition(AdornedElement);
			foreach (WireableTerminal item in viewConnectable.VisibleTerminals.OfType<WireableTerminal>())
			{
				double x = position.X;
				Point actualHotspot = item.ActualHotspot;
				if (Math.Abs(x - actualHotspot.X) <= 6.0)
				{
					double y = position.Y;
					Point actualHotspot2 = item.ActualHotspot;
					if (Math.Abs(y - actualHotspot2.Y) <= 6.0)
					{
						wireableTerminal = item;
						break;
					}
				}
				if (_tool.InWireOperation)
				{
					Rect bounds = item.Bounds;
					if (bounds.Contains(position))
					{
						wireableTerminal = item;
						break;
					}
				}
			}
		}
		return wireableTerminal;
	}

	private IProvideTerminalVisuals GetVisualProvider()
	{
		if (AdornedElement is IProvideTerminalVisuals result)
		{
			return result;
		}
		return TerminalVisualSupport.GetTerminalVisualProvider((DependencyObject)(object)AdornedElement);
	}

	private void HandleHeartbeatTimerTick(object sender, EventArgs e)
	{
		if (!_madeTextVisible && _terminalTextShowing && Environment.TickCount - _lastMoveTime > 400)
		{
			_madeTextVisible = true;
			DesignerNodeHelpers.ApplyDoubleAnimation((UIElement)(object)this, 1.0, 400, TextVisibilityProperty, "TextVisibility");
		}
	}

	private void HandleLayoutUpdated(object sender, EventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (_updateTerminals && (int)((UIElement)this).Visibility == 0)
		{
			_updateTerminals = false;
			ClearTerminals();
			CreateTerminals();
		}
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		_heartbeatTimer.Start();
		UIElement adornedElement = AdornedElement;
		if (DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)((adornedElement is FrameworkElement) ? adornedElement : null)) is Connectable { Terminals: not null } connectable)
		{
			_connectable = connectable;
			connectable.Terminals.CollectionChanged += TerminalsCollectionChanged;
		}
		((FrameworkElement)this).LayoutUpdated += HandleLayoutUpdated;
		UpdateLastMouseMoveTime();
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		_heartbeatTimer.Stop();
		if (_connectable != null && _connectable.Terminals != null)
		{
			_connectable.Terminals.CollectionChanged -= TerminalsCollectionChanged;
		}
		((FrameworkElement)this).LayoutUpdated -= HandleLayoutUpdated;
	}

	private void MeasureNodeTerminals(Size availableSize)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		UIHelpers.GetVisualRect(AdornedElement, (FrameworkElement)(object)this);
		GeneralTransform adornerTransform = DesignerNodeHelpers.GetAdornerTransform((Adorner)this, AdornedElement);
		PlatformMeasureOverride(availableSize);
		foreach (KeyValuePair<WireableTerminal, TerminalVisualInfo> terminalVisual2 in _terminalVisuals)
		{
			if (terminalVisual2.Value.Text != null)
			{
				((UIElement)terminalVisual2.Value.Text).Measure(availableSize);
			}
			WireableTerminal key = terminalVisual2.Key;
			Rect val = new Rect(key.ActualHotspot, new Size(8.0, 8.0));
			val = val.Offseted(0.0, -4.0);
			val = adornerTransform.TransformBounds(val);
			if (terminalVisual2.Value.Visual is ITerminalVisual terminalVisual)
			{
				terminalVisual.ScaleTo(Math.Min(2.0, val.Width / 8.0));
			}
			if (terminalVisual2.Value.Visual != null)
			{
				((UIElement)terminalVisual2.Value.Visual).Measure(availableSize);
			}
		}
	}

	private void OnMouseEnter(object sender, MouseEventArgs e)
	{
		OnMouseMove(sender, e);
	}

	private void OnMouseLeave(object sender, MouseEventArgs e)
	{
		ClearMouseOverTerminal();
		PlatformMouseLeave(sender, e);
	}

	private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		MouseHelper.ActiveMouseEvent = (MouseEventArgs)(object)e;
		ProcessMouseLeftButtonDown(((RoutedEventArgs)e).OriginalSource, new UIPosition((FrameworkElement)(object)this, (MouseEventArgs)(object)e));
		PlatformMouseLeftButtonDown(sender, e);
	}

	private void OnMouseMove(object sender, MouseEventArgs e)
	{
		ProcessMouseMove(((RoutedEventArgs)e).OriginalSource, new UIPosition((FrameworkElement)(object)this, e));
		PlatformMouseMove(sender, e);
	}

	private void ShowTerminalText(bool showText)
	{
		if (showText == _terminalTextShowing)
		{
			return;
		}
		_terminalTextShowing = showText;
		if (!showText)
		{
			_madeTextVisible = false;
			TextVisibility = 0.0;
		}
		IProvideTerminalVisuals visualProvider = GetVisualProvider();
		if (visualProvider != null && !visualProvider.ShouldShowTerminalNames)
		{
			return;
		}
		foreach (KeyValuePair<WireableTerminal, TerminalVisualInfo> terminalVisual in _terminalVisuals)
		{
			if (terminalVisual.Value.Text != null)
			{
				if (showText)
				{
					((UIElement)terminalVisual.Value.Text).Visibility = (Visibility)0;
				}
				else
				{
					((UIElement)terminalVisual.Value.Text).Visibility = (Visibility)1;
				}
			}
		}
	}

	private void TerminalsCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		DependencyObject parent = VisualTreeWalker.GetParent((DependencyObject)(object)this);
		Panel val = (Panel)(object)((parent is Panel) ? parent : null);
		if (val != null)
		{
			_updateTerminals = true;
			return;
		}
		_connectable.Terminals.CollectionChanged -= TerminalsCollectionChanged;
		((FrameworkElement)this).LayoutUpdated -= HandleLayoutUpdated;
	}

	private void UpdateHighlightTerminal(object previousHighlight, object newHighlight)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		if (previousHighlight == newHighlight)
		{
			return;
		}
		PlatformUpdateHighlightTerminal(previousHighlight, newHighlight);
		if (previousHighlight == newHighlight)
		{
			return;
		}
		foreach (KeyValuePair<WireableTerminal, TerminalVisualInfo> terminalVisual3 in _terminalVisuals)
		{
			if (terminalVisual3.Key == previousHighlight)
			{
				if (terminalVisual3.Value.Visual is ITerminalVisual terminalVisual)
				{
					terminalVisual.HighlightTerminal(highlight: false);
				}
				if (terminalVisual3.Value.Text != null)
				{
					((TextBlock)((PresentationFrameworkCollection<UIElement>)(object)((Panel)(Grid)terminalVisual3.Value.Text).Children)[0]).FontWeight = FontWeights.Normal;
				}
			}
			else if (terminalVisual3.Key == newHighlight)
			{
				if (terminalVisual3.Value.Visual is ITerminalVisual terminalVisual2)
				{
					terminalVisual2.HighlightTerminal(highlight: true);
				}
				if (terminalVisual3.Value.Text != null)
				{
					((TextBlock)((PresentationFrameworkCollection<UIElement>)(object)((Panel)(Grid)terminalVisual3.Value.Text).Children)[0]).FontWeight = FontWeights.Bold;
				}
			}
		}
	}

	private void UpdateMouseOverTerminal(WireableTerminal mouseOver, UIPosition position)
	{
		if (_highlightTerminal != mouseOver)
		{
			object highlightTerminal = _highlightTerminal;
			_highlightTerminal = mouseOver;
			UpdateHighlightTerminal(highlightTerminal, _highlightTerminal);
			_tool.PreviewEndWiringOnTerminal(mouseOver, position);
		}
	}

	private void InitializeCursor()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		((FrameworkElement)this).Cursor = Cursors.None;
		_cursor = new Image();
		((FrameworkElement)_cursor).Width = 32.0;
		((FrameworkElement)_cursor).Height = 32.0;
		_cursor.Stretch = (Stretch)3;
		_cursor.Source = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(this, "Resources/wireCursor.png");
		((UIElement)_cursor).IsHitTestVisible = false;
	}

	private void PlatformMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
	}

	private void PlatformMouseMove(object sender, MouseEventArgs e)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			_cursorPosition = e.GetPosition((UIElement)(object)this);
			((UIElement)this).InvalidateArrange();
		}
		catch (ArgumentException)
		{
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "previousHighlight", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "newHighlight", Justification = "TODO")]
	private void PlatformUpdateHighlightTerminal(object previousHighlight, object newHighlight)
	{
		if (_highlightTerminal != null)
		{
			if (VisualTreeWalker.GetParent((DependencyObject)(object)_cursor) == null)
			{
				_visualChildren.Add((UIElement)(object)_cursor);
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)_cursor);
			}
			((UIElement)_cursor).Visibility = (Visibility)0;
			((UIElement)this).UpdateLayout();
		}
		else
		{
			((UIElement)_cursor).Visibility = (Visibility)1;
		}
	}

	private void PlatformMouseLeave(object sender, MouseEventArgs e)
	{
		((UIElement)_cursor).Visibility = (Visibility)1;
	}

	private void PlatformMeasureOverride(Size availableSize)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (_cursor != null)
		{
			((UIElement)_cursor).Measure(availableSize);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "finalSize", Justification = "TODO")]
	private void PlatformArrangeOverride(Size finalSize)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (_cursor != null && (int)((UIElement)_cursor).Visibility == 0)
		{
			((UIElement)_cursor).Arrange(new Rect(_cursorPosition, new Size(((FrameworkElement)_cursor).ActualWidth, ((FrameworkElement)_cursor).ActualHeight)));
		}
	}

	static WiringTerminalAdorner()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
	}
}
