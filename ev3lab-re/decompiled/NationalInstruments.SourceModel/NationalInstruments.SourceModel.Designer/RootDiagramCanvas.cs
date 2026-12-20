using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.SourceModel.Designer;

public class RootDiagramCanvas : DiagramCanvas, IElementPresentation, IPanningDiagram
{
	public static readonly DependencyProperty RootDiagramCanvasProperty = DependencyProperty.RegisterAttached("RootDiagramCanvas", typeof(RootDiagramCanvas), typeof(RootDiagramCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

	private ITransactionManager _transactionManager;

	private bool _boundToModel;

	private Rect _boundingRect;

	private bool _firstBinding = true;

	private bool _doingInitialLayout;

	private Dictionary<Element, FrameworkElement> _removedPresentationElements = new Dictionary<Element, FrameworkElement>();

	private int _inHandleUserModificationComplete;

	private List<Action> _eventsToFireWhenVisualTreeFrozen = new List<Action>();

	private List<Lazy<IProvidePresentationResources, IProvidePresentationResourcesInfo>> _addedPresentationProviders;

	private List<Lazy<IProvidePresentationResources, IProvidePresentationResourcesInfo>> _unaddedPresentationProviders;

	public override bool FullyInitialized => _boundToModel;

	public override bool IsRootDiagram => true;

	private ITransactionManager TransactionManager
	{
		set
		{
			if (_transactionManager != null)
			{
				_transactionManager.TransactionStarted -= TransactionManager_CompositeTransactionStarted;
				_transactionManager.TransactionStateChanged -= TransactionManager_CompositeTransactionCompleted;
			}
			_transactionManager = value;
			if (_transactionManager != null)
			{
				_transactionManager.TransactionStarted += TransactionManager_CompositeTransactionStarted;
				_transactionManager.TransactionStateChanged += TransactionManager_CompositeTransactionCompleted;
			}
		}
	}

	[ImportMany]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IEnumerable<Lazy<IProvidePresentationResources, IProvidePresentationResourcesInfo>> PresentationProviders { get; set; }

	public Rect ModelBoundingRect
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _boundingRect;
		}
	}

	public static void SetRootDiagramCanvas(DependencyObject target, RootDiagramCanvas canvas)
	{
		target.SetValue(RootDiagramCanvasProperty, (object)canvas);
	}

	public static RootDiagramCanvas GetRootDiagramCanvas(DependencyObject target)
	{
		return target.GetInheritedValue(RootDiagramCanvasProperty) as RootDiagramCanvas;
	}

	public RootDiagramCanvas()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		EnableAutoOffset(enable: true);
		SetRootDiagramCanvas((DependencyObject)(object)this, this);
		DesignerSurfaceProperties.SetFreezeDuringMovement((DependencyObject)(object)this, freeze: false);
		DesignerEditControl.AddModelVisualRemovingHandler((DependencyObject)(object)this, HandleModelVisualRemoving);
		DesignerSurfaceProperties.SetHighlightDesignerParents((DependencyObject)(object)this, val: true);
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
	}

	protected override void OnLoadedInitialize()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		Size gridlineSpacing = DesignerSurfaceProperties.GetGridlineSpacing((DependencyObject)(object)this);
		if (gridlineSpacing.Width != 0.0)
		{
			OffsetPadding = new Thickness(gridlineSpacing.Width * 4.0);
		}
		else
		{
			OffsetPadding = new Thickness(50.0);
		}
		InitializeDynamicPresentationProviders();
	}

	protected override void PerformPendingBinding()
	{
		if (_firstBinding)
		{
			_doingInitialLayout = true;
		}
		base.PerformPendingBinding();
		if (_firstBinding)
		{
			((UIElement)this).UpdateLayout();
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				_doingInitialLayout = false;
			}));
			_firstBinding = false;
		}
	}

	public virtual void BindToModel(SourceFile sourceFile)
	{
		sourceFile.Host.CompositionContainer.SatisfyImportsOnce(this);
		((FrameworkElement)this).DataContext = ((DependencyObject)(object)this).GetInheritedValue(FrameworkElement.DataContextProperty);
		_boundToModel = true;
		if (UIHelpers.IsRooted((DependencyObject)(object)this))
		{
			DoLoaded();
			UpdateBounds();
		}
	}

	public void StartHandleUserModificationComplete()
	{
		_inHandleUserModificationComplete++;
	}

	public void EndHandleUserModificationComplete()
	{
		_inHandleUserModificationComplete--;
	}

	internal void EnqueueEventForWhenVisualTreeFrozen(Action a)
	{
		if (_inHandleUserModificationComplete > 0)
		{
			_eventsToFireWhenVisualTreeFrozen.Add(a);
		}
		else
		{
			a();
		}
	}

	protected override void HandleUserModificationComplete(object sender, AtomicActionCompleteEventArgs e)
	{
		base.HandleUserModificationComplete(sender, e);
		if (e.Pass < 2)
		{
			e.NeedsAnotherPass = true;
		}
		else
		{
			if (e.Pass != 2)
			{
				return;
			}
			using (VisualTreeWalker.VisualTreeIsFrozen())
			{
				for (int i = 0; i < _eventsToFireWhenVisualTreeFrozen.Count; i++)
				{
					_eventsToFireWhenVisualTreeFrozen[i]();
				}
			}
			_eventsToFireWhenVisualTreeFrozen.Clear();
		}
	}

	public IElementViewModel BindToElement(DesignerEditControl editControl, Element element)
	{
		BindToModel((SourceFile)element);
		return null;
	}

	public void InitializeElement(Element element)
	{
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		if (((FrameworkElement)this).DataContext is Diagram diagram)
		{
			TransactionManager = diagram.TransactionManager;
		}
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		TransactionManager = null;
	}

	private void HandleModelVisualRemoving(object sender, RoutedEventArgs e)
	{
		ModelVisualRemovingEventArgs e2 = (ModelVisualRemovingEventArgs)(object)e;
		if (!e2.ReAdd)
		{
			object originalSource = e.GetOriginalSource();
			FrameworkElement val = (FrameworkElement)((originalSource is FrameworkElement) ? originalSource : null);
			Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)val);
			_removedPresentationElements[modelForVisual] = val;
		}
	}

	public void AddInUserModificationRemovedElement(FrameworkElement visual)
	{
		Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)visual);
		_removedPresentationElements[modelForVisual] = visual;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Unreclaimed", Justification = "TODO")]
	public IEnumerable<FrameworkElement> GetUnreclaimedVisuals(FrameworkElement visual)
	{
		List<KeyValuePair<Element, FrameworkElement>> list = _removedPresentationElements.Where((KeyValuePair<Element, FrameworkElement> entry) => (object)VisualTreeWalker.GetParent((DependencyObject)(object)entry.Value) == visual).ToList();
		list.ForEach((KeyValuePair<Element, FrameworkElement> current) =>
		{
			_removedPresentationElements.Remove(current.Key);
		});
		return list.Select((KeyValuePair<Element, FrameworkElement> current) => current.Value);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "Go away")]
	internal FrameworkElement GetChildFromCache(DiagramCanvas parent, Element modelElement)
	{
		FrameworkElement val = null;
		if (Enumerable.Contains(_removedPresentationElements.Keys, modelElement) && DesignerNodeProperties.GetFacade((DependencyObject)(object)_removedPresentationElements[modelElement]) == modelElement.Facade)
		{
			val = _removedPresentationElements[modelElement];
			if (VisualTreeWalker.GetParent((DependencyObject)(object)val) is DiagramCanvas diagramCanvas && diagramCanvas != parent)
			{
				diagramCanvas.RemoveChild(val, force: true, forReuse: true);
			}
			_removedPresentationElements.Remove(modelElement);
		}
		SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)this);
		PlacementTool placementTool = PlacementTool.GetPlacementTool((FrameworkElement)(object)this);
		if (val == null)
		{
			foreach (KeyValuePair<Element, FrameworkElement> removedPresentationElement in _removedPresentationElements)
			{
				if ((selectionTool == null || !selectionTool.IsItemSelected((DependencyObject)(object)removedPresentationElement.Value)) && (placementTool == null || !placementTool.CurrentVisualElements.Contains(removedPresentationElement.Value)) && (object)removedPresentationElement.Key.GetType() == modelElement.GetType() && DesignerNodeProperties.GetFacade((DependencyObject)(object)removedPresentationElement.Value) == modelElement.Facade && (object)VisualTreeWalker.GetParent((DependencyObject)(object)removedPresentationElement.Value) == parent)
				{
					val = removedPresentationElement.Value;
					if (VisualTreeWalker.GetParent((DependencyObject)(object)val) is DiagramCanvas diagramCanvas2 && diagramCanvas2 != parent)
					{
						diagramCanvas2.RemoveChild(val, force: true, forReuse: true);
					}
					_removedPresentationElements.Remove(removedPresentationElement.Key);
					break;
				}
			}
			if (val == null)
			{
				foreach (KeyValuePair<Element, FrameworkElement> removedPresentationElement2 in _removedPresentationElements)
				{
					if ((selectionTool == null || !selectionTool.IsItemSelected((DependencyObject)(object)removedPresentationElement2.Value)) && (placementTool == null || !placementTool.CurrentVisualElements.Contains(removedPresentationElement2.Value)) && (object)removedPresentationElement2.Key.GetType() == modelElement.GetType() && DesignerNodeProperties.GetFacade((DependencyObject)(object)removedPresentationElement2.Value) == modelElement.Facade)
					{
						val = removedPresentationElement2.Value;
						if (VisualTreeWalker.GetParent((DependencyObject)(object)val) is DiagramCanvas diagramCanvas3 && diagramCanvas3 != parent)
						{
							diagramCanvas3.RemoveChild(val, force: true, forReuse: true);
						}
						_removedPresentationElements.Remove(removedPresentationElement2.Key);
						break;
					}
				}
			}
		}
		return val;
	}

	private void TransactionManager_CompositeTransactionStarted(object sender, TransactionEventArgs e)
	{
		SuspendAutoOffset(suspend: true);
	}

	private void TransactionManager_CompositeTransactionCompleted(object sender, TransactionEventArgs e)
	{
		if (e.Reason != TransactionChangeReason.Completed)
		{
			return;
		}
		((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
		{
			SuspendAutoOffset(suspend: false);
			if (UIHelpers.IsRooted((DependencyObject)(object)this))
			{
				UpdateBounds();
			}
			_removedPresentationElements.Clear();
		}));
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Size GetViewportArea()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		Size result = new Size(0.0, 0.0);
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		if (designer != null)
		{
			result.Width = designer.ScrollViewer.ViewportWidth;
			result.Height = designer.ScrollViewer.ViewportHeight;
			GeneralTransform val = ((UIElement)(object)designer.ScrollViewer).TransformToDescendant((UIElement)(object)this);
			if (val != null)
			{
				Rect val2 = val.TransformBounds(new Rect(0.0, 0.0, result.Width, result.Height));
				result.Width = val2.Width;
				result.Height = val2.Height;
			}
		}
		return result;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Point GetScrollPosition()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		Point result = new Point(0.0, 0.0);
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		if (designer != null)
		{
			Point val = new Point(designer.ScrollViewer.HorizontalOffset, designer.ScrollViewer.VerticalOffset);
			GeneralTransform val2 = ((UIElement)(object)designer.ScrollViewer).TransformToDescendant((UIElement)(object)this);
			if (val2 != null)
			{
				Rect val3 = val2.TransformBounds(new Rect(0.0, 0.0, val.X, val.Y));
				result.X = val3.Width;
				result.Y = val3.Height;
			}
		}
		return result;
	}

	public void SetScrollPosition(Point scrollPosition, bool scrollX, bool scrollY)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (_doingInitialLayout)
		{
			return;
		}
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		if (designer != null)
		{
			if (scrollPosition.X < 0.0)
			{
				scrollPosition.X = 0.0;
			}
			if (scrollPosition.Y < 0.0)
			{
				scrollPosition.Y = 0.0;
			}
			GeneralTransform val = ((UIElement)(object)this).TransformToAncestor((UIElement)(object)designer.ScrollViewer);
			Rect val2 = val.TransformBounds(new Rect(0.0, 0.0, scrollPosition.X, scrollPosition.Y));
			scrollPosition.X = val2.Width;
			scrollPosition.Y = val2.Height;
			if (scrollX)
			{
				designer.ScrollViewer.ScrollToHorizontalOffset(Math.Round(scrollPosition.X));
			}
			if (scrollY)
			{
				designer.ScrollViewer.ScrollToVerticalOffset(Math.Round(scrollPosition.Y));
			}
		}
	}

	protected override void OnOffsetChanged(OffsetChangedEventsArgs args)
	{
		base.OnOffsetChanged(args);
		UpdateBounds();
	}

	protected override Point TrimOffset(Point oldOffset, Point newOffset)
	{
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		if (_doingInitialLayout)
		{
			return base.TrimOffset(oldOffset, newOffset);
		}
		try
		{
			Point scrollPosition = GetScrollPosition();
			Point val = scrollPosition;
			double val2 = oldOffset.X - newOffset.X;
			double num = Math.Min(scrollPosition.X, val2);
			if (num != 0.0)
			{
				val.X = scrollPosition.X - num;
			}
			newOffset.X = oldOffset.X - num;
			double val3 = oldOffset.Y - newOffset.Y;
			double num2 = Math.Min(scrollPosition.Y, val3);
			if (num2 != 0.0)
			{
				val.Y = scrollPosition.Y - num2;
			}
			newOffset.Y = oldOffset.Y - num2;
			if (scrollPosition != val)
			{
				SetScrollPosition(val, val.X != scrollPosition.X, val.Y != scrollPosition.Y);
			}
		}
		catch (ArgumentException)
		{
			return new Point(0.0, 0.0);
		}
		return newOffset;
	}

	protected override Size MeasureOverride(Size constraint)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		Size result = base.MeasureOverride(constraint);
		if (IsRootDiagram)
		{
			Rect neededBounds = DesignerSurfaceProperties.GetNeededBounds((DependencyObject)(object)this);
			DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
			if (designer != null)
			{
				Point val = new Point(designer.ScrollViewer.ViewportWidth, designer.ScrollViewer.ViewportHeight);
				Point scrollPosition = GetScrollPosition();
				GeneralTransform val2 = ((UIElement)(object)designer.ScrollViewer).TransformToDescendant((UIElement)(object)this);
				if (val2 != null)
				{
					Rect val3 = val2.TransformBounds(new Rect(0.0, 0.0, val.X, val.Y));
					if (neededBounds.Width < val3.Width)
					{
						neededBounds.Width += 2.0 * val3.Width;
					}
					else
					{
						neededBounds.Width += val3.Width;
					}
					if (neededBounds.Height < val3.Height)
					{
						neededBounds.Height += 2.0 * val3.Height;
					}
					else
					{
						neededBounds.Height += val3.Height;
					}
					val.X = val3.Width;
					val.Y = val3.Height;
					double x = val.X;
					double y = val.Y;
					double num = x;
					Point offset = Offset;
					x = num + offset.X;
					double num2 = y;
					Point offset2 = Offset;
					y = num2 + offset2.Y;
					y += scrollPosition.Y;
					if (x > neededBounds.Width)
					{
						neededBounds.Width = x;
					}
					if (y > neededBounds.Height)
					{
						neededBounds.Height = y;
					}
				}
			}
			return new Size(neededBounds.Right - Math.Min(neededBounds.Left, 0.0), neededBounds.Bottom - Math.Min(neededBounds.Top, 0.0));
		}
		return result;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return base.ArrangeOverride(finalSize);
	}

	protected void UpdateBounds()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Count > 0)
		{
			foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
			{
				Rect elementRect = DesignerNodeHelpers.GetElementRect((UIElement)(FrameworkElement)item);
				if (flag)
				{
					_boundingRect = elementRect;
					flag = false;
				}
				else
				{
					_boundingRect.Union(elementRect);
				}
			}
		}
		else
		{
			_boundingRect = new Rect(0.0, 0.0, 50.0, 50.0);
		}
		Rect boundingRect = _boundingRect;
		Rect neededBounds = DesignerSurfaceProperties.GetNeededBounds((DependencyObject)(object)this);
		if (boundingRect != neededBounds)
		{
			DesignerSurfaceProperties.SetNeededBounds((DependencyObject)(object)this, boundingRect);
			((UIElement)this).InvalidateMeasure();
			Notify("NeededBounds");
		}
	}

	private int PresentationMatchDistance(Lazy<IProvidePresentationResources, IProvidePresentationResourcesInfo> item)
	{
		if (string.IsNullOrEmpty(item.Metadata.RootDiagramType))
		{
			return -1;
		}
		int num = 0;
		Type type = ((object)this).GetType();
		while ((object)type != null)
		{
			if (string.Equals(type.FullName, item.Metadata.RootDiagramType))
			{
				return num;
			}
			type = type.BaseType;
			num++;
		}
		return -1;
	}

	private void InitializeDynamicPresentationProviders()
	{
		if (PresentationProviders == null)
		{
			return;
		}
		_ = ((object)this).GetType().FullName;
		_addedPresentationProviders = new List<Lazy<IProvidePresentationResources, IProvidePresentationResourcesInfo>>();
		_unaddedPresentationProviders = new List<Lazy<IProvidePresentationResources, IProvidePresentationResourcesInfo>>();
		foreach (Lazy<IProvidePresentationResources, IProvidePresentationResourcesInfo> presentationProvider in PresentationProviders)
		{
			if (PresentationMatchDistance(presentationProvider) >= 0)
			{
				if (string.IsNullOrEmpty(presentationProvider.Metadata.PresentationTypes))
				{
					MergeResources(presentationProvider);
				}
				else
				{
					_unaddedPresentationProviders.Add(presentationProvider);
				}
			}
		}
	}

	private void AddPresentationsForTypeName(string typeName)
	{
		if (string.IsNullOrEmpty(typeName) || _unaddedPresentationProviders == null)
		{
			return;
		}
		List<Lazy<IProvidePresentationResources, IProvidePresentationResourcesInfo>> list = new List<Lazy<IProvidePresentationResources, IProvidePresentationResourcesInfo>>();
		foreach (Lazy<IProvidePresentationResources, IProvidePresentationResourcesInfo> unaddedPresentationProvider in _unaddedPresentationProviders)
		{
			if (typeName.StartsWith(unaddedPresentationProvider.Metadata.PresentationTypes, StringComparison.Ordinal))
			{
				MergeResources(unaddedPresentationProvider);
				list.Add(unaddedPresentationProvider);
			}
		}
		foreach (Lazy<IProvidePresentationResources, IProvidePresentationResourcesInfo> item in list)
		{
			_unaddedPresentationProviders.Remove(item);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Presentationfor", Justification = "TODO")]
	public void AddDynamicPresentationfor(Element modelElement)
	{
		string fullName = modelElement.GetType().FullName;
		AddPresentationsForTypeName(fullName);
		fullName = modelElement.Facade;
		AddPresentationsForTypeName(fullName);
	}

	private void MergeResources(Lazy<IProvidePresentationResources, IProvidePresentationResourcesInfo> item)
	{
		IProvidePresentationResources value = item.Value;
		ResourceDictionary resources = value.GetResources();
		if (resources != null)
		{
			int distance = PresentationMatchDistance(item);
			int num = ListHelper.FindIndex(_addedPresentationProviders, (Lazy<IProvidePresentationResources, IProvidePresentationResourcesInfo> i) => PresentationMatchDistance(i) <= distance);
			if (num == -1)
			{
				num = Enumerable.Count(_addedPresentationProviders);
			}
			_addedPresentationProviders.Insert(num, item);
			((FrameworkElement)this).Resources.MergedDictionaries.Insert(num, resources);
		}
		ResourceDictionary applicationResources = value.GetApplicationResources();
		IUserInterface userInterface = ((DependencyObject)(object)this).GetUserInterface();
		if (applicationResources != null)
		{
			userInterface?.AddApplicationResources(value);
		}
	}
}
