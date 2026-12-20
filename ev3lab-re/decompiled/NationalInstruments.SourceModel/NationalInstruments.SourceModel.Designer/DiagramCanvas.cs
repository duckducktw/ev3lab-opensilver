using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
public class DiagramCanvas : OffsetCanvas, INotifyPropertyChanged, IDesignerParent, IDesignerParentAdornerProvider, IWeakEventListener
{
	public static readonly DependencyProperty DiagramChildrenProperty = DependencyProperty.Register("DiagramChildren", typeof(IEnumerable), typeof(DiagramCanvas), new PropertyMetadata((PropertyChangedCallback)OnDiagramChildrenPropertyChanged));

	private DesignerEditControl _designerEditControl;

	private bool _didLoaded;

	private DesignerEditControl _inModificationDesigner;

	private List<Element> _pendingNewChildren;

	private List<FrameworkElement> _pendingOldChildren;

	private bool _registeredForAtomicNotifications;

	private ReparentingStyle _reparentingStyle = ReparentingStyle.Interactive;

	private RootDiagramCanvas _rootDiagramCanvas;

	private DocumentEditControl _documentEditControl;

	private HashSet<Type> _unsupportedTypes = new HashSet<Type>();

	private List<FrameworkElement> _deleteOnAnimationComplete;

	public IEnumerable DiagramChildren
	{
		get
		{
			return ((DependencyObject)this).GetValue(DiagramChildrenProperty) as IEnumerable;
		}
		set
		{
			((DependencyObject)this).SetValue(DiagramChildrenProperty, (object)value);
		}
	}

	public virtual bool FullyInitialized => true;

	public virtual bool IsRootDiagram => false;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Reparenting", Justification = "TODO")]
	public virtual bool ParticipatesInReparenting
	{
		get
		{
			return ReparentingStyle == ReparentingStyle.Interactive;
		}
		set
		{
			_reparentingStyle = (value ? ReparentingStyle.Interactive : ReparentingStyle.Programmatic);
		}
	}

	private DesignerEditControl DesignerEditControl
	{
		get
		{
			if (_designerEditControl == null)
			{
				_designerEditControl = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
			}
			return _designerEditControl;
		}
	}

	private RootDiagramCanvas RootDiagramCanvas
	{
		get
		{
			if (_rootDiagramCanvas == null)
			{
				_rootDiagramCanvas = RootDiagramCanvas.GetRootDiagramCanvas((DependencyObject)(object)this);
			}
			return _rootDiagramCanvas;
		}
	}

	private DocumentEditControl DocumentEditControl
	{
		get
		{
			if (_documentEditControl == null)
			{
				_documentEditControl = DocumentEditControl.GetDocumentEditControl((DependencyObject)(object)this);
			}
			return _documentEditControl;
		}
	}

	public virtual ReparentingStyle ReparentingStyle => _reparentingStyle;

	public bool ShowHighlightRect => ParticipatesInReparenting;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public DiagramCanvas()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected Obj, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
		EnableAutoOffset(enable: false);
		((UIElement)(object)this).SetFocusable(focusable: true);
		((DependencyObject)this).SetValue(DesignerSurfaceProperties.AllowRotationProperty, (object)false);
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
		((UIElement)this).MouseLeftButtonDown += HandleMouseDown;
		DesigntimeCanvas.AddMouseLeftButtonDown((DependencyObject)(object)this, HandleMouseDown);
		((FrameworkElement)this).DataContextChanged += HandleDataContextChanged;
		PlatformInit();
		Binding val = new Binding("Children");
		((FrameworkElement)this).SetBinding(DiagramChildrenProperty, val);
	}

	internal void NotifyModelVisualRemoving(FrameworkElement child, bool reAdd)
	{
		RootDiagramCanvas.EnqueueEventForWhenVisualTreeFrozen(() =>
		{
			((UIElement)this).RaiseEvent(new ModelVisualRemovingEventArgs((DependencyObject)(object)child, reAdd));
		});
	}

	internal void RemoveChild(FrameworkElement child, bool force, bool forReuse)
	{
		if (DesignerEditControl != null && RootDiagramCanvas != null && DesignerEditControl.SourceFile.TransactionManager.InAtomicAction && !force)
		{
			RootDiagramCanvas.AddInUserModificationRemovedElement(child);
			return;
		}
		if (DesignerEditControl == null || RootDiagramCanvas == null)
		{
			if (_pendingOldChildren == null)
			{
				_pendingOldChildren = new List<FrameworkElement>();
			}
			_pendingOldChildren.Add(child);
			return;
		}
		Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)child);
		if (!forReuse)
		{
			NotifyModelVisualRemoving(child, reAdd: false);
		}
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Remove((UIElement)(object)child);
		PropertyChangedEventManager.RemoveListener(modelForVisual, this, "Facade");
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "position", Justification = "TODO")]
	internal void ProcessMouseDown(UIPosition position)
	{
		object focusedElement = KeyboardHelpers.FocusedElement;
		DependencyObject val = (DependencyObject)((focusedElement is DependencyObject) ? focusedElement : null);
		if (val == null || !((DependencyObject)(object)this).IsAncestorOf(val))
		{
			((UIElement)(object)this).PlatformFocus();
		}
	}

	protected void DoLoaded()
	{
		if (((FrameworkElement)this).DataContext is Content { State: ContentState.Attached } content)
		{
			if (FullyInitialized && !_didLoaded)
			{
				_didLoaded = true;
				WeakEventManagerBase<ITransactionManager, BindModelElementsEventManager>.AddListener(content.TransactionManager, this);
				OnLoadedInitialize();
			}
			PerformPendingBinding();
		}
	}

	protected override AutomationPeer OnCreateAutomationPeer()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		AutomationProperties.SetName((DependencyObject)(object)this, "DiagramCanvas");
		return (AutomationPeer)new FrameworkElementAutomationPeer((FrameworkElement)(object)this);
	}

	protected virtual void OnLoadedInitialize()
	{
	}

	protected virtual void PerformPendingBinding()
	{
		bool flag = false;
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		if (designer != null && FullyInitialized)
		{
			if (_pendingOldChildren != null)
			{
				FrameworkElement[] array = _pendingOldChildren.ToArray();
				_pendingOldChildren = null;
				FrameworkElement[] array2 = array;
				foreach (FrameworkElement child in array2)
				{
					RemoveChild(child, force: false, forReuse: false);
				}
				flag = true;
			}
			if (_pendingNewChildren != null)
			{
				Element[] array3 = _pendingNewChildren.ToArray();
				_pendingNewChildren = null;
				Element[] array4 = array3;
				foreach (Element modelElement in array4)
				{
					BindModelElement(modelElement, fromBindCallback: true);
				}
				flag = true;
			}
		}
		if (flag)
		{
			((UIElement)this).InvalidateMeasure();
			((UIElement)this).InvalidateArrange();
		}
	}

	private void PlatformInit()
	{
		DragDrop.AllowDrop((DependencyObject)(object)this, value: true);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private void BindModelElement(Element modelElement, bool fromBindCallback)
	{
		if (_unsupportedTypes.Contains(modelElement.GetType()))
		{
			return;
		}
		bool flag = fromBindCallback;
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		if (designer != null && designer.SourceFile != null)
		{
			flag = flag || !designer.SourceFile.TransactionManager.IsTransactionStarted;
		}
		if (designer == null || designer.SourceFile == null || designer.SourceFile.TransactionManager == null || designer.SourceFile.TransactionManager.InAtomicAction || !FullyInitialized || !flag)
		{
			if (_pendingNewChildren == null)
			{
				_pendingNewChildren = new List<Element>();
			}
			if (!_pendingNewChildren.Contains(modelElement))
			{
				_pendingNewChildren.Add(modelElement);
			}
			return;
		}
		FrameworkElement val = null;
		Element element = null;
		if (RootDiagramCanvas != null)
		{
			RootDiagramCanvas.AddDynamicPresentationfor(modelElement);
			val = RootDiagramCanvas.GetChildFromCache(this, modelElement);
		}
		if (val == null)
		{
			val = CreateVisualForModel(modelElement);
		}
		if (val != null)
		{
			element = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)val);
		}
		if (val == null)
		{
			_unsupportedTypes.Add(modelElement.GetType());
		}
		else if (!((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Contains((UIElement)(object)val))
		{
			IElementViewModel elementViewModel = null;
			IViewElement viewElement = modelElement as IViewElement;
			IElementPresentation elementPresentation = val as IElementPresentation;
			DesignerNodeProperties.SetModelElement((DependencyObject)(object)val, modelElement);
			if (elementPresentation != null)
			{
				elementViewModel = elementPresentation.BindToElement(designer, modelElement);
			}
			else
			{
				val.DataContext = modelElement;
			}
			if (elementViewModel == null && viewElement != null)
			{
				elementViewModel = new ElementPositionViewModel(modelElement);
			}
			ElementViewModel.SetViewModel((DependencyObject)(object)val, elementViewModel);
			elementViewModel.Rebind(modelElement);
			ElementViewModel elementViewModel2 = elementViewModel as ElementViewModel;
			elementViewModel2.BindToView(val);
			DesignerNodeProperties.SetFacade((DependencyObject)(object)val, modelElement.Facade);
			int count = ((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Count;
			int num = count;
			if (modelElement.Parent != null && modelElement.Parent.Children != null)
			{
				num = modelElement.Parent.Children.IndexOf(modelElement);
				if (num < count)
				{
					for (int i = num + 1; i < modelElement.Parent.Children.Count; i++)
					{
						FrameworkElement val2 = designer.TryGetVisualForModel(modelElement.Parent.Children[i]);
						if (val2 != null && ((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Contains((UIElement)(object)val2))
						{
							num = ((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).IndexOf((UIElement)(object)val2);
							break;
						}
						if (i == count)
						{
							num = count;
							break;
						}
					}
				}
			}
			if (num < count)
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Insert(num, (UIElement)(object)val);
			}
			else
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)val);
			}
			PropertyChangedEventManager.AddListener(modelElement, this, "Facade");
			elementViewModel2?.InitializeView(val);
			elementPresentation?.InitializeElement(modelElement);
			NotifyModelVisualAdded(val, element);
		}
		else if (element != modelElement)
		{
			IElementViewModel elementViewModel3 = null;
			IElementPresentation elementPresentation2 = val as IElementPresentation;
			DesignerNodeProperties.SetModelElement((DependencyObject)(object)val, modelElement);
			if (elementPresentation2 != null)
			{
				elementViewModel3 = elementPresentation2.BindToElement(designer, modelElement);
			}
			else
			{
				val.DataContext = modelElement;
			}
			if (elementViewModel3 == null)
			{
				elementViewModel3 = ElementViewModel.GetViewModel((DependencyObject)(object)val);
			}
			elementViewModel3.Rebind(modelElement);
			elementPresentation2?.InitializeElement(modelElement);
			NotifyModelVisualAdded(val, element);
		}
	}

	private FrameworkElement CreateVisualForModel(Element modelElement)
	{
		FrameworkElement result = null;
		DataTemplate val = null;
		if (!string.IsNullOrEmpty(modelElement.Facade))
		{
			try
			{
				object obj = ((FrameworkElement)(object)this).TryFindResource(modelElement.Facade);
				val = (DataTemplate)((obj is DataTemplate) ? obj : null);
			}
			catch (XamlParseException)
			{
				val = null;
			}
		}
		if (val == null)
		{
			Type type = modelElement.GetType();
			while (val == null && (object)type != null)
			{
				try
				{
					object obj2 = ((FrameworkElement)(object)this).TryFindResource(type.ToString());
					val = (DataTemplate)((obj2 is DataTemplate) ? obj2 : null);
				}
				catch (XamlParseException)
				{
					val = null;
				}
				type = type.BaseType;
			}
		}
		if (val != null)
		{
			DependencyObject val2 = val.LoadContent();
			result = (FrameworkElement)(object)((val2 is FrameworkElement) ? val2 : null);
		}
		return result;
	}

	private void DiagramChildrenPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue != null)
		{
			UIElement[] array = new UIElement[((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Count];
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).CopyTo(array, 0);
			UIElement[] array2 = array;
			foreach (UIElement val in array2)
			{
				RemoveChild((FrameworkElement)(object)((val is FrameworkElement) ? val : null), force: false, forReuse: false);
			}
			WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.RemoveListener((INotifyCollectionChanged)e.OldValue, this);
		}
		if (_pendingNewChildren != null)
		{
			_pendingNewChildren = null;
		}
		if (e.NewValue == null)
		{
			return;
		}
		WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener((INotifyCollectionChanged)e.NewValue, this);
		foreach (Element item in DiagramChildren.OfType<Element>())
		{
			BindModelElement(item, fromBindCallback: false);
		}
	}

	private void HandleBindModelElements(object sender, EventArgs e)
	{
		PerformPendingBinding();
	}

	private void HandleDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (((FrameworkElement)this).DataContext is Diagram)
		{
			DesignerNodeProperties.SetModelElement((DependencyObject)(object)this, e.NewValue as Element);
			((UIElement)this).RaiseEvent(new ModelVisualAddedEventArgs((DependencyObject)(object)this, e.OldValue as Element));
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void HandleDiagramChildrenChanged(object o, NotifyCollectionChangedEventArgs e)
	{
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected Obj, but got Unknown
		_ = DesignerEditControl;
		if (e.NewItems != null && e.Action.Equals(NotifyCollectionChangedAction.Add))
		{
			foreach (Element newItem in e.NewItems)
			{
				BindModelElement(newItem, fromBindCallback: false);
			}
			return;
		}
		if (!e.Action.Equals(NotifyCollectionChangedAction.Remove) || e.OldItems == null)
		{
			return;
		}
		foreach (Element oldItem in e.OldItems)
		{
			if (_pendingNewChildren != null && _pendingNewChildren.Contains(oldItem))
			{
				_pendingNewChildren.Remove(oldItem);
				continue;
			}
			FrameworkElement val = null;
			DesignerEditControl designerEditControl = DesignerEditControl;
			if (designerEditControl != null)
			{
				val = designerEditControl.TryGetVisualForModel(oldItem);
			}
			if (val == null)
			{
				foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
				{
					if (DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)((item is FrameworkElement) ? item : null)) == oldItem)
					{
						val = (FrameworkElement)item;
						break;
					}
				}
			}
			if (val != null)
			{
				RemoveChild(val, force: false, forReuse: false);
				break;
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void HandleElementPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		Element element = sender as Element;
		if (!(e.PropertyName == "Facade"))
		{
			return;
		}
		DesignerEditControl designerEditControl = DesignerEditControl;
		if (designerEditControl == null)
		{
			return;
		}
		FrameworkElement val = designerEditControl.TryGetVisualForModel(sender as Element);
		if (val == null)
		{
			return;
		}
		SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)designerEditControl);
		bool flag = false;
		if (selectionTool != null)
		{
			flag = selectionTool.IsItemSelected((DependencyObject)(object)val);
		}
		RemoveChild(val, force: true, forReuse: false);
		BindModelElement(sender as Element, fromBindCallback: false);
		if (selectionTool != null && flag)
		{
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				selectionTool.SelectItem(element, deselectOthers: false);
			}));
		}
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		DoLoaded();
		if (_inModificationDesigner == null)
		{
			_inModificationDesigner = DesignerEditControl;
		}
		if (_inModificationDesigner != null && !_registeredForAtomicNotifications)
		{
			_registeredForAtomicNotifications = true;
			WeakEventManagerBase<ITransactionManager, AtomicActionCompleteEventManager>.AddListener(_inModificationDesigner.SourceFile.TransactionManager, this);
		}
		if (((FrameworkElement)this).DataContext is Diagram)
		{
			DesignerNodeProperties.SetModelElement((DependencyObject)(object)this, ((FrameworkElement)this).DataContext as Element);
			((UIElement)this).RaiseEvent(new ModelVisualAddedEventArgs((DependencyObject)(object)this, null));
		}
	}

	private void HandleMouseDown(object sender, MouseButtonEventArgs e)
	{
		ProcessMouseDown(new UIPosition((FrameworkElement)(object)this, (MouseEventArgs)(object)e));
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		if (_inModificationDesigner != null && DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)this) is Diagram)
		{
			((UIElement)(object)_inModificationDesigner).RaiseEvent(new ModelVisualRemovingEventArgs((DependencyObject)(object)this, reAdd: false));
		}
	}

	protected virtual void HandleUserModificationComplete(object sender, AtomicActionCompleteEventArgs e)
	{
		if (RootDiagramCanvas != null)
		{
			RootDiagramCanvas.StartHandleUserModificationComplete();
		}
		if (e.Pass < 1)
		{
			e.NeedsAnotherPass = true;
		}
		if (e.Pass == 0)
		{
			if (_pendingNewChildren != null)
			{
				Element[] items = _pendingNewChildren.ToArray();
				_pendingNewChildren = null;
				items.ForEach((Element child) =>
				{
					BindModelElement(child, fromBindCallback: true);
				});
			}
		}
		else if (e.Pass == 1 && RootDiagramCanvas != null)
		{
			ITransactionManager transactionManager = (ITransactionManager)sender;
			IEnumerable<FrameworkElement> unreclaimedVisuals = RootDiagramCanvas.GetUnreclaimedVisuals((FrameworkElement)(object)this);
			bool flag = transactionManager.ActiveCompositeTransaction != null && transactionManager.ActiveCompositeTransaction.GetTag("DeleteSelection") != null;
			bool flag2 = false;
			if (flag && DocumentEditControl != null && DocumentEditControl.ShouldAnimatePropertyChange(null, "DeleteSelection"))
			{
				bool multiDelete = unreclaimedVisuals.Count() > 1;
				foreach (FrameworkElement item in unreclaimedVisuals)
				{
					IElementViewModel viewModel = ElementViewModel.GetViewModel((DependencyObject)(object)item);
					if (viewModel != null)
					{
						flag2 |= viewModel.AnimateDelete(multiDelete);
					}
				}
				DesignerEditControl.AtomicAnimationComplete += HandleAtomicAnimationComplete;
				_deleteOnAnimationComplete = unreclaimedVisuals.ToList();
			}
			if (!flag2)
			{
				unreclaimedVisuals.ForEach((FrameworkElement visual) =>
				{
					RemoveChild(visual, force: true, forReuse: false);
				});
			}
		}
		if (RootDiagramCanvas != null)
		{
			RootDiagramCanvas.EndHandleUserModificationComplete();
		}
	}

	private void HandleAtomicAnimationComplete(object sender, EventArgs e)
	{
		DesignerEditControl.AtomicAnimationComplete -= HandleAtomicAnimationComplete;
		if (_deleteOnAnimationComplete != null)
		{
			_deleteOnAnimationComplete.ForEach((FrameworkElement visual) =>
			{
				RemoveChild(visual, force: true, forReuse: false);
			});
			_deleteOnAnimationComplete = null;
		}
	}

	private void NotifyModelVisualAdded(FrameworkElement element, Element reboundFrom)
	{
		RootDiagramCanvas.EnqueueEventForWhenVisualTreeFrozen(() =>
		{
			((UIElement)this).RaiseEvent(new ModelVisualAddedEventArgs((DependencyObject)(object)element, reboundFrom));
		});
	}

	private static void OnDiagramChildrenPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		DiagramCanvas diagramCanvas = (DiagramCanvas)(object)d;
		diagramCanvas.DiagramChildrenPropertyChanged(e);
	}

	public virtual bool CanAddChildren(IEnumerable<ReparentingInformation> infos)
	{
		return true;
	}

	public virtual bool CanRemoveChildren(IEnumerable<ReparentingInformation> infos)
	{
		return true;
	}

	public virtual void AddChildren(IEnumerable<ReparentingInformation> infos)
	{
		if (DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)this) is Diagram panel)
		{
			DesignerSurfaceProperties.ParentInfosToElement(infos, panel);
		}
	}

	public virtual void RemoveChildren(IEnumerable<ReparentingInformation> infos)
	{
	}

	public virtual void UpdatePositions(IEnumerable<ReparentingInformation> infos)
	{
		DesignerSurfaceProperties.MoveElementsOnPanel(infos);
	}

	public virtual void FinishPlacement(IEnumerable<ReparentingInformation> infos)
	{
	}

	public IEnumerable<Adorner> GetBoundsChangeAdorners(IEnumerable<ReparentingInformation> infos)
	{
		return null;
	}

	public IEnumerable<Adorner> GetDragOverAdorners(IEnumerable<ReparentingInformation> infos)
	{
		return null;
	}

	protected void Notify(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			HandleElementPropertyChanged(sender, (PropertyChangedEventArgs)e);
			return true;
		}
		if ((object)managerType == typeof(BindModelElementsEventManager))
		{
			HandleBindModelElements(sender, e);
			return true;
		}
		if ((object)managerType == typeof(CollectionChangedEventManager))
		{
			HandleDiagramChildrenChanged(sender, (NotifyCollectionChangedEventArgs)e);
			return true;
		}
		if ((object)managerType == typeof(AtomicActionCompleteEventManager))
		{
			if (e is AtomicActionCompleteEventArgs e2)
			{
				HandleUserModificationComplete(sender, e2);
			}
			return true;
		}
		return false;
	}

	static DiagramCanvas()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
