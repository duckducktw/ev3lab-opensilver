using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public class CreateSubVIFromSelection
{
	private delegate bool HandleFoundNode(Node node, HashSet<Node> visitedNodesOutsideSelection);

	private delegate bool TraverseCheck(DataAccessor dataAccessor);

	private List<KeyValuePair<WireableTerminal, DataAccessor>> _terminalsInOriginalCode;

	private List<KeyValuePair<WireableTerminal, WireableTerminal>> _terminalsInOriginalCodeWithPartiallyDeletedWires;

	private List<DataAccessor> _autoCreatedDataAccessors;

	private List<DataAccessor> _implicitlySelectedDataAccessors;

	private ICreateSubVIFromSelectionUserInteraction UserInteraction { get; set; }

	private CreateSubVIExecutionComplete OperationCompleteCallback { get; set; }

	protected LaunchWizard LaunchWizard { get; set; }

	protected ICompositionHost Host { get; set; }

	private IUserInterface UserInterface => Host.CompositionContainer.GetExportedValue<IUserInterface>();

	private DesignerEditControl ActiveDesigner
	{
		get
		{
			if (UserInterface != null && UserInterface.ActiveDocumentEditor != null)
			{
				return UserInterface.ActiveDocumentEditor.Designer;
			}
			return null;
		}
	}

	private SelectionTool SelectionTool => SelectionTool.GetSelectionTool((DependencyObject)(object)ActiveDesigner);

	public void Execute()
	{
		bool doNotEnsureSelectionSanity = SelectionTool.DoNotEnsureSelectionSanity;
		SelectionTool.DoNotEnsureSelectionSanity = true;
		try
		{
			List<CreateSubVIFromSelectionValidationIssue> list = new List<CreateSubVIFromSelectionValidationIssue>();
			CreateSubVIFromSelectionResult createSubVIFromSelectionResult = ValidateSelectionInternal(list);
			if (createSubVIFromSelectionResult != CreateSubVIFromSelectionResult.Success)
			{
				if (OperationCompleteCallback != null)
				{
					OperationCompleteCallback(createSubVIFromSelectionResult, null, null);
				}
			}
			else
			{
				UserInteraction.HandleSelectionValidationIssues(list, ExecuteInternal);
			}
		}
		finally
		{
			SelectionTool.DoNotEnsureSelectionSanity = doNotEnsureSelectionSanity;
		}
	}

	public static CreateSubVIFromSelectionResult ValidateSelection(ICompositionHost host, List<CreateSubVIFromSelectionValidationIssue> validationIssues)
	{
		CreateSubVIFromSelection createSubVIFromSelection = new CreateSubVIFromSelection(host, null, null, null);
		return createSubVIFromSelection.ValidateSelectionInternal(validationIssues);
	}

	public CreateSubVIFromSelection(ICompositionHost host, ICreateSubVIFromSelectionUserInteraction userInteraction, CreateSubVIExecutionComplete operationCompleteCallback, LaunchWizard launchWizard)
	{
		Host = host;
		UserInteraction = userInteraction;
		OperationCompleteCallback = operationCompleteCallback;
		LaunchWizard = launchWizard;
		_terminalsInOriginalCode = new List<KeyValuePair<WireableTerminal, DataAccessor>>();
		_terminalsInOriginalCodeWithPartiallyDeletedWires = new List<KeyValuePair<WireableTerminal, WireableTerminal>>();
		_autoCreatedDataAccessors = new List<DataAccessor>();
		_implicitlySelectedDataAccessors = new List<DataAccessor>();
	}

	private void ExecuteInternal(CreateSubVIFromSelectionValidationIssueResponse userResponse)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		CreateSubVIFromSelectionResult createSubVIFromSelectionResult = CreateSubVIFromSelectionResult.Success;
		Document newDocument = null;
		if (userResponse == CreateSubVIFromSelectionValidationIssueResponse.CancelCreatingSubVI)
		{
			OperationCompleteCallback(CreateSubVIFromSelectionResult.OperationCanceledByUser, null, null);
			return;
		}
		Diagram commonDiagramForSelection = GetCommonDiagramForSelection();
		IActiveTransaction activeTransaction = commonDiagramForSelection.TransactionManager.BeginTransaction("Create SubVI From Selection", TransactionPurpose.User);
		activeTransaction.AddTag(new BasicTag(CoreBatchRule.DoNotAutoDeleteBorderNodesTransactionTag));
		Point newSubVIPosition = CalculateSubVIPosition();
		FixupSelection(commonDiagramForSelection);
		string text = SelectionTool.SerializeSelectedItems(SerializationReason.Copy);
		if (text.Length == 0)
		{
			createSubVIFromSelectionResult = CreateSubVIFromSelectionResult.EmptySelectionError;
			activeTransaction.Cancel();
			activeTransaction.Dispose();
			if (OperationCompleteCallback != null)
			{
				OperationCompleteCallback(createSubVIFromSelectionResult, newDocument, null);
			}
		}
		else
		{
			Document activeDocument = UserInterface.ActiveDocument;
			string documentTypeIdentifier = ((activeDocument.Envoy.OverridingModelDefinitionType != null) ? activeDocument.Envoy.OverridingModelDefinitionType : activeDocument.Envoy.DocumentTypeIdentifier);
			newDocument = CreateNewVIFromSerializedSelection(text, documentTypeIdentifier);
			if (LaunchWizard != null)
			{
				LaunchWizard(PostWizardExecute, new WizardData(userResponse, newDocument, commonDiagramForSelection, activeTransaction, newSubVIPosition));
			}
			else
			{
				FinishExecuteInternal(userResponse, newDocument, commonDiagramForSelection, activeTransaction, newSubVIPosition);
			}
		}
	}

	public void PostWizardExecute(CreateSubVIExecutionComplete operationCompleteCallback, WizardData wizardData)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		OperationCompleteCallback = operationCompleteCallback;
		FinishExecuteInternal(wizardData.UserResponse, wizardData.NewDocument, wizardData.DiagramToOwnNewSubVICall, wizardData.OriginalDiagramTopLevelTransaction, wizardData.NewSubVIPosition);
	}

	private void FinishExecuteInternal(CreateSubVIFromSelectionValidationIssueResponse userResponse, Document newDocument, Diagram diagramToOwnNewSubVICall, IActiveTransaction originalDiagramTopLevelTransaction, Point newSubVIPosition)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		bool doNotEnsureSelectionSanity = SelectionTool.DoNotEnsureSelectionSanity;
		SelectionTool.DoNotEnsureSelectionSanity = true;
		try
		{
			MethodCall newMethodCall = null;
			CreateSubVIFromSelectionResult result;
			switch (userResponse)
			{
			case CreateSubVIFromSelectionValidationIssueResponse.ContinueCreatingSubVI:
			{
				QualifiedName newVIName = new QualifiedName(newDocument.DocumentName);
				newMethodCall = ReplaceSelectedCodeWithSubVI(diagramToOwnNewSubVICall, newSubVIPosition, newVIName);
				result = CreateSubVIFromSelectionResult.Success;
				originalDiagramTopLevelTransaction.Commit();
				break;
			}
			case CreateSubVIFromSelectionValidationIssueResponse.ContinueUpdatingSubVI:
				result = CreateSubVIFromSelectionResult.Success;
				originalDiagramTopLevelTransaction.Commit();
				break;
			case CreateSubVIFromSelectionValidationIssueResponse.CreateSubVIButDoNotReplaceOriginalCode:
				result = CreateSubVIFromSelectionResult.SuccessButCodeNotReplacedWithMethodCall;
				originalDiagramTopLevelTransaction.Cancel();
				break;
			case CreateSubVIFromSelectionValidationIssueResponse.CancelButKeepSubVI:
				result = CreateSubVIFromSelectionResult.OperationCanceledByUser;
				originalDiagramTopLevelTransaction.Cancel();
				break;
			default:
				result = CreateSubVIFromSelectionResult.OperationCanceledByUser;
				originalDiagramTopLevelTransaction.Cancel();
				newDocument.Delete(prompt: false, ((DependencyObject)UIHelpers.RootVisual).Dispatcher, (bool a, Exception b) =>
				{
				});
				break;
			}
			originalDiagramTopLevelTransaction.Dispose();
			if (OperationCompleteCallback != null)
			{
				OperationCompleteCallback(result, newDocument, newMethodCall);
			}
		}
		finally
		{
			SelectionTool.DoNotEnsureSelectionSanity = doNotEnsureSelectionSanity;
			if (userResponse == CreateSubVIFromSelectionValidationIssueResponse.ContinueUpdatingSubVI)
			{
				ITransactionManager transactionManager = diagramToOwnNewSubVICall.TransactionManager;
				transactionManager.DiscardUnsafelyLastCommittedUserTransaction();
				transactionManager.DiscardAllTransactions();
			}
		}
	}

	private CreateSubVIFromSelectionResult ValidateSelectionInternal(List<CreateSubVIFromSelectionValidationIssue> validationIssuesForUser)
	{
		if (SelectionTool.SelectedElements.Count() == 0)
		{
			return CreateSubVIFromSelectionResult.EmptySelectionError;
		}
		if (SelectionTool.SelectedElements.OfType<Wire>().Count() == SelectionTool.SelectedElements.Count())
		{
			return CreateSubVIFromSelectionResult.EmptySelectionError;
		}
		Diagram commonDiagramForSelection = GetCommonDiagramForSelection();
		if (commonDiagramForSelection == null)
		{
			return CreateSubVIFromSelectionResult.CommonDiagramNotFoundError;
		}
		if (DetectDataAccesorsInsideSelectedLoop(commonDiagramForSelection))
		{
			validationIssuesForUser.Add(CreateSubVIFromSelectionValidationIssue.LoopContainsDataAccessor);
		}
		if (DetectDataAccesorsIndicatorInsideSelectedCaseStructure(commonDiagramForSelection))
		{
			validationIssuesForUser.Add(CreateSubVIFromSelectionValidationIssue.CaseStructureContainsIndicator);
		}
		if (DetectCyclesThatWouldBeCreated(commonDiagramForSelection))
		{
			validationIssuesForUser.Add(CreateSubVIFromSelectionValidationIssue.CycleWouldBeCreated);
		}
		return CreateSubVIFromSelectionResult.Success;
	}

	private Diagram GetCommonDiagramForSelection()
	{
		Diagram diagram = null;
		foreach (IViewElement item in SelectionTool.SelectedElements.OfType<IViewElement>())
		{
			Diagram diagram2 = null;
			if (item is Node)
			{
				diagram2 = (item as Node).Diagram;
			}
			else if (item is Comment)
			{
				diagram2 = (item as Comment).Diagram;
			}
			if (diagram == null)
			{
				diagram = diagram2;
			}
			else if (diagram2 != null && diagram != diagram2)
			{
				diagram = null;
				break;
			}
		}
		return diagram;
	}

	private bool DetectDataAccesorsInsideSelectedLoop(Diagram commonDiagram)
	{
		return TraverseSelectionForDataAccessors(commonDiagram, IsDataAccessorInsideSelectedLoop);
	}

	private bool DetectDataAccesorsIndicatorInsideSelectedCaseStructure(Diagram commonDiagram)
	{
		return TraverseSelectionForDataAccessors(commonDiagram, IsDataAccessorIndicatorInsideSelectedCaseStructure);
	}

	private bool TraverseSelectionForDataAccessors(Diagram commonDiagram, TraverseCheck traverseCheck)
	{
		bool check = false;
		foreach (DataAccessor item in SelectionTool.SelectedElements.OfType<DataAccessor>())
		{
			check = traverseCheck(item);
			if (check)
			{
				break;
			}
		}
		if (!check)
		{
			foreach (Structure item2 in SelectionTool.SelectedElements.OfType<Structure>())
			{
				item2.ForSelfAndEachDescendantOfType(null, (DataAccessor dataAccessor) =>
				{
					if (!check)
					{
						check = traverseCheck(dataAccessor);
					}
				});
				if (check)
				{
					break;
				}
			}
		}
		return check;
	}

	private bool DetectCyclesThatWouldBeCreated(Diagram commonDiagram)
	{
		bool flag = false;
		HashSet<Node> hashSet = new HashSet<Node>();
		foreach (Element selectedElement in SelectionTool.SelectedElements)
		{
			IList<Terminal> list = null;
			if (selectedElement is Node)
			{
				list = ((Node)selectedElement).Terminals;
			}
			else if (selectedElement is DataAccessor)
			{
				list = ((DataAccessor)selectedElement).Terminals;
			}
			if (list != null)
			{
				flag = TraverseDiagramForCycles(list, hashSet, null, HandleNotSelectedNode);
				if (flag)
				{
					break;
				}
			}
		}
		hashSet.Clear();
		return flag;
	}

	private bool TraverseDiagramForCycles(IList<Terminal> terminals, HashSet<Node> visitedNodesOutsideSelection, HandleFoundNode handleSelectedNodeFound, HandleFoundNode handleNotSelectedNodeFound)
	{
		foreach (Terminal terminal in terminals)
		{
			if (terminal.Direction != Direction.Output || !(terminal.ConnectedTerminal is WireTerminal wireTerminal))
			{
				continue;
			}
			foreach (Terminal terminal2 in wireTerminal.Wire.Terminals)
			{
				if (terminal2.Direction != Direction.Output || wireTerminal == terminal2)
				{
					continue;
				}
				Node owningNode = GetOwningNode(terminal2.ConnectedTerminal);
				if (owningNode == null)
				{
					continue;
				}
				bool flag = false;
				if (IsElementSelected(owningNode))
				{
					if (handleSelectedNodeFound != null)
					{
						flag = handleSelectedNodeFound(owningNode, visitedNodesOutsideSelection);
					}
				}
				else if (handleNotSelectedNodeFound != null)
				{
					flag = handleNotSelectedNodeFound(owningNode, visitedNodesOutsideSelection);
				}
				if (flag)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool HandleSelectedNode(Node node, HashSet<Node> visitedNodesOutsideSelection)
	{
		return true;
	}

	private bool HandleNotSelectedNode(Node node, HashSet<Node> visitedNodesOutsideSelection)
	{
		bool result = false;
		if (!visitedNodesOutsideSelection.Contains(node))
		{
			visitedNodesOutsideSelection.Add(node);
			result = TraverseDiagramForCycles(node.Terminals, visitedNodesOutsideSelection, HandleSelectedNode, HandleNotSelectedNode);
		}
		return result;
	}

	private Node GetOwningNode(Terminal terminal)
	{
		if (terminal != null)
		{
			for (Element parent = terminal.Parent; parent != null; parent = parent.Parent)
			{
				if (parent is Node)
				{
					return (Node)parent;
				}
			}
		}
		return null;
	}

	private bool IsDataAccessorInsideSelectedLoop(DataAccessor dataAccessor)
	{
		bool result = false;
		Loop firstAncestorOfType = dataAccessor.GetFirstAncestorOfType<Loop>();
		if (firstAncestorOfType != null)
		{
			result = IsElementSelected(firstAncestorOfType);
		}
		return result;
	}

	private bool IsDataAccessorIndicatorInsideSelectedCaseStructure(DataAccessor dataAccessor)
	{
		bool result = false;
		if (dataAccessor.Direction == Direction.Input)
		{
			CaseDiagram firstAncestorOfType = dataAccessor.GetFirstAncestorOfType<CaseDiagram>();
			if (firstAncestorOfType != null)
			{
				result = IsElementSelected(firstAncestorOfType);
			}
		}
		return result;
	}

	private void FixupSelection(Diagram diagramToOwnNewSubVICall)
	{
		FixupWireSelection();
		RecordDataAccessorTerminalsInSelection();
		CreateDataAccessorsForWireEndPointsNotInSelection(diagramToOwnNewSubVICall);
		_terminalsInOriginalCode.Sort(TerminalsInOriginalVIPositionComparison);
	}

	private int TerminalsInOriginalVIPositionComparison(KeyValuePair<WireableTerminal, DataAccessor> a, KeyValuePair<WireableTerminal, DataAccessor> b)
	{
		_ = a.Key;
		_ = b.Key;
		DataAccessor value = a.Value;
		DataAccessor value2 = b.Value;
		int num = 0;
		if (value.Direction == Direction.Input && value2.Direction == Direction.Output)
		{
			return -1;
		}
		if (value.Direction == Direction.Output && value2.Direction == Direction.Input)
		{
			return 1;
		}
		return DataAccessorPositionComparison(value, value2);
	}

	private void FixupWireSelection()
	{
		List<Wire> list = new List<Wire>();
		List<Wire> list2 = new List<Wire>();
		List<BorderNode> list3 = SelectionTool.SelectedElements.OfType<BorderNode>().ToList();
		foreach (BorderNode item in list3)
		{
			SelectionTool.DeselectItem((Element)item);
		}
		foreach (Element selectedElement in SelectionTool.SelectedElements)
		{
			if (selectedElement is Wire)
			{
				Wire wire = (Wire)selectedElement;
				bool flag = false;
				foreach (Terminal terminal in wire.Terminals)
				{
					flag = IsElementSelected(terminal.ConnectedTerminal);
					if (flag)
					{
						break;
					}
				}
				if (flag)
				{
					list.Add(wire);
				}
				else
				{
					list2.Add(wire);
				}
			}
			else
			{
				if (!(selectedElement is Node))
				{
					continue;
				}
				Node node = (Node)selectedElement;
				foreach (Terminal terminal2 in node.Terminals)
				{
					if (terminal2.ConnectedTerminal != null)
					{
						list.Add((Wire)terminal2.ConnectedTerminal.Parent);
					}
				}
			}
		}
		foreach (Wire item2 in list)
		{
			WireControl wireControl = (WireControl)(object)ActiveDesigner.TryGetVisualForModel(item2);
			WireViewModel viewModel = wireControl.ViewModel;
			if (viewModel.SelectedSegments.Count() != item2.Segments.Count)
			{
				SelectionTool.DeselectItem((Element)item2);
				SelectionTool.SelectItem((Element)item2, false);
			}
		}
		foreach (Wire item3 in list2)
		{
			SelectionTool.DeselectItem((Element)item3);
		}
	}

	private void RecordDataAccessorTerminalsInSelection()
	{
		foreach (DataAccessor item in SelectionTool.SelectedElements.OfType<DataAccessor>())
		{
			_terminalsInOriginalCode.Add(new KeyValuePair<WireableTerminal, DataAccessor>(item.Terminal, item));
		}
		foreach (Structure item2 in SelectionTool.SelectedElements.OfType<Structure>())
		{
			item2.ForSelfAndEachDescendantOfType(null, (DataAccessor dataAccessor) =>
			{
				_terminalsInOriginalCode.Add(new KeyValuePair<WireableTerminal, DataAccessor>(dataAccessor.Terminal, dataAccessor));
				_implicitlySelectedDataAccessors.Add(dataAccessor);
			});
		}
	}

	private void CreateDataAccessorsForWireEndPointsNotInSelection(Diagram diagramToOwnNewSubVICall)
	{
		List<Wire> list = new List<Wire>();
		List<WireTerminal> list2 = new List<WireTerminal>();
		using (IActiveTransaction activeTransaction = diagramToOwnNewSubVICall.TransactionManager.BeginTransaction("Create Terminals For Wire End Points Not In Selection", TransactionPurpose.NonUser))
		{
			List<KeyValuePair<WireTerminal, DataAccessor>> list3 = new List<KeyValuePair<WireTerminal, DataAccessor>>();
			foreach (Element selectedElement in SelectionTool.SelectedElements)
			{
				if (!(selectedElement is Wire))
				{
					continue;
				}
				DataAccessor newInputDataAccessor = null;
				DataAccessor newOutputDataAccessor = null;
				Wire wire = (Wire)selectedElement;
				WireTerminal wireTerminal = wire.WireTerminals.Where((WireTerminal t) => t.Direction == Direction.Input).SingleOrDefault();
				IDataType overrideDataType = wireTerminal?.DataType;
				string overrideName = wireTerminal?.Name;
				bool flag = false;
				foreach (WireTerminal wireTerminal2 in wire.WireTerminals)
				{
					if (IsElementSelected(wireTerminal2.ConnectedTerminal.Parent))
					{
						continue;
					}
					WireableTerminal wireableTerminal = (WireableTerminal)wireTerminal2.ConnectedTerminal;
					if (wireTerminal2.ConnectedTerminal.Direction == Direction.Input)
					{
						bool flag2 = false;
						foreach (WireTerminal item in wire.WireTerminals.Where((WireTerminal t) => t.ConnectedTerminal.Direction == Direction.Output))
						{
							if (!IsElementSelected(item.ConnectedTerminal.Parent))
							{
								_terminalsInOriginalCodeWithPartiallyDeletedWires.Add(new KeyValuePair<WireableTerminal, WireableTerminal>((WireableTerminal)item.ConnectedTerminal, wireableTerminal));
								list2.Add(wireTerminal2);
								flag = true;
								flag2 = true;
								break;
							}
						}
						if (flag2)
						{
							continue;
						}
					}
					DataAccessor dataAccessor = CreateOrUpdateDataAccessor(diagramToOwnNewSubVICall, newInputDataAccessor, newOutputDataAccessor, wireableTerminal, overrideName, overrideDataType);
					if (wireableTerminal.Direction == Direction.Input)
					{
						newInputDataAccessor = dataAccessor;
					}
					else
					{
						newOutputDataAccessor = dataAccessor;
					}
					flag = true;
					list3.Add(new KeyValuePair<WireTerminal, DataAccessor>(wireTerminal2, dataAccessor));
					_terminalsInOriginalCode.Add(new KeyValuePair<WireableTerminal, DataAccessor>(wireableTerminal, dataAccessor));
					_autoCreatedDataAccessors.Add(dataAccessor);
				}
				if (flag)
				{
					list.Add(wire);
				}
			}
			foreach (KeyValuePair<WireTerminal, DataAccessor> item2 in list3)
			{
				WireTerminal key = item2.Key;
				DataAccessor value = item2.Value;
				key.ConnectedTerminal = value.Terminal;
			}
			foreach (WireTerminal item3 in list2)
			{
				item3.ConnectedTerminal = null;
				Wire wire2 = (Wire)item3.Parent;
				wire2.Children.Remove(item3);
			}
			foreach (Wire item4 in list)
			{
				item4.RemoveBrokenSegments();
			}
			activeTransaction.Commit();
		}
		foreach (Wire item5 in list)
		{
			SelectionTool.DeselectItem((Element)item5);
			SelectionTool.SelectItem((Element)item5, false);
		}
		foreach (DataAccessor autoCreatedDataAccessor in _autoCreatedDataAccessors)
		{
			SelectionTool.SelectItem((Element)autoCreatedDataAccessor, false);
		}
	}

	private DataAccessor CreateOrUpdateDataAccessor(Diagram diagramToOwnNewSubVICall, DataAccessor newInputDataAccessor, DataAccessor newOutputDataAccessor, WireableTerminal connectedTerminal, string overrideName, IDataType overrideDataType)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		bool flag = connectedTerminal.Direction == Direction.Input;
		DataAccessor dataAccessor = (flag ? newInputDataAccessor : newOutputDataAccessor);
		Point point = connectedTerminal.HotspotDiagramPoint.Point;
		double x = point.X;
		Point point2 = connectedTerminal.HotspotDiagramPoint.Point;
		double num = point2.Y - 7.0;
		if (dataAccessor == null)
		{
			if (connectedTerminal.Parent is DataAccessor)
			{
				DataAccessor dataAccessor2 = (DataAccessor)connectedTerminal.Parent;
				dataAccessor = dataAccessor2.DuplicateDataAccessor();
			}
			else
			{
				if (overrideDataType == null || overrideName == null)
				{
					overrideDataType = connectedTerminal.DataType;
					overrideName = connectedTerminal.Name;
				}
				dataAccessor = DataAccessor.CreateFromTerminalOverrideParts(connectedTerminal, !flag, overrideName, overrideDataType);
			}
			if (flag)
			{
				dataAccessor.Left = x + 0.0;
			}
			else
			{
				dataAccessor.Left = x - dataAccessor.Width - 0.0;
			}
			dataAccessor.Top = num;
		}
		else
		{
			int num2 = TerminalPositionComparison(x, num, dataAccessor.Left, dataAccessor.Top, connectedTerminal.Direction);
			if (num2 < 0)
			{
				dataAccessor.Left = x;
				dataAccessor.Top = num;
			}
		}
		return dataAccessor;
	}

	private bool IsElementSelected(Element element)
	{
		bool flag = false;
		while (!flag && element != null)
		{
			flag = SelectionTool.SelectedElements.Contains(element);
			if (!flag)
			{
				element = element.Parent;
			}
		}
		return flag;
	}

	protected virtual Document CreateNewDocument(string documentTypeIdentifier)
	{
		IDocumentManager exportedValue = Host.GetExportedValue<IDocumentManager>();
		return exportedValue.CreateNewDocument(documentTypeIdentifier, null);
	}

	private Document CreateNewVIFromSerializedSelection(string serializedItems, string documentTypeIdentifier)
	{
		Document document = CreateNewDocument(documentTypeIdentifier);
		if (document == null)
		{
			throw new NotSupportedException("Create SubVI From Selection -- Failed to create a Document of type = " + documentTypeIdentifier);
		}
		RootDiagram rootDiagram = document.Envoy.Definition.GetDescendantsBreadthFirst(null).OfType<RootDiagram>().FirstOrDefault();
		if (rootDiagram == null)
		{
			throw new NotSupportedException("Create SubVI From Selection -- Failed to find a RootDiagram in the new Document");
		}
		using IActiveTransaction activeTransaction = rootDiagram.TransactionManager.BeginTransaction("Create new VI from selection", TransactionPurpose.User);
		CopySelectionIntoNewVI(rootDiagram, serializedItems);
		ConnectDataAccessorsToConnectorPane(rootDiagram);
		activeTransaction.Commit();
		return document;
	}

	private void CopySelectionIntoNewVI(Diagram newVIDiagram, string serializedItems)
	{
		MergeScript script = MergeScript.FromString(serializedItems, Host);
		MergeScriptResolver mergeScriptResolver = new MergeScriptResolver(script, Host);
		using IActiveTransaction activeTransaction = newVIDiagram.TransactionManager.BeginTransaction("Merge code into new subVI", TransactionPurpose.NonUser);
		mergeScriptResolver.Merge(newVIDiagram);
		activeTransaction.Commit();
	}

	private int TerminalPositionComparison(double leftA, double topA, double leftB, double topB, Direction direction)
	{
		if (topA < topB)
		{
			return -1;
		}
		if (topA > topB)
		{
			return 1;
		}
		if (leftA < leftB)
		{
			if (direction != Direction.Input)
			{
				return 1;
			}
			return -1;
		}
		if (leftA > leftB)
		{
			if (direction != Direction.Input)
			{
				return -1;
			}
			return 1;
		}
		return 0;
	}

	private int DataAccessorPositionComparison(DataAccessor a, DataAccessor b)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Point val = a.TransformPoint(default, a.Diagram.RootDiagram);
		Point val2 = b.TransformPoint(default, b.Diagram.RootDiagram);
		return TerminalPositionComparison(val.X, val.Y, val2.X, val2.Y, a.Direction);
	}

	private void ConnectDataAccessorsToConnectorPane(Diagram newVIDiagram)
	{
		List<DataAccessor> subVIInputs = new List<DataAccessor>();
		List<DataAccessor> subVIOutputs = new List<DataAccessor>();
		using IActiveTransaction activeTransaction = newVIDiagram.TransactionManager.BeginTransaction("Connect data accessors to connector pane", TransactionPurpose.NonUser);
		newVIDiagram.ForSelfAndEachDescendantOfType(null, (DataAccessor dataAccessor) =>
		{
			ParameterCallDirection connectedDirectionDefault = dataAccessor.DataItem.GetConnectedDirectionDefault();
			if (connectedDirectionDefault == ParameterCallDirection.Input)
			{
				subVIInputs.Add(dataAccessor);
			}
			else
			{
				subVIOutputs.Add(dataAccessor);
			}
		});
		subVIInputs.Sort(DataAccessorPositionComparison);
		subVIOutputs.Sort(DataAccessorPositionComparison);
		foreach (DataAccessor item in subVIInputs)
		{
			item.DataItem.CallDirection = ParameterCallDirection.Input;
		}
		foreach (DataAccessor item2 in subVIOutputs)
		{
			item2.DataItem.CallDirection = ParameterCallDirection.Output;
		}
		activeTransaction.Commit();
	}

	private MethodCall ReplaceSelectedCodeWithSubVI(Diagram owningDiagram, Point newSubVICenterPointPosition, QualifiedName newVIName)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		MethodCall methodCall = null;
		using IActiveTransaction activeTransaction = owningDiagram.TransactionManager.BeginTransaction("Replace Selected Code with SubVI", TransactionPurpose.NonUser);
		DeleteSelectedCodeFromOriginalVI(owningDiagram);
		methodCall = CreateAndWireSubVICallToNewVI(owningDiagram, newSubVICenterPointPosition, newVIName);
		activeTransaction.Commit();
		return methodCall;
	}

	private void DeleteSelectedCodeFromOriginalVI(Diagram owningDiagram)
	{
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		bool flag;
		do
		{
			flag = false;
			int num = SelectionTool.SelectedElements.Count();
			using IEnumerator<DataAccessor> enumerator = SelectionTool.SelectedElements.OfType<DataAccessor>().GetEnumerator();
			if (enumerator.MoveNext())
			{
				DataAccessor current = enumerator.Current;
				flag = true;
				SelectionTool.DeselectItem((Element)current);
				if (SelectionTool.SelectedElements.Count() > num - 1)
				{
					throw new ArgumentException("Create SubVI From Selection -- An item was deselected, but the selection size is still the same");
				}
			}
		}
		while (flag);
		foreach (DataAccessor autoCreatedDataAccessor in _autoCreatedDataAccessors)
		{
			SelectionTool.SelectItem((Element)autoCreatedDataAccessor, false);
		}
		using (IActiveTransaction activeTransaction = owningDiagram.TransactionManager.BeginTransaction("Move implicitly selected DataAccessors out of selection", TransactionPurpose.NonUser))
		{
			foreach (DataAccessor implicitlySelectedDataAccessor in _implicitlySelectedDataAccessors)
			{
				IViewElement viewElement = implicitlySelectedDataAccessor;
				Point val = viewElement.TransformPoint(default, owningDiagram);
				viewElement.Top = val.Y;
				viewElement.Left = val.X;
				implicitlySelectedDataAccessor.Terminal.ConnectedTerminal = null;
				owningDiagram.Children.Add(implicitlySelectedDataAccessor);
			}
			activeTransaction.Commit();
		}
		SelectionTool.DeleteSelectedItems();
	}

	private MethodCall CreateAndWireSubVICallToNewVI(Diagram owningDiagram, Point newSubVICenterPointPosition, QualifiedName newVIName)
	{
		MethodCall methodCall = UserInteraction.CreateMethodCall();
		using (IActiveTransaction activeTransaction = owningDiagram.TransactionManager.BeginTransaction("Create subVI call in original VI", TransactionPurpose.NonUser))
		{
			methodCall.Target = newVIName;
			owningDiagram.Nodes.Add(methodCall);
			activeTransaction.Commit();
		}
		using (IActiveTransaction activeTransaction2 = owningDiagram.TransactionManager.BeginTransaction("Reposition the new subVI", TransactionPurpose.NonUser))
		{
			methodCall.Left = newSubVICenterPointPosition.X - methodCall.Width / 2.0;
			methodCall.Top = newSubVICenterPointPosition.Y - methodCall.Height / 2.0;
			activeTransaction2.Commit();
		}
		using (IActiveTransaction activeTransaction3 = owningDiagram.TransactionManager.BeginTransaction("Wire terminals to the new subVI", TransactionPurpose.NonUser))
		{
			List<KeyValuePair<WireableTerminal, DataAccessor>> terminalsInOriginalVI = _terminalsInOriginalCode.Where((KeyValuePair<WireableTerminal, DataAccessor> t) => t.Key.Direction == Direction.Input).ToList();
			List<KeyValuePair<WireableTerminal, DataAccessor>> terminalsInOriginalVI2 = _terminalsInOriginalCode.Where((KeyValuePair<WireableTerminal, DataAccessor> t) => t.Key.Direction == Direction.Output).ToList();
			WireOriginalCodeToMethodCall(owningDiagram, terminalsInOriginalVI2, methodCall.InputTerminals);
			WireOriginalCodeToMethodCall(owningDiagram, terminalsInOriginalVI, methodCall.OutputTerminals);
			activeTransaction3.Commit();
		}
		using IActiveTransaction activeTransaction4 = owningDiagram.TransactionManager.BeginTransaction("Recreate deleted wire segments", TransactionPurpose.NonUser);
		foreach (KeyValuePair<WireableTerminal, WireableTerminal> terminalsInOriginalCodeWithPartiallyDeletedWire in _terminalsInOriginalCodeWithPartiallyDeletedWires)
		{
			owningDiagram.WireWithin(terminalsInOriginalCodeWithPartiallyDeletedWire.Key, terminalsInOriginalCodeWithPartiallyDeletedWire.Value);
		}
		activeTransaction4.Commit();
		return methodCall;
	}

	private void WireOriginalCodeToMethodCall(Diagram owningDiagram, List<KeyValuePair<WireableTerminal, DataAccessor>> terminalsInOriginalVI, IList<Terminal> methodCallTerminals)
	{
		int num = -1;
		DataAccessor dataAccessor = null;
		foreach (KeyValuePair<WireableTerminal, DataAccessor> item in terminalsInOriginalVI)
		{
			Terminal key = item.Key;
			DataAccessor value = item.Value;
			if (dataAccessor != value)
			{
				dataAccessor = value;
				num++;
				if (num >= Enumerable.Count(methodCallTerminals))
				{
					throw new ArgumentException("Create SubVI From Selection -- The original code expected more terminals than MethodCall contains");
				}
			}
			owningDiagram.WireWithin((WireableTerminal)key, (NodeTerminal)methodCallTerminals[num]);
		}
		if (num + 1 != Enumerable.Count(methodCallTerminals))
		{
			ReactToTerminalCountDifference();
		}
	}

	protected virtual void ReactToTerminalCountDifference()
	{
		throw new ArgumentException("Create SubVI From Selection -- The original code did not wire all of the MethodCall terminals");
	}

	private Point CalculateSubVIPosition()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		foreach (IViewElement item in SelectionTool.SelectedElements.OfType<IViewElement>())
		{
			IViewElement viewElement = item;
			Rect bounds = viewElement.Bounds;
			double width = bounds.Width;
			Rect bounds2 = viewElement.Bounds;
			double num7 = width * bounds2.Height;
			Rect bounds3 = viewElement.Bounds;
			double left = bounds3.Left;
			Rect bounds4 = viewElement.Bounds;
			double num8 = (left + bounds4.Right) / 2.0;
			Rect bounds5 = viewElement.Bounds;
			double top = bounds5.Top;
			Rect bounds6 = viewElement.Bounds;
			double num9 = (top + bounds6.Bottom) / 2.0;
			if (!(item is BorderNode))
			{
				if (item is DataAccessor)
				{
					num6 += num7;
					num4 += num8 * num7;
					num5 += num9 * num7;
				}
				else
				{
					num3 += num7;
					num += num8 * num7;
					num2 += num9 * num7;
				}
			}
		}
		Point result = new Point(0.0, 0.0);
		if (num3 != 0.0)
		{
			result.X = num / num3;
			result.Y = num2 / num3;
		}
		else if (num6 != 0.0)
		{
			result.X = num4 / num6;
			result.Y = num5 / num6;
		}
		result.X = Math.Round(result.X / 7.0) * 7.0;
		result.Y = Math.Round(result.Y / 7.0) * 7.0;
		return result;
	}
}
