using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Shell;

public abstract class DocumentEditControl : ContentControl, IDisposable, ISearchablePresentation, IProvideRibbonContent
{
	private bool _didInitialize;

	private IDocumentEditControlInfo _editorInfo;

	public static readonly RoutedEvent SelectionChangedEvent = EventManager.RegisterRoutedEvent("SelectionChanged", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(DocumentEditControl));

	public static readonly RoutedEvent NewItemAddedEvent = EventManager.RegisterRoutedEvent("NewItemAdded", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(DocumentEditControl));

	public static readonly RoutedEvent DocumentEditControlActivatedEvent = EventManager.RegisterRoutedEvent("DocumentEditControlActivated", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(DocumentEditControl));

	public static readonly DependencyProperty ZoomEnabledProperty = DependencyProperty.Register("ZoomEnabled", typeof(bool), typeof(DocumentEditControl), new PropertyMetadata((object)true));

	public static readonly DependencyProperty WindowZoomProperty = DependencyProperty.RegisterAttached("WindowZoom", typeof(double), typeof(DocumentEditControl), new PropertyMetadata((object)1.0));

	private bool _disposed;

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[ImportMany]
	public IEnumerable<Lazy<IProvideRibbonContent, IProvideRibbonContentInfo>> CustomRibbons { get; set; }

	public abstract DesignerEditControl Designer { get; }

	public virtual bool ProhibitUndoRedo => false;

	public virtual IDocumentEditControlInfo EditorInfo
	{
		get
		{
			return _editorInfo;
		}
		set
		{
			_editorInfo = value;
			Document.SetDocument((DependencyObject)(object)this, EditorInfo.Document);
			if (EditorInfo.DataContext != null)
			{
				((FrameworkElement)this).DataContext = EditorInfo.DataContext;
			}
		}
	}

	public bool ZoomEnabled
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(ZoomEnabledProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ZoomEnabledProperty, (object)value);
		}
	}

	public double WindowZoom
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(WindowZoomProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(WindowZoomProperty, (object)value);
		}
	}

	public virtual float AnimationTimeMilliseconds => DefaultAnimationTimeMilliseconds;

	public static float DefaultAnimationTimeMilliseconds => 300f;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Aninations", Justification = "TODO")]
	public virtual bool EnableDefaultEditorAnimations => false;

	protected DocumentEditControl()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		((Control)this).HorizontalContentAlignment = (HorizontalAlignment)3;
		((Control)this).VerticalContentAlignment = (VerticalAlignment)3;
		WindowZoom = 1.0;
		((FrameworkElement)this).Loaded += DocumentEditControl_Loaded;
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(DocumentCommands.AutoFitZoom, OnAutoZoom, OnUpdateAutoZoom));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(DocumentCommands.Zoom100Percent, OnZoom100Percent, OnUpdateZoom100Percent));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(DocumentCommands.ZoomIn, OnZoomIn, OnUpdateZoomIn));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(DocumentCommands.ZoomOut, OnZoomOut, OnUpdateZoomOut));
	}

	public static void AddNewObjectAddedHandler(DependencyObject target, RoutedEventHandler handler)
	{
		UIElement val = (UIElement)(object)((target is UIElement) ? target : null);
		if (val != null)
		{
			val.AddHandler(NewItemAddedEvent, handler);
		}
	}

	public static void RemoveNewObjectAddedHandler(DependencyObject target, RoutedEventHandler handler)
	{
		UIElement val = (UIElement)(object)((target is UIElement) ? target : null);
		if (val != null)
		{
			val.RemoveHandler(NewItemAddedEvent, handler);
		}
	}

	public static void AddSelectionChangedHandler(DependencyObject target, RoutedEventHandler handler)
	{
		UIElement val = (UIElement)(object)((target is UIElement) ? target : null);
		if (val != null)
		{
			val.AddHandler(SelectionChangedEvent, handler);
		}
	}

	public static void RemoveSelectionChangedHandler(DependencyObject target, RoutedEventHandler handler)
	{
		UIElement val = (UIElement)(object)((target is UIElement) ? target : null);
		if (val != null)
		{
			val.RemoveHandler(SelectionChangedEvent, handler);
		}
	}

	public static void AddDocumentEditControlActivatedHandler(DependencyObject target, RoutedEventHandler handler)
	{
		UIElement val = (UIElement)(object)((target is UIElement) ? target : null);
		if (val != null)
		{
			val.AddHandler(DocumentEditControlActivatedEvent, handler);
		}
	}

	public static void RemoveDocumentEditControlActivatedHandler(DependencyObject target, RoutedEventHandler handler)
	{
		UIElement val = (UIElement)(object)((target is UIElement) ? target : null);
		if (val != null)
		{
			val.RemoveHandler(DocumentEditControlActivatedEvent, handler);
		}
	}

	public static DocumentEditControl GetDocumentEditControl(DependencyObject source)
	{
		return UIHelpers.GetParentOfType<DocumentEditControl>(source, null);
	}

	public virtual ICollection<Control> CreateRibbonBars()
	{
		return null;
	}

	public void Activate()
	{
		((Control)this).ApplyTemplate();
		if (Designer != null)
		{
			Designer.Activate();
		}
		else
		{
			((UIElement)this).RaiseEvent(new RoutedEventArgs(SelectionChangedEvent, null));
		}
		OnActivate();
	}

	public void Deactivate()
	{
		if (Designer != null)
		{
			Designer.Deactivate();
		}
		OnDeactivate();
	}

	public virtual void RouteToSelection(RoutedEventArgs args)
	{
		// OpenSilver port: CanExecuteRoutedEventArgs/ExecutedRoutedEventArgs inherit RoutedEventArgs directly (not RoutedUIEventArgs)
		RoutedEventArgs args2 = args;
		if (Designer != null)
		{
			if (Designer.EditPanel != null)
			{
				((UIElement)Designer.EditPanel).RaiseEvent(args2);
			}
			else
			{
				((UIElement)(object)Designer).RaiseEvent(args2);
			}
		}
		else
		{
			((UIElement)this).RaiseEvent(args2);
		}
	}

	public virtual void ZoomToFit()
	{
		if (Designer != null)
		{
			Designer.ZoomToFit();
		}
	}

	public void ZoomIn()
	{
		WindowZoom *= 1.1;
		if (WindowZoom > 10.0)
		{
			WindowZoom = 10.0;
		}
	}

	public void ZoomOut()
	{
		WindowZoom *= 0.9;
		if (WindowZoom < 0.1)
		{
			WindowZoom = 0.1;
		}
	}

	public virtual bool ShouldAnimatePropertyChange(ElementViewModel target, string propertyName)
	{
		if (!EnableDefaultEditorAnimations)
		{
			return false;
		}
		if (propertyName == "DeleteSelection")
		{
			return true;
		}
		if (Designer == null || Designer.SourceFile == null || Designer.SourceFile.TransactionManager == null)
		{
			return false;
		}
		if (Designer.SourceFile.TransactionManager.IsTransactionStarted)
		{
			return false;
		}
		return true;
	}

	public void SpecificDoubleSetup(DoubleAnimation animation, double startValue, double targetValue)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		QuadraticEase val = new QuadraticEase();
		((EasingFunctionBase)val).EasingMode = (EasingMode)0;
		animation.EasingFunction = (IEasingFunction)(object)val;
		animation.From = startValue;
		animation.To = targetValue;
	}

	public void SpecificPointSetup(PointAnimation animation, Point startValue, Point targetValue)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		QuadraticEase val = new QuadraticEase();
		((EasingFunctionBase)val).EasingMode = (EasingMode)0;
		animation.EasingFunction = (IEasingFunction)(object)val;
		animation.From = startValue;
		animation.To = targetValue;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "viewModel", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public Timeline CreateAnimation<T, TAnimation>(Action<TAnimation, T, T> setup, ElementViewModel viewModel, DependencyObject target, PropertyPath pp, T startValue, T targetValue) where TAnimation : Timeline, new()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (target == null)
		{
			return null;
		}
		TAnimation val = new TAnimation();
		setup(val, startValue, targetValue);
		((Timeline)val).Duration = new Duration(TimeSpan.FromMilliseconds(AnimationTimeMilliseconds));
		Storyboard.SetTarget((Timeline)(object)val, target);
		Storyboard.SetTargetProperty((Timeline)(object)val, pp);
		return (Timeline)(object)val;
	}

	public virtual Timeline CreateDoubleAnimation(ElementViewModel viewModel, DependencyObject target, PropertyPath pp, double startValue, double targetValue)
	{
		return this.CreateAnimation<double, DoubleAnimation>((Action<DoubleAnimation, double, double>)SpecificDoubleSetup, viewModel, target, pp, startValue, targetValue);
	}

	public Timeline CreateDoubleAnimation(ElementViewModel viewModel, DependencyObject target, string propertyName, double startValue, double targetValue)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		return CreateDoubleAnimation(viewModel, target, new PropertyPath(propertyName, new object[0]), startValue, targetValue);
	}

	public virtual Timeline CreatePointAnimation(ElementViewModel viewModel, DependencyObject target, PropertyPath pp, Point startValue, Point targetValue)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return this.CreateAnimation<Point, PointAnimation>((Action<PointAnimation, Point, Point>)SpecificPointSetup, viewModel, target, pp, startValue, targetValue);
	}

	public Timeline CreatePointAnimation(ElementViewModel viewModel, DependencyObject target, string propertyName, Point startValue, Point targetValue)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		return CreatePointAnimation(viewModel, target, new PropertyPath(propertyName, new object[0]), startValue, targetValue);
	}

	protected virtual void OnActivate()
	{
	}

	protected virtual void OnDeactivate()
	{
	}

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		base.OnGotFocus(e);
	}

	protected virtual Control CreateDefaultTool()
	{
		return (Control)(object)new OperateTool();
	}

	protected static IEnumerable<string> GetEditingContexts(IEnumerable<IDesignerItem> selection, IEnumerable<IProvideRibbonContent> ribbons)
	{
		List<string> list = new List<string>();
		foreach (IProvideRibbonContent ribbon in ribbons)
		{
			IEnumerable<string> editingContexts = ribbon.GetEditingContexts(selection);
			if (editingContexts != null)
			{
				list.AddRange(editingContexts);
			}
		}
		return list;
	}

	protected static IEnumerable<Control> GetRibbonControls(IEnumerable<IDesignerItem> selection, IEnumerable<IProvideRibbonContent> ribbons)
	{
		List<Control> list = new List<Control>();
		foreach (IProvideRibbonContent ribbon in ribbons)
		{
			IEnumerable<Control> enumerable = ribbon.CreateRibbonContent(selection);
			if (enumerable != null)
			{
				list.AddRange(enumerable);
			}
		}
		return list;
	}

	protected IEnumerable<IProvideRibbonContent> GetRibbonsForElement(FrameworkElement visual)
	{
		Element model = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)visual);
		return from item in CustomRibbons
			where RibbonContentInfoMatches(item.Metadata, visual, model)
			select item.Value;
	}

	protected virtual void Initialize()
	{
		_didInitialize = true;
		if (Designer != null)
		{
			Designer.ActiveTool = CreateDefaultTool();
		}
		else
		{
			ZoomEnabled = false;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	protected bool RibbonContentInfoMatches(IProvideRibbonContentInfo info, FrameworkElement visual, Element model)
	{
		if (model != null && !info.ModelType.IsInstanceOfType(model))
		{
			return false;
		}
		if (visual == null || (object)info.AdornedType == null || info.AdornedType.IsInstanceOfType(visual))
		{
			return true;
		}
		return false;
	}

	private void DocumentEditControl_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		if (!_disposed)
		{
			((Control)this).ApplyTemplate();
			((FrameworkElement)this).Loaded -= DocumentEditControl_Loaded;
			DoInitialize();
		}
	}

	private void DoInitialize()
	{
		if (_disposed || _didInitialize)
		{
			return;
		}
		if (Designer != null && Designer.EditPanel != null && !((DependencyObject)(object)this).IsAncestorOf((DependencyObject)(object)Designer.EditPanel))
		{
			((DependencyObject)this).Dispatcher.PlatformBeginInvokeBackground(() =>
			{
				DoInitialize();
			});
			return;
		}
		Initialize();
		if (Designer != null)
		{
			Designer.Initialize();
		}
	}

	private void OnAutoZoom(object sender, ExecutedRoutedEventArgs e)
	{
		ZoomToFit();
	}

	private void OnUpdateAutoZoom(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = ZoomEnabled;
	}

	private void OnZoom100Percent(object sender, ExecutedRoutedEventArgs e)
	{
		WindowZoom = 1.0;
		e.Handled = true;
	}

	private void OnUpdateZoom100Percent(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = WindowZoom != 1.0 && ZoomEnabled;
		e.Handled = true;
	}

	private void OnZoomIn(object sender, ExecutedRoutedEventArgs e)
	{
		ZoomIn();
		e.Handled = true;
	}

	private void OnUpdateZoomIn(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = WindowZoom < 10.0 && ZoomEnabled;
		e.Handled = true;
	}

	private void OnZoomOut(object sender, ExecutedRoutedEventArgs e)
	{
		ZoomOut();
		e.Handled = true;
	}

	private void OnUpdateZoomOut(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = WindowZoom > 0.1 && ZoomEnabled;
		e.Handled = true;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		_disposed = true;
	}

	public virtual bool EditsModelElement(Element modelElement)
	{
		if (Designer != null)
		{
			return Designer.EditsModelElement(modelElement);
		}
		if (((ContentControl)this).Content is ISearchablePresentation searchablePresentation)
		{
			return searchablePresentation.EditsModelElement(modelElement);
		}
		return false;
	}

	public virtual void FindFrameworkElementForModelElement(Element modelElement, bool select, bool clearSelectionFirst, bool highlight, Action<FrameworkElement> findComplete)
	{
		if (!_didInitialize)
		{
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				FindFrameworkElementForModelElement(modelElement, select, clearSelectionFirst, highlight, findComplete);
			}));
			return;
		}
		DesignerEditControl designer = Designer;
		if (designer != null)
		{
			designer.FindFrameworkElementForModelElement(modelElement, select, clearSelectionFirst, highlight, findComplete);
		}
		else if (((ContentControl)this).Content is ISearchablePresentation searchablePresentation)
		{
			searchablePresentation.FindFrameworkElementForModelElement(modelElement, select, clearSelectionFirst, highlight, findComplete);
		}
		else if (findComplete != null)
		{
			findComplete(null);
		}
	}

	public virtual IEnumerable<Control> CreateRibbonContent(IEnumerable<IDesignerItem> selection)
	{
		IEnumerable<IProvideRibbonContent> enumerable = GetRibbonsForElement(selection.First().View);
		foreach (FrameworkElement item in selection.Select((IDesignerItem item) => item.View).Skip(1))
		{
			enumerable = enumerable.Intersect(GetRibbonsForElement(item));
		}
		return GetRibbonControls(selection, enumerable);
	}

	public virtual IEnumerable<string> GetEditingContexts(IEnumerable<IDesignerItem> selection)
	{
		IEnumerable<IProvideRibbonContent> enumerable = GetRibbonsForElement(selection.First().View);
		foreach (FrameworkElement item in selection.Select((IDesignerItem item) => item.View).Skip(1))
		{
			enumerable = enumerable.Intersect(GetRibbonsForElement(item));
		}
		return GetEditingContexts(selection, enumerable);
	}

	static DocumentEditControl()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected Obj, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
	}
}
