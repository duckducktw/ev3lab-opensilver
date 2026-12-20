using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.SourceModel.Designer;

public class PlacementHelper : IAsyncTransactionCreator
{
	public const string InitialPlacementMoveTransactionString = "Initial placement move transaction";

	public const string PasteTagKey = "Paste";

	private const double InternalPadding = 28.0;

	private bool _adornersHidden;

	private bool _correctlyPlaced;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private Rect _dragSizingDefaultSize;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private Element _dragSizingElement;

	private bool _dragSizingOverDelta;

	private Panel _dragSizingPanel;

	private UIPosition _dragSizingStartPosition;

	private ObservableCollection<Element> _elements;

	private MovementHelper _moveHelper;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private static PropertyIdentifier _placementHelperIdentifier = new PropertyIdentifier("PlacementHelper", typeof(DesignerNodeProperties));

	private List<Element> _placementReleaseElements;

	private ITransactionManager _transactionManager;

	public IEnumerable<FrameworkElement> CurrentVisualElements
	{
		get
		{
			List<FrameworkElement> list = new List<FrameworkElement>();
			foreach (Element element in _elements)
			{
				list.Add(Designer.TryGetVisualForModel(element));
			}
			return list;
		}
	}

	public IEnumerable<Element> Elements => _elements;

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[ImportMany]
	public IEnumerable<Lazy<IPlacementHelperTool, IPlacementHelperToolMetadata>> PlacementHelperTools { get; set; }

	internal bool CorrectlyPlaced => _correctlyPlaced;

	internal Action CustomMovementAction { get; set; }

	internal ICompletedTransaction LastCompletedTransaction { get; set; }

	private DesignerEditControl Designer => DesignerEditControl.GetDesigner((DependencyObject)(object)Tool);

	private bool ForcePlacementFailure { get; set; }

	private ICompletedTransaction LastNestedReparentTransaction { get; set; }

	private ICompletedTransaction LastNestedTransaction { get; set; }

	private MovementHelper MovementHelper
	{
		get
		{
			if (_moveHelper == null)
			{
				_moveHelper = new MovementHelper(Designer);
			}
			return _moveHelper;
		}
	}

	private bool Placed { get; set; }

	private List<Adorner> PlacementAdorners { get; set; }

	private Dictionary<Element, ReparentingInformation> ReparentingInformation { get; set; }

	private PlacementTool Tool { get; set; }

	private bool InX3VIDocument
	{
		get
		{
			Element element = Elements.FirstOrDefault();
			if (element != null && element.File != null && element.File.MainDefinition != null)
			{
				return element.File.MainDefinition.OverridingModelDefinitionType == "X3VIDocument";
			}
			return false;
		}
	}

	public static string TransactionPaletteDropKey => "_PaletteDrop";

	public ITransactionManager TransactionManager
	{
		get
		{
			if (_transactionManager == null)
			{
				_transactionManager = Tool.DesignerEditControl.SourceFile.TransactionManager;
			}
			return _transactionManager;
		}
	}

	public PlacementHelper(PlacementTool tool)
	{
		Tool = tool;
		_elements = new ObservableCollection<Element>();
		ReparentingInformation = new Dictionary<Element, ReparentingInformation>();
		PlacementAdorners = new List<Adorner>();
	}

	public bool AddParsedElementsToDiagram(IEnumerable<Element> elements, UIPosition position)
	{
		try
		{
			VisitElementsForPlacement(position, elements);
		}
		catch (InvalidOperationException)
		{
			_correctlyPlaced = false;
		}
		if (!_correctlyPlaced && TransactionManager.ActiveTransactionOwner == this)
		{
			TransactionManager.EndAsyncTransaction(this, cancel: true);
		}
		if (_correctlyPlaced)
		{
			return Elements.Any();
		}
		return false;
	}

	public void BeginPlacement(UIPosition startPosition)
	{
		DoMoveElementsTransaction(startPosition);
		HideAllAdorners();
	}

	public void BeginPlacement(IEnumerable<string> elementValues, UIPosition startPosition)
	{
		CreateNodesFromItemStrings(elementValues);
		BeginPlacement(elementValues, startPosition);
	}

	public void BeginPlacement(Element element, UIPosition startPosition)
	{
		BeginPlacement(new Element[1] { element }, startPosition);
	}

	public void BeginPlacement(IList<Element> elements, UIPosition startPosition)
	{
		if (_elements.Any())
		{
			BeginPlacement(startPosition);
		}
		else if (elements.Any() && AddParsedElementsToDiagram(elements, startPosition))
		{
			BeginPlacement(startPosition);
		}
	}

	public void CancelPlacement()
	{
		MovementHelper.FinishMovement(new UIPosition());
		FinalizePlacementTransaction();
		ClearVariables();
	}

	public void EndPlacement(UIPosition movePosition)
	{
		if (_correctlyPlaced && movePosition != null)
		{
			MovePlacement(movePosition);
			FinishPlacement(movePosition);
		}
		FinalizePlacementTransaction();
		ClearVariables();
		ReShowAdorners();
	}

	public void EndSizePlacement(UIPosition movePosition)
	{
		using (Designer.SourceFile.TransactionManager.BeginAtomicAction())
		{
			SizePlacementMove(movePosition);
			FinishSizingPlacement(movePosition);
		}
		FinalizePlacementTransaction();
		ClearVariables();
	}

	public void FinishPlacement()
	{
		Placed = true;
		_correctlyPlaced = true;
		EndPlacement(null);
	}

	public void MovePlacement(UIPosition position)
	{
		if (Tool.PlacementState == PlacementToolState.None)
		{
			return;
		}
		using (Designer.SourceFile.TransactionManager.BeginAtomicAction())
		{
			RevertLastNestedTransaction();
			using IActiveTransaction activeTransaction = Tool.DesignerEditControl.SourceFile.TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.NonUser);
			using (IActiveTransaction activeTransaction2 = Tool.DesignerEditControl.SourceFile.TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.NonUser))
			{
				if (activeTransaction2.GetTag("X3DoUnsnapSnap") != null)
				{
					Tool.DesignerEditControl.SourceFile.TransactionManager.SetActiveTransactionContainedItems(ContainedItemCategory.NestedTransactions);
				}
				MovementHelper.MoveElements(position, CustomMovementAction);
				activeTransaction2.Commit();
			}
			if (Elements.FirstOrDefault() is Structure && !InX3VIDocument)
			{
				using IActiveTransaction activeTransaction3 = Tool.DesignerEditControl.SourceFile.TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.NonUser);
				ReparentElementsToStructure(position);
				LastNestedReparentTransaction = activeTransaction3.Commit();
			}
			LastNestedTransaction = activeTransaction.Commit();
		}
	}

	public bool ShouldSizePlace()
	{
		if (Elements.Count() != 1 && (_placementReleaseElements == null || _placementReleaseElements.Count != 1))
		{
			return false;
		}
		Element element = Elements.First();
		if (element.Parent == null)
		{
			return false;
		}
		if (InX3VIDocument)
		{
			return false;
		}
		if (element is IViewElement viewElement)
		{
			return viewElement.Resizable;
		}
		FrameworkElement val = Designer.TryGetVisualForModel(element);
		if (val == null)
		{
			return false;
		}
		return DesignerNodeHelpers.GetResizable((DependencyObject)(object)val);
	}

	public void SizePlacementMove(UIPosition movePosition)
	{
		if (UserStartedDrag(movePosition))
		{
			ProcessSizePlacementMove(movePosition);
		}
	}

	internal void ProcessSizePlacementMove(UIPosition movePosition)
	{
		using (Designer.SourceFile.TransactionManager.BeginAtomicAction())
		{
			LastNestedTransaction = SizingRevertRecommitHelper.RevertRecommitAction(Designer.SourceFile.TransactionManager, movePosition, "placement tool moving", (object data, Point delta, IActiveTransaction transaction) =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				UIPosition uIPosition = ((UIPosition)data).AddOffset(delta);
				if (transaction.GetTag(CoreBatchRule.PlacementResizeTransactionTag) == null)
				{
					transaction.AddTag(new BasicTag(CoreBatchRule.PlacementResizeTransactionTag));
				}
				MovementHelper.SizeElements(uIPosition, allowFlipping: true);
				if (Elements.First() is Structure)
				{
					ReparentElementsToStructure(uIPosition);
				}
				return true;
			}, () =>
			{
				ICompletedTransaction lastNestedTransaction = LastNestedTransaction;
				RevertLastNestedTransaction();
				return lastNestedTransaction;
			});
		}
	}

	public ResizeDirection StartSizePlacement(UIPosition startPosition)
	{
		CreatePlacementResizeAdorners(startPosition);
		foreach (Adorner placementAdorner in PlacementAdorners)
		{
			if (placementAdorner is ISoftSelectionAdorder softSelectionAdorder)
			{
				softSelectionAdorder.UpdateToHardSelection();
			}
		}
		ResizeDirection result = SetupDragResizePlacement(startPosition);
		LastNestedTransaction = LastNestedReparentTransaction;
		return result;
	}

	internal void AddModelElementToDiagram(Element element, UIPosition offset)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		ITransactionManager transactionManager = Designer.SourceFile.TransactionManager;
		Panel visualElement = (Panel)Tool.RootPanel;
		if (offset != null)
		{
			visualElement = DesignerNodeHelpers.PanelFromPosition((DependencyObject)(object)Tool.RootPanel, offset, null);
		}
		Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)visualElement);
		if (element.Parent == null && !modelForVisual.Children.Contains(element))
		{
			using IActiveTransaction activeTransaction = transactionManager.BeginTransaction(string.Empty, TransactionPurpose.NonUser);
			modelForVisual.Children.Add(element);
			activeTransaction.Commit();
		}
		Element modelForVisual2 = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(Panel)Tool.RootPanel);
		if (modelForVisual2.IsAncestorOf(element))
		{
			_elements.Add(element);
		}
	}

	internal void ClearVariables()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		_elements.Clear();
		if (_placementReleaseElements != null)
		{
			_placementReleaseElements = null;
		}
		ReparentingInformation.Clear();
		Placed = false;
		_correctlyPlaced = false;
		_dragSizingOverDelta = false;
		CustomMovementAction = null;
		ReShowAdorners();
		foreach (Adorner placementAdorner in PlacementAdorners)
		{
			AdornerManager.GetAdornerManager((DependencyObject)(object)Tool).RemoveAdorner(this, (FrameworkElement)placementAdorner.AdornedElement, placementAdorner);
		}
		PlacementAdorners.Clear();
	}

	internal IEnumerable<Element> CreateNodesFromItemStrings(IEnumerable<string> newItems)
	{
		ICompositionHost host = ((DependencyObject)(object)Tool).GetHost();
		if (host == null)
		{
			throw new InvalidOperationException("Cannot execute without Host and could not get from Tool.");
		}
		List<Element> list = new List<Element>();
		foreach (string newItem in newItems)
		{
			using MemoryStream o = new MemoryStream(Encoding.UTF8.GetBytes(newItem));
			try
			{
				SourceFileParser sourceFileParser = host.CompositionContainer.CreateInstance<SourceFileParser>();
				sourceFileParser.Initialize(o);
				MergeScript item = sourceFileParser.ParseMergeScript();
				list.Add(item);
			}
			catch (InvalidOperationException)
			{
			}
		}
		return list;
	}

	internal ResizeDirection DetermineInitialResizeCursorDirection()
	{
		if (!ShouldSizePlace())
		{
			return ResizeDirection.None;
		}
		ResizeDirection result = ResizeDirection.All;
		IResizableItem nonInheritedInterface = DesignerNodeHelpers.GetNonInheritedInterface<IResizableItem>((DependencyObject)(object)ReparentingInformation.Values.First().VisualObject);
		if (nonInheritedInterface != null)
		{
			result = ((nonInheritedInterface.PlacementResizeImportance == PlacementResizeImportance.HighImportance) ? nonInheritedInterface.ResizeDirections : ResizeDirection.None);
		}
		return result;
	}

	internal IPlacementHelperTool FindHelperTool(IEnumerable<Element> elements)
	{
		List<IPlacementHelperTool> list = elements.OfType<IPlacementHelperTool>().ToList();
		foreach (XamlElement item in elements.OfType<XamlElement>())
		{
			FrameworkElement val = Designer.TryGetVisualForModel(item);
			IPlacementHelperTool placementHelperTool = val as IPlacementHelperTool;
			UIElementModel uIElementModel = item as UIElementModel;
			if (placementHelperTool != null)
			{
				list.Add(placementHelperTool);
			}
			else
			{
				if (uIElementModel == null)
				{
					continue;
				}
				string helperKey = uIElementModel.GetValueProperty(new PropertyIdentifier("PlacementHelper", typeof(DesignerNodeProperties))) as string;
				if (!string.IsNullOrEmpty(helperKey))
				{
					Lazy<IPlacementHelperTool, IPlacementHelperToolMetadata> lazy = PlacementHelperTools.FirstOrDefault((Lazy<IPlacementHelperTool, IPlacementHelperToolMetadata> lazy2) => lazy2.Metadata.Key == helperKey);
					if (lazy != null)
					{
						lazy.Value.Initialize(item);
						list.Add(lazy.Value);
					}
				}
			}
		}
		return list.SingleOrDefault();
	}

	internal void MergeScriptWithDiagram(MergeScript mergeScript, UIPosition position)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected Obj, but got Unknown
		FrameworkElement val = SearchForMergeTargets((FrameworkElement)(object)Tool, position);
		if (val == null)
		{
			return;
		}
		IMergeTarget mergeTarget = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)val).GetSelfAndAncestors().OfType<IMergeTarget>()
			.FirstOrDefault();
		if (mergeTarget == null)
		{
			return;
		}
		ITransactionManager transactionManager = Designer.SourceFile.TransactionManager;
		if (transactionManager == null)
		{
			return;
		}
		MergeResult mergeResult = null;
		using (IActiveTransaction activeTransaction = transactionManager.BeginTransaction("Merge transaction", TransactionPurpose.NonUser))
		{
			if (!Tool.IsCopyPaste)
			{
				activeTransaction.AddTag(new BasicTag(TransactionPaletteDropKey));
			}
			MergeScriptResolver mergeScriptResolver = new MergeScriptResolver(mergeScript, Designer.SourceFile.Host);
			mergeResult = mergeScriptResolver.Merge(mergeTarget as Element);
			if (activeTransaction.Commit().Status == TransactionResultStatus.FatalError)
			{
				throw new InvalidOperationException("model type does not support element type");
			}
		}
		Element rootPanelModel = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(Panel)Tool.RootPanel);
		_elements.AddRange(mergeResult.ElementsAdded.Where((Element el) => rootPanelModel.IsAncestorOf(el)));
	}

	internal void PasteMergeScript(MergeScript mergeScript, UIPosition position)
	{
		ITransactionManager transactionManager = Designer.SourceFile.TransactionManager;
		using IActiveTransaction activeTransaction = transactionManager.BeginTransaction("Paste merge script", TransactionPurpose.User);
		activeTransaction.AddTag(new BasicTag("Paste"));
		BeginPlacement(mergeScript, position);
		bool correctlyPlaced = CorrectlyPlaced;
		EndPlacement(position);
		if (correctlyPlaced)
		{
			activeTransaction.Commit();
		}
		else
		{
			activeTransaction.Cancel();
		}
	}

	private static void AdjustToTopLeft(IEnumerable<Element> elements, Point topLeftOffset, bool onlyIfAtZero)
	{
		PropertyIdentifier propIdent = new PropertyIdentifier("LeftPlacementOffset", typeof(DesignerNodeProperties));
		PropertyIdentifier propIdent2 = new PropertyIdentifier("TopPlacementOffset", typeof(DesignerNodeProperties));
		foreach (IViewElement item in elements.OfType<IViewElement>())
		{
			if (!onlyIfAtZero || item.Left == 0.0 || item.Top == 0.0)
			{
				double num = 0.0;
				double num2 = 0.0;
				if (item is XamlElement xamlElement)
				{
					num = (double)xamlElement.GetValueProperty(propIdent);
					num2 = (double)xamlElement.GetValueProperty(propIdent2);
					xamlElement.ClearValueProperty(propIdent);
					xamlElement.ClearValueProperty(propIdent2);
				}
				item.Left = item.Left + topLeftOffset.X + num;
				item.Top = item.Top + topLeftOffset.Y + num2;
			}
		}
	}

	private void CreatePlacementResizeAdorners(UIPosition position)
	{
		if (!ShouldSizePlace())
		{
			return;
		}
		FrameworkElement presentationElement = GetPresentationElement(GetDragOverPanel(position), _elements.First());
		if (presentationElement != null)
		{
			Adorner adorner = null;
			IResizableItem nonInheritedInterface = DesignerNodeHelpers.GetNonInheritedInterface<IResizableItem>((DependencyObject)(object)presentationElement);
			if (nonInheritedInterface == null || nonInheritedInterface.ResizeDirections == ResizeDirection.All)
			{
				adorner = new ResizeAdorner((UIElement)(object)presentationElement, softSelect: false, ResizeDirection.BottomRight);
			}
			else if (nonInheritedInterface != null)
			{
				adorner = new ResizeAdorner((UIElement)(object)presentationElement, softSelect: false, ResizeDirection.Bottom);
			}
			((UIElement)adorner).IsHitTestVisible = false;
			PlacementAdorners.Add(adorner);
			AdornerManager.GetAdornerManager((DependencyObject)(object)Tool).AddActiveAdorner(this, presentationElement, adorner);
		}
	}

	private void DoMoveElementsTransaction(UIPosition position)
	{
		MovementHelper.InitializeMovement(position, ReparentingInformation.Values, !Tool.IsCopyPaste && !Tool.ManualPlacement);
		IActiveTransaction activeTransaction = DesignerEditControl.GetDesigner((DependencyObject)(object)Tool).SourceFile.TransactionManager.BeginTransaction("Initial placement move transaction", TransactionPurpose.NonUser);
		MovementHelper.MoveElements(position);
		activeTransaction.Commit();
	}

	private void EndPlacementTransaction(bool forcePlacementFailure)
	{
		if (TransactionManager == null || TransactionManager.ActiveTransactionOwner != this)
		{
			return;
		}
		if (forcePlacementFailure || ForcePlacementFailure)
		{
			if (TransactionManager.ActiveTransactionOwner == this)
			{
				TransactionManager.EndAsyncTransaction(this, cancel: true);
			}
		}
		else if (TransactionManager.ActiveTransactionOwner == this)
		{
			LastCompletedTransaction = TransactionManager.EndAsyncTransaction(this, cancel: false);
		}
	}

	private void FinalizePlacementTransaction()
	{
		EndPlacementTransaction(!Placed);
		IEnumerable<Element> enumerable = _placementReleaseElements;
		if (enumerable == null)
		{
			enumerable = Elements;
		}
		FireToolReleaseIfAppropriate(enumerable);
		ForcePlacementFailure = false;
		LastNestedTransaction = null;
		LastNestedReparentTransaction = null;
	}

	private static Point FindTopLeftOffset(IEnumerable<Element> elements)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		Point result = default;
		if (elements.Where((Element element) => element is IViewElement).OrderBy((Element element) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			Rect bounds = ((IViewElement)element).Bounds;
			return bounds.Left;
		}).FirstOrDefault() is IViewElement viewElement)
		{
			result = new Point(result.X - viewElement.Left, result.Y - viewElement.Top);
		}
		return result;
	}

	private void FinishPlacement(UIPosition movePosition)
	{
		FrameworkElement visual = ReparentingInformation[Elements.First()].NewDesignerParent.Visual;
		PlacementToolPlacing(Tool, visual, Elements, movePosition);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "movePosition", Justification = "TODO")]
	private void FinishSizingPlacement(UIPosition movePosition)
	{
		using IActiveTransaction activeTransaction = Designer.SourceFile.TransactionManager.BeginTransaction("placement tool moving", TransactionPurpose.NonUser);
		Placed = true;
		FinishPlacement(_dragSizingStartPosition);
		activeTransaction.Commit();
	}

	private void FireToolReleaseIfAppropriate(IEnumerable<Element> modelElementsToPlace)
	{
		if (modelElementsToPlace.Any() && Placed)
		{
			UIElement[] elements = (from info in ReparentingInformation.Values
				where modelElementsToPlace.Contains(info.Element)
				select (UIElement)(object)info.VisualObject).ToArray();
			Tool.FirePlacementToolRelease(PlacementStatus.Placed, elements);
		}
	}

	private Panel GetDragOverPanel(UIPosition position)
	{
		Panel val = null;
		if (position != null)
		{
			val = DesignerNodeHelpers.PanelFromPosition((DependencyObject)(object)Tool.RootPanel, position, null);
		}
		if (val == null)
		{
			FrameworkElement rootPanel = Tool.RootPanel;
			val = (Panel)(object)((rootPanel is Panel) ? rootPanel : null);
		}
		return val;
	}

	private bool UserStartedDrag(UIPosition movePosition)
	{
		if (!_dragSizingOverDelta)
		{
			_dragSizingOverDelta = PlatformSupport.UserStartedDrag(movePosition);
		}
		return _dragSizingOverDelta;
	}

	private FrameworkElement GetPresentationElement(Panel panel, Element element)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		ReparentingInformation value = null;
		ReparentingInformation.TryGetValue(element, out value);
		if (value != null && value.VisualObject != null)
		{
			return value.VisualObject;
		}
		FrameworkElement val = Designer.TryGetVisualForModel(element);
		if (val != null)
		{
			return val;
		}
		FrameworkElement rootElement = DesignerNodeHelpers.GetRootElement((DependencyObject)(object)panel);
		panel = (Panel)(object)((rootElement is Panel) ? rootElement : null);
		if (panel != null)
		{
			foreach (FrameworkElement item in (PresentationFrameworkCollection<UIElement>)(object)panel.Children)
			{
				FrameworkElement val2 = item;
				if (DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)val2) == element)
				{
					return val2;
				}
			}
		}
		return null;
	}

	private void HideAllAdorners()
	{
		if (!_adornersHidden)
		{
			AdornerManager adornerManager = AdornerManager.GetAdornerManager((DependencyObject)(object)Tool);
			adornerManager.HideAllAdorners(Tool, null);
			_adornersHidden = true;
		}
	}

	private static void MoveToNonOverlappingPosition(IEnumerable<Element> newElements, IEnumerable<Element> currentElements)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (currentElements.Any())
		{
			double num = 28.0;
			if (currentElements.Where((Element element) => element is IViewElement).OrderByDescending((Element element) =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				Rect bounds2 = ((IViewElement)element).Bounds;
				return bounds2.Right;
			}).FirstOrDefault() is IViewElement viewElement)
			{
				double num2 = num;
				Rect bounds = viewElement.Bounds;
				num = num2 + bounds.Right;
			}
			AdjustToTopLeft(newElements, new Point(num, 0.0), onlyIfAtZero: false);
		}
	}

	private static void OffsetToOrigin(IEnumerable<Element> elements)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Point topLeftOffset = FindTopLeftOffset(elements);
		AdjustToTopLeft(elements, topLeftOffset, onlyIfAtZero: false);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "Tool", Justification = "TODO")]
	private void PlacementToolPlacing(PlacementTool Tool, FrameworkElement target, IEnumerable<Element> elements, UIPosition pos)
	{
		if (elements.Any())
		{
			Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)target);
			if (modelForVisual != null)
			{
				DesignerParentInfo designerParent = DesignerNodeHelpers.GetDesignerParent(target, interactive: true);
				if (designerParent == null)
				{
					throw new InvalidOperationException();
				}
				ForcePlacementFailure = MovementHelper.LastMovementFailed;
				MovementHelper.FinishMovement(pos);
			}
		}
		else
		{
			ForcePlacementFailure = MovementHelper.LastMovementFailed;
			MovementHelper.FinishMovement(pos);
		}
		Placed = true;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "movePosition", Justification = "TODO")]
	private void ReparentElementsToStructure(UIPosition movePosition)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		ReparentingInformation reparentingInformation = ReparentingInformation.Values.First();
		DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)reparentingInformation.VisualObject);
		Element element = reparentingInformation.Element;
		List<ReparentingInformation> list = new List<ReparentingInformation>();
		IViewStructure viewStructure = (IViewStructure)element;
		if (viewStructure == null)
		{
			return;
		}
		MovementHelper movementHelper = new MovementHelper(Tool.DesignerEditControl);
		Element parent = element.Parent;
		foreach (Element child in parent.Children)
		{
			if (child is IViewElement { Reparentable: not false } viewElement && child != viewStructure && viewStructure.Bounds.Contains(viewElement.Bounds))
			{
				list.Add(new ReparentingInformation(child, movementHelper));
			}
		}
		Diagram primaryNestedDiagram = viewStructure.PrimaryNestedDiagram;
		if (primaryNestedDiagram != null)
		{
			IDesignerParent nonInheritedDesignerParent = DesignerNodeHelpers.GetNonInheritedDesignerParent((DependencyObject)(object)Tool.DesignerEditControl.TryGetVisualForModel(primaryNestedDiagram));
			if (nonInheritedDesignerParent != null)
			{
				movementHelper.ChangeParents(list, nonInheritedDesignerParent);
			}
		}
	}

	private void ReShowAdorners()
	{
		if (_adornersHidden)
		{
			AdornerManager adornerManager = AdornerManager.GetAdornerManager((DependencyObject)(object)Tool);
			adornerManager.RestoreHiddenAdorners(Tool);
			_adornersHidden = false;
		}
	}

	private void RevertLastNestedTransaction()
	{
		if (LastNestedTransaction != null)
		{
			LastNestedTransaction.RevertCommittedNestedTransaction();
			LastNestedTransaction = null;
			LastNestedReparentTransaction = null;
		}
	}

	private static FrameworkElement SearchForMergeTargets(FrameworkElement reference, UIPosition position)
	{
		DependencyObject frameworkElementAtPosition = (DependencyObject)(object)DesignerNodeHelpers.GetFrameworkElementAtPosition((UIElement)(object)reference, position, null);
		DependencyObject val = frameworkElementAtPosition;
		FrameworkElement val2 = null;
		while (val != null)
		{
			val2 = (FrameworkElement)(object)((val is FrameworkElement) ? val : null);
			Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)val2);
			IDesignerParent nonInheritedDesignerParent = DesignerNodeHelpers.GetNonInheritedDesignerParent((DependencyObject)(object)val2);
			if (val2 != null && nonInheritedDesignerParent != null && modelForVisual != null && modelForVisual.GetSelfAndAncestors().OfType<IMergeTarget>().Any())
			{
				return val2;
			}
			val = VisualTreeWalker.GetParent(val);
		}
		return null;
	}

	private ResizeDirection SetupDragResizePlacement(UIPosition startPosition)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		ReparentingInformation reparentingInformation = ReparentingInformation.Values.First();
		_dragSizingPanel = DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)reparentingInformation.VisualObject);
		_dragSizingElement = reparentingInformation.Element;
		IViewElement viewElement = reparentingInformation.Element as IViewElement;
		_dragSizingDefaultSize = viewElement.Bounds;
		List<FrameworkElement> list = new List<FrameworkElement>();
		list.Add(reparentingInformation.VisualObject);
		_dragSizingStartPosition = startPosition;
		((UIElement)reparentingInformation.VisualObject).UpdateLayout();
		Point position = startPosition.GetPosition((UIElement)(object)_dragSizingPanel);
		double x = position.X;
		double actualWidth = reparentingInformation.VisualObject.ActualWidth;
		Point resizeOffset = MovementHelper.ResizeOffset;
		position.X = x + (actualWidth + resizeOffset.X);
		double y = position.Y;
		double actualHeight = reparentingInformation.VisualObject.ActualHeight;
		Point resizeOffset2 = MovementHelper.ResizeOffset;
		position.Y = y + (actualHeight + resizeOffset2.Y);
		MovementHelper.InitializeSizing(new UIPosition((UIElement)(object)_dragSizingPanel, position), list);
		ResizeDirection result = ResizeDirection.All;
		IResizableItem nonInheritedInterface = DesignerNodeHelpers.GetNonInheritedInterface<IResizableItem>((DependencyObject)(object)list.First());
		if (nonInheritedInterface != null)
		{
			result = nonInheritedInterface.ResizeDirections;
		}
		return result;
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void VisitElementsForPlacement(UIPosition position, IEnumerable<Element> elements)
	{
		Panel dragOverPanel = GetDragOverPanel(position);
		if (dragOverPanel == null)
		{
			return;
		}
		TransactionResultStatus transactionResultStatus = TransactionResultStatus.FatalError;
		ITransactionManager transactionManager = Tool.DesignerEditControl.SourceFile.TransactionManager;
		List<Element> list = new List<Element>();
		using (IActiveTransaction activeTransaction = transactionManager.BeginTransaction(string.Empty, TransactionPurpose.NonUser))
		{
			ReparentingInformation.Clear();
			foreach (Element element2 in elements)
			{
				Element[] currentElements = _elements.ToArray();
				if (element2 is MergeScript)
				{
					MergeScriptWithDiagram((MergeScript)element2, position);
				}
				else
				{
					AddModelElementToDiagram(element2, position);
				}
				if (!Tool.IsCopyPaste)
				{
					using IActiveTransaction activeTransaction2 = transactionManager.BeginTransaction(string.Empty, TransactionPurpose.NonUser);
					OffsetToOrigin(_elements.Where((Element e) => !Enumerable.Contains(currentElements, e)));
					MoveToNonOverlappingPosition(_elements.Where((Element e) => !Enumerable.Contains(currentElements, e)), currentElements);
					activeTransaction2.Commit();
				}
				Element element = _elements.Where((Element e) => !Enumerable.Contains(currentElements, e)).FirstOrDefault();
				if (element != null)
				{
					list.Add(element);
				}
				((UIElement)dragOverPanel).UpdateLayout();
			}
			ICompletedTransaction completedTransaction = activeTransaction.Commit();
			transactionResultStatus = completedTransaction.Status;
			if (transactionResultStatus == TransactionResultStatus.FatalError)
			{
				throw new InvalidOperationException("model type does not support element type");
			}
			_correctlyPlaced = true;
		}
		foreach (Element element3 in _elements)
		{
			FrameworkElement presentationElement = GetPresentationElement(dragOverPanel, element3);
			if (presentationElement == null)
			{
				throw new InvalidOperationException("model type does not support element type");
			}
			ReparentingInformation.Add(element3, new ReparentingInformation(presentationElement, MovementHelper));
			_correctlyPlaced = true;
		}
		if (!Tool.IsCopyPaste)
		{
			_placementReleaseElements = list;
		}
	}

	public void CompleteTransaction(bool cancel)
	{
		Tool.CancelPlacement();
	}

	public TransactionTransferPolicy NewTransactionStarting(IAsyncTransactionCreator newTransaction)
	{
		return TransactionTransferPolicy.CancelCurrent;
	}
}
