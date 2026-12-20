using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Browser;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.ContextHelp;
using NationalInstruments.ContextHelp.HelpContent;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.PluginInterfaces;
using NationalInstruments.X3.Shared;
using NationalInstruments.X3.X3VI.Design.ViewModel.App;

namespace NationalInstruments.X3.X3VI.Design;

public sealed partial class ContextHelpControl : X3ChildWindow, IPartImportsSatisfiedNotification, IWeakEventListener
{
	private const double MinLayoutRootWidth = 190.0;

	private const double MinLayoutRootHeight = 138.0;

	private double _cachedLayoutRootHeight;

	private double _cachedLayoutRootWidth;

	private Point _cachedMousePositionScreen;

	private bool _resizeFlag;

	private TextBlock _titleTextBlock;

	private FrameworkElement _rootVisualForSizeChanged;

	private IHelpContent _savedHelp;

	private ContextHelpFramework _contextHelpFramework;





	[Import]
	public IOpenUrlHelper OpenUrlHelper { get; set; }

	[Import]
	public RootViewModel RootViewModel { get; set; }

	[Import]
	public PreferencesManager PreferencesManager { get; set; }

	[Import]
	public IX3Editor X3Editor { get; set; }

	[Import]
	public RichTextBoxParser RichTextBoxParser { get; set; }

	public override ModalityState ModalityState => ModalityState.None;

	public override Style ChildWindowStyle
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			return (Style)((FrameworkElement)this).Resources[(object)"ContextHelpChildWindowStyle"];
		}
	}

	private bool ShouldBeOpen
	{
		get
		{
			if (PreferencesManager.ShowContextHelp && ContextHelpFramework != null)
			{
				return !RootViewModel.EditorDisabled;
			}
			return false;
		}
	}

	private ContextHelpFramework ContextHelpFramework
	{
		get
		{
			return _contextHelpFramework;
		}
		set
		{
			if (value != _contextHelpFramework)
			{
				if (_contextHelpFramework != null)
				{
					_contextHelpFramework.LatestHelpContentChanged -= HandleContextHelpTextChanged;
				}
				_contextHelpFramework = value;
				if (_contextHelpFramework != null)
				{
					_contextHelpFramework.LatestHelpContentChanged += HandleContextHelpTextChanged;
				}
			}
		}
	}

	private void HandleContextHelpTextChanged(object sender, ContextHelpEventArgs e)
	{
		DisplayHelp(e.HelpContent);
	}

	public ContextHelpControl()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected Obj, but got Unknown
		((Control)this).IsTabStop = false;
		InitializeComponent();
		_resizeFlag = false;
		SetLayoutRootWidth(190.0);
		SetLayoutRootHeight(138.0);
		Title = GeneralDialogs.ContextHelpTitle;
		((FrameworkElement)LayoutRoot).SizeChanged += LayoutRoot_SizeChanged;
		((FrameworkElement)LayoutRoot).SizeChanged += LayoutRoot_SizeChanged_LoadPositioningHelper;
		((UIElement)this).GotFocus += ContextHelpControlChildWindow_GotFocus;
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		((Control)CloseButton).IsTabStop = false;
	}

	private void ContextHelpControlChildWindow_GotFocus(object sender, RoutedEventArgs e)
	{
		KeyboardHelpers.LastRootedFocusedControl.Focus();
	}

	public override void OnLostFocusMustBeImplementedInLeafAndMustSealImplementer()
	{
		Delegate obj = Delegate.CreateDelegate(typeof(RoutedEventHandler), this, "ChildWindow_LostFocus");
		((UIElement)this).LostFocus -= (RoutedEventHandler)(object)((obj is RoutedEventHandler) ? obj : null);
	}

	private void SetLayoutRootWidth(double desiredWidth)
	{
		((FrameworkElement)LayoutRoot).Width = Math.Max(190.0, desiredWidth);
	}

	private void SetLayoutRootHeight(double desiredHeight)
	{
		((FrameworkElement)LayoutRoot).Height = Math.Max(138.0, desiredHeight);
	}

	private void LayoutRoot_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (_titleTextBlock == null)
		{
			_titleTextBlock = VisualTreeWalker.FindVisualChild<TextBlock>((DependencyObject)(object)this);
		}
		((FrameworkElement)_titleTextBlock).Width = Math.Max(((FrameworkElement)_scrollViewer).ActualWidth - 25.0, 0.0);
		EnsureInBounds();
	}

	private bool GetSizingInformation(bool allowEmptyContentRootRect, out FrameworkElement contentRoot, out TranslateTransform translateTransform, out Rect contentRootRect, out Rect applicationRect)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected Obj, but got Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected Obj, but got Unknown
		contentRoot = null;
		translateTransform = null;
		contentRootRect = default;
		applicationRect = default;
		if (VisualTreeHelper.GetChildrenCount((DependencyObject)(object)this) == 0)
		{
			return false;
		}
		FrameworkElement val = (FrameworkElement)VisualTreeHelper.GetChild((DependencyObject)(object)this, 0);
		FrameworkElement val2 = (FrameworkElement)val.FindName("ContentRoot");
		if (!allowEmptyContentRootRect && (val2.ActualWidth == 0.0 || val2.ActualHeight == 0.0))
		{
			return false;
		}
		double actualWidth = ((FrameworkElement)Application.Current.RootVisual).ActualWidth;
		double actualHeight = ((FrameworkElement)Application.Current.RootVisual).ActualHeight;
		Rect val3 = new Rect(0.0, 0.0, actualWidth, actualHeight);
		Rect val4 = new Rect(0.0, 0.0, val2.ActualWidth, val2.ActualHeight);
		TransformGroup val5 = (TransformGroup)((UIElement)val2).RenderTransform;
		IEnumerable<TranslateTransform> enumerable = ((IEnumerable)val5.Children).OfType<TranslateTransform>();
		foreach (TranslateTransform item in enumerable)
		{
			val4 = ((GeneralTransform)item).TransformBounds(val4);
		}
		if (!enumerable.Any())
		{
			X3Log.DebugLog.Assert(condition: false, "Unexpected lack of TranslateTransform");
			((PresentationFrameworkCollection<Transform>)(object)val5.Children).Add((Transform)new TranslateTransform());
		}
		contentRoot = val2;
		translateTransform = enumerable.First();
		contentRootRect = val4;
		applicationRect = val3;
		return true;
	}

	private void EnsureInBounds()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (!GetSizingInformation(allowEmptyContentRootRect: false, out var _, out var translateTransform, out var contentRootRect, out var applicationRect))
		{
			return;
		}
		Point val = new Point(contentRootRect.Left, contentRootRect.Top);
		Point val2 = new Point(contentRootRect.Right, contentRootRect.Bottom);
		if (!applicationRect.Contains(val) || !applicationRect.Contains(val2))
		{
			Point val3 = new Point(Math.Max(0.0, contentRootRect.X), Math.Max(0.0, contentRootRect.Y));
			if (contentRootRect.Right > applicationRect.Right)
			{
				val3.X = Math.Max(0.0, applicationRect.Right - contentRootRect.Width);
			}
			if (contentRootRect.Bottom > applicationRect.Bottom)
			{
				val3.Y = Math.Max(0.0, applicationRect.Bottom - contentRootRect.Height);
			}
			TranslateTransform val4 = translateTransform;
			val4.X += val3.X - contentRootRect.X;
			TranslateTransform val5 = translateTransform;
			val5.Y += val3.Y - contentRootRect.Y;
		}
		SetLayoutRootWidth(Math.Min(((FrameworkElement)LayoutRoot).Width, applicationRect.Width - 50.0));
		SetLayoutRootHeight(Math.Min(((FrameworkElement)LayoutRoot).Height, applicationRect.Height - 50.0));
	}

	public void ShowWindow()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		Show();
		DisplayHelp(_savedHelp);
		if (_rootVisualForSizeChanged == null)
		{
			_rootVisualForSizeChanged = (FrameworkElement)Application.Current.RootVisual;
			_rootVisualForSizeChanged.SizeChanged += ApplicationRoot_SizeChanged;
		}
		EnsureInBounds();
	}

	private void ApplicationRoot_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		EnsureInBounds();
	}

	private void LayoutRoot_SizeChanged_LoadPositioningHelper(object sender, SizeChangedEventArgs e)
	{
		LoadPositioning();
	}

	private void LoadPositioning()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		((FrameworkElement)LayoutRoot).SizeChanged -= LayoutRoot_SizeChanged_LoadPositioningHelper;
		if (GetSizingInformation(allowEmptyContentRootRect: true, out var _, out var translateTransform, out var contentRootRect, out var _))
		{
			ContextHelpPositioningInfo? contextHelpPositioningInfo = PreferencesManager.ContextHelpPositioningInfo;
			if (contextHelpPositioningInfo.HasValue)
			{
				SetLayoutRootWidth(contextHelpPositioningInfo.Value.LayoutRootWidth);
				SetLayoutRootHeight(contextHelpPositioningInfo.Value.LayoutRootHeight);
				TranslateTransform val = translateTransform;
				val.X += contextHelpPositioningInfo.Value.ContentRootRectX - contentRootRect.X;
				TranslateTransform val2 = translateTransform;
				val2.Y += contextHelpPositioningInfo.Value.ContentRootRectY - contentRootRect.Y;
			}
		}
		else
		{
			((FrameworkElement)LayoutRoot).SizeChanged += LayoutRoot_SizeChanged_LoadPositioningHelper;
		}
	}

	private void SavePositioning()
	{
		if (GetSizingInformation(allowEmptyContentRootRect: true, out var _, out var _, out var contentRootRect, out var _))
		{
			ContextHelpPositioningInfo value = new ContextHelpPositioningInfo
			{
				LayoutRootWidth = ((FrameworkElement)LayoutRoot).Width,
				LayoutRootHeight = ((FrameworkElement)LayoutRoot).Height,
				ContentRootRectX = contentRootRect.X,
				ContentRootRectY = contentRootRect.Y
			};
			PreferencesManager.ContextHelpPositioningInfo = value;
		}
	}

	protected override void OnClosing(CancelEventArgs e)
	{
		SavePositioning();
		base.OnClosing(e);
	}

	protected override void OnClosed(EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		base.OnClosed(e);
		if (_rootVisualForSizeChanged != null)
		{
			_rootVisualForSizeChanged.SizeChanged -= ApplicationRoot_SizeChanged;
			_rootVisualForSizeChanged = null;
		}
		((DependencyObject)Application.Current.RootVisual).SetValue(Control.IsEnabledProperty, (object)true);
	}

	public void DisplayHelp(IHelpContent help)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected Obj, but got Unknown
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected Obj, but got Unknown
		if (help == null)
		{
			help = new RichTextHelpContent(new Tuple<string, string, string>(MenuStrings.HelpShowContextHelp, ContextHelpDefaultMessage.ContextHelpDefaultMessageText, ContextHelpDefaultMessage.ContextHelpDefaultUrl));
		}
		_savedHelp = help;
		if (!PreferencesManager.ShowContextHelp || _richTextBlock == null)
		{
			return;
		}
		Tuple<string, string, string> tuple = (Tuple<string, string, string>)help.HelpContent;
		if (tuple == null)
		{
			return;
		}
		Title = tuple.Item1;
		List<Block> list;
		try
		{
			string xml = "<RichTextDocument>" + tuple.Item2 + "</RichTextDocument>";
			list = RichTextBoxParser.Parse(xml, ignoreWhitespace: true);
		}
		catch (ArgumentNullException)
		{
			list = null;
		}
		catch (ArgumentException)
		{
			list = new List<Block>();
			Paragraph val = new Paragraph();
			InlineCollection inlines = val.Inlines;
			Run val2 = new Run();
			val2.Text = HttpUtility.HtmlDecode(tuple.Item2);
			((PresentationFrameworkCollection<Inline>)(object)inlines).Add((Inline)(object)val2);
			list.Add((Block)(object)val);
		}
		((PresentationFrameworkCollection<Block>)(object)_richTextBlock.Blocks).Clear();
		if (list != null)
		{
			foreach (Block item in list)
			{
				((PresentationFrameworkCollection<Block>)(object)_richTextBlock.Blocks).Add(item);
			}
		}
		if (!string.IsNullOrEmpty(tuple.Item3))
		{
			Hyperlink val3 = new Hyperlink();
			((Span)val3).Inlines.Add(GeneralEditor.MoreInformationLink);
			val3.CommandParameter = tuple.Item3;
			val3.Click += MoreInformationHyperlink_Click;
			Paragraph val4 = new Paragraph();
			((PresentationFrameworkCollection<Inline>)(object)val4.Inlines).Add((Inline)(object)val3);
			((PresentationFrameworkCollection<Block>)(object)_richTextBlock.Blocks).Add((Block)(object)val4);
		}
	}

	private void MoreInformationHyperlink_Click(object sender, RoutedEventArgs e)
	{
		OpenUrlHelper.OpenUrl((string)((Hyperlink)((sender is Hyperlink) ? sender : null)).CommandParameter);
	}

	private void CloseButton_Click(object sender, RoutedEventArgs e)
	{
		PreferencesManager.ShowContextHelp = !PreferencesManager.ShowContextHelp;
	}

	private void Grid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		_resizeFlag = false;
		((UIElement)sender).ReleaseMouseCapture();
	}

	private void DragCornerButton_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		e.Handled = true;
		_resizeFlag = true;
		_cachedMousePositionScreen = ((MouseEventArgs)e).GetPosition(Application.Current.RootVisual);
		_cachedLayoutRootWidth = ((FrameworkElement)LayoutRoot).Width;
		_cachedLayoutRootHeight = ((FrameworkElement)LayoutRoot).Height;
		((UIElement)sender).CaptureMouse();
	}

	private void DragCornerButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		_resizeFlag = false;
		((UIElement)sender).ReleaseMouseCapture();
	}

	private void Grid_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (_resizeFlag)
		{
			Point position = e.GetPosition(Application.Current.RootVisual);
			Point val = default;
			val.X = position.X - _cachedMousePositionScreen.X;
			val.Y = position.Y - _cachedMousePositionScreen.Y;
			double layoutRootWidth = _cachedLayoutRootWidth + val.X;
			double layoutRootHeight = _cachedLayoutRootHeight + val.Y;
			SetLayoutRootWidth(layoutRootWidth);
			SetLayoutRootHeight(layoutRootHeight);
		}
	}

	public void OnImportsSatisfied()
	{
		PropertyChangedEventManager.AddListener(PreferencesManager, this, string.Empty);
		RootViewModel.PropertyChanged += (object sender, PropertyChangedEventArgs e) =>
		{
			string propertyName = e.PropertyName;
			if (propertyName == "EditorDisabled" || propertyName == "RootViewSelectedTab")
			{
				RefreshContextHelpFramework();
				RefreshVisibility();
			}
		};
		RefreshContextHelpFramework();
		RefreshVisibility();
		X3Editor.ApplicationExit += X3Editor_ApplicationExit;
	}

	private void X3Editor_ApplicationExit(object sender, EventArgs e)
	{
		SavePositioning();
	}

	private void RefreshVisibility()
	{
		if (ShouldBeOpen)
		{
			ShowWindow();
		}
		else
		{
			Close();
		}
	}

	private void RefreshContextHelpFramework()
	{
		ContextHelpFramework contextHelpFramework = null;
		X3ProjectInstance x3ProjectInstance = RootViewModel.RootViewSelectedTab.X3ProjectInstance;
		if (x3ProjectInstance != null)
		{
			contextHelpFramework = x3ProjectInstance.GetExportedValue<ContextHelpFramework>();
		}
		ContextHelpFramework = contextHelpFramework;
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			string propertyName = ((PropertyChangedEventArgs)e).PropertyName;
			if (sender == PreferencesManager && propertyName == "ShowContextHelp")
			{
				RefreshVisibility();
			}
		}
		return true;
	}

}
