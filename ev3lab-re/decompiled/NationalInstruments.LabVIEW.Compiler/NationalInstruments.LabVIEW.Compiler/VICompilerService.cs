using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.LabVIEW.DFIR;
using NationalInstruments.LabVIEW.DFIRVIModelTranslation;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.LabVIEW.SemanticAnalysis;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.SourceModel.Data;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.Compiler;

[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
public class VICompilerService : ProjectService, IVICompilerService, INotifyPropertyChanged
{
	private class ReflectionQueue
	{
		private List<AsyncRecord> _queue = new List<AsyncRecord>();

		private int Find(Dispatcher dispatcher)
		{
			return ListHelper.FindIndex(_queue, (AsyncRecord item) => item.ModelDispatcher == dispatcher);
		}

		internal bool Enqueue(AsyncRecord action)
		{
			int num;
			lock (_queue)
			{
				num = Find(action.ModelDispatcher);
				int num2 = ListHelper.FindIndex(_queue, (AsyncRecord item) => item.Compiler == action.Compiler);
				if (num2 < 0)
				{
					_queue.Add(action);
				}
				else if (_queue[num2].AnalysisCounter < action.AnalysisCounter)
				{
					_queue[num2] = action;
				}
			}
			if (_queue.Count > 20)
			{
				Thread.Sleep(1000);
			}
			return num < 0;
		}

		internal bool Dequeue(Dispatcher dispatcher, ref AsyncRecord action)
		{
			lock (_queue)
			{
				int num = Find(dispatcher);
				if (num < 0)
				{
					return true;
				}
				action = _queue[num];
				_queue.RemoveAt(num);
				return false;
			}
		}
	}

	private struct AsyncRecord(VICompilerService compiler, int analysisCounter)
	{
		public VICompilerService Compiler = compiler;

		public int AnalysisCounter = analysisCounter;

		public DFIRBuilder Builder = null;

		public SemanticAnalyzer TypeProp = null;

		public Exception Exception = null;

		public Dispatcher ModelDispatcher = GetReflectionDispatcher();

		public static Dispatcher GetReflectionDispatcher()
		{
			return ((DependencyObject)Deployment.Current).Dispatcher;
		}
	}

	private SourceFile _referencedFile;

	private ITargetCompilerServices _targetServices;

	private IExecutionVI _executionVI;

	private IDataContext _viDataContext;

	private NationalInstruments.LabVIEW.DFIR.VirtualInstrument _analyzedDFIR;

	private bool _deferTypeProps;

	private int _lastCompileCompleted;

	private int _lastAnalysisStarted;

	private int _lastAnalysisCompleted;

	private int _compileCounter;

	private static Queue<AsyncRecord> _analysisQueue = new Queue<AsyncRecord>();

	private static ReflectionQueue _reflectionQueue = new ReflectionQueue();

	internal static string _RecursionMessageCategoryString = "Recursion";

	internal static string _LinkingMessageCategoryString = "Linking";

	internal static int _UnresolvedDependencyLinkingMessageCode = 1;

	internal static int _SemanticallyInvalidDependencyLinkingMessageCode = 2;

	private bool _lockModel;

	private int _reservedCount;

	[Import]
	public ICompositionHost Host { get; set; }

	private NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument VirtualInstrument
	{
		get
		{
			if (_referencedFile != null)
			{
				return (NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument)_referencedFile.MainDefinition;
			}
			return null;
		}
	}

	private SourceFile SourceFile => _referencedFile;

	private int AnalysisCounter { get; set; }

	public IExecutionVI ExecutionVI
	{
		get
		{
			return _executionVI;
		}
		set
		{
			_executionVI = value;
			OnPropertyChanged("ExecutionVI");
		}
	}

	public IDataContext VIDataContext
	{
		get
		{
			return _viDataContext;
		}
		set
		{
			_viDataContext = value;
			OnPropertyChanged("VIDataContext");
		}
	}

	public FrameworkElement Panel
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected Obj, but got Unknown
			Compile();
			if (HasSourceErrors())
			{
				string xaml = VirtualInstrument.FrontPanel.GetXaml(XamlGeneratorOption.CompileTime, XamlPlatformOption.Current);
				FrontPanelRuntimeOwner frontPanelRuntimeOwner = new FrontPanelRuntimeOwner();
				frontPanelRuntimeOwner.AddContent((Panel)XamlReader.Load(xaml), ExecutionVI);
				return (FrameworkElement)(object)frontPanelRuntimeOwner;
			}
			return ExecutionVI.Panel;
		}
	}

	public int CompileCounter
	{
		get
		{
			return _compileCounter;
		}
		private set
		{
			bool flag = _compileCounter == _lastCompileCompleted && value != _lastCompileCompleted && SourceFile != null;
			_compileCounter = value;
			if (!flag)
			{
				return;
			}
			List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument> list = FindAllVIsThatDependOnUs(VirtualInstrument);
			if (list.Count > 0)
			{
				foreach (NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument item in list)
				{
					VICompilerService compilerService = GetCompilerService(item.File);
					if (compilerService != null)
					{
						compilerService._compileCounter++;
						compilerService.RegenerateDFIRIfNeeded();
					}
				}
			}
			foreach (SourceFile item2 in ListSourceFileDependencies(VirtualInstrument))
			{
				if (item2.MainDefinition is NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument virtualInstrument)
				{
					GetCompilerService(virtualInstrument.File).RegenerateDFIRIfNeeded();
				}
			}
		}
	}

	public bool LockModel
	{
		get
		{
			return _lockModel;
		}
		set
		{
			if (_lockModel != value)
			{
				_lockModel = value;
				OnPropertyChanged("LockModel");
			}
		}
	}

	public bool IsSemanticAnalysisComplete => _lastAnalysisCompleted == AnalysisCounter;

	private int ReservedCount
	{
		get
		{
			return _reservedCount;
		}
		set
		{
			if (value < 0)
			{
				value = 0;
			}
			int reservedCount = _reservedCount;
			if (reservedCount != value)
			{
				_reservedCount = value;
				if ((reservedCount == 0 && _reservedCount == 1) || (reservedCount == 1 && _reservedCount == 0))
				{
					ReEvaluateLock();
				}
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public VICompilerService()
	{
		AnalysisCounter = 1;
		CompileCounter = 1;
	}

	public VICompilerService(SourceFile sourceFile, ITargetCompilerServices targetServices)
		: this()
	{
		_referencedFile = sourceFile;
		_targetServices = targetServices;
	}

	public override void Attach(Envoy associatedItem)
	{
		base.Attach(associatedItem);
		SourceFileReference sourceFileReference = (SourceFileReference)associatedItem;
		sourceFileReference.PropertyChanged += OnProjectItemPropertyChanged;
		ConnectToReferencedFile();
		associatedItem.Project.PropertyChanged += Project_PropertyChanged;
		_deferTypeProps = associatedItem.Project.LoadsPending;
		if (!_deferTypeProps)
		{
			ScheduleSemanticAnalysisIfNeeded();
		}
	}

	public override void Detach()
	{
		DisconnectFromReferencedFile();
		SourceFileReference sourceFileReference = (SourceFileReference)AssociatedItem;
		sourceFileReference.PropertyChanged -= OnProjectItemPropertyChanged;
		AssociatedItem.Project.PropertyChanged -= Project_PropertyChanged;
		base.Detach();
	}

	private void Project_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "LoadsPending")
		{
			Project project = sender as Project;
			if (project.IsClosed || AssociatedItem.IsDeleted)
			{
				project.PropertyChanged -= Project_PropertyChanged;
			}
			else if (!project.LoadsPending)
			{
				_deferTypeProps = false;
				ScheduleSemanticAnalysisIfNeeded();
			}
			else
			{
				_deferTypeProps = true;
			}
		}
	}

	private void OnProjectItemPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "ReferencedFile")
		{
			ConnectToReferencedFile();
		}
	}

	private void ConnectToReferencedFile()
	{
		DisconnectFromReferencedFile();
		SourceFileReference sourceFileReference = (SourceFileReference)AssociatedItem;
		if (sourceFileReference.ReferencedFileLoaded)
		{
			_referencedFile = sourceFileReference.ReferencedFile;
		}
		if (_referencedFile != null)
		{
			_referencedFile.TransactionManager.TransactionStateChanged += SourceFileTransactionOccurred;
		}
		_targetServices = GetTargetServices(_referencedFile);
	}

	private void DisconnectFromReferencedFile()
	{
		DisconnectExecutionVI();
		if (_referencedFile != null)
		{
			_referencedFile.TransactionManager.TransactionStateChanged -= SourceFileTransactionOccurred;
		}
		AnalysisCounter++;
		_referencedFile = null;
		VIDataContext = null;
	}

	private void ScheduleSemanticAnalysisIfNeeded()
	{
		if (_lastAnalysisStarted != AnalysisCounter)
		{
			ScheduleSemanticAnalysis();
		}
	}

	private void ScheduleSemanticAnalysis()
	{
		_lastAnalysisStarted = AnalysisCounter;
		EnqueueAnalysis(new AsyncRecord(this, _lastAnalysisStarted));
	}

	private static void EnqueueAnalysis(AsyncRecord action)
	{
		bool flag;
		lock (_analysisQueue)
		{
			flag = _analysisQueue.Count == 0;
			_analysisQueue.Enqueue(action);
		}
		if (flag)
		{
			ThreadPool.QueueUserWorkItem((object x) =>
			{
				ProcessAnalysisQueue();
			});
		}
	}

	private static void ProcessAnalysisQueue()
	{
		while (true)
		{
			AsyncRecord action;
			lock (_analysisQueue)
			{
				if (_analysisQueue.Count == 0)
				{
					break;
				}
				action = _analysisQueue.Dequeue();
			}
			action.Compiler.AnalyzeDFIR(action);
		}
	}

	private static void EnqueueReflection(AsyncRecord action)
	{
		if (_reflectionQueue.Enqueue(action))
		{
			action.ModelDispatcher.BeginInvoke((Action)ProcessReflectionQueue);
		}
	}

	private static void ProcessReflectionQueue()
	{
		Dispatcher reflectionDispatcher = AsyncRecord.GetReflectionDispatcher();
		AsyncRecord action;
		do
		{
			action = default;
			if (_reflectionQueue.Dequeue(reflectionDispatcher, ref action))
			{
				return;
			}
		}
		while (!action.Compiler.ReflectDFIR(action));
		reflectionDispatcher.BeginInvoke((Action)ProcessReflectionQueue);
	}

	internal static void FlushReflectionQueue(IEnumerable<VICompilerService> compilerServices)
	{
		while (compilerServices.Any((VICompilerService compiler) => !compiler.IsSemanticAnalysisComplete))
		{
			Dispatcher reflectionDispatcher = AsyncRecord.GetReflectionDispatcher();
			bool flag = false;
			while (true)
			{
				AsyncRecord action = default;
				if (_reflectionQueue.Dequeue(reflectionDispatcher, ref action))
				{
					break;
				}
				if (action.Compiler.ReflectDFIR(action))
				{
					flag = true;
				}
			}
			if (!flag)
			{
				Thread.Sleep(0);
			}
		}
	}

	private static IEnumerable<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument> GetVIsThatMustBePregenerated(NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument vi)
	{
		vi.TransactionManager.AcquireBackgroundReadLock();
		List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument> result = (from NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument t in from NationalInstruments.LabVIEW.VI.SourceModel.MethodCall t in from t in vi.BlockDiagram.GetDescendantsBreadthFirst(null)
					where t is NationalInstruments.LabVIEW.VI.SourceModel.MethodCall
					select t
				select t.SelectedMethod into t
				where t is NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument
				select t
			where t.Name.Leaf.Contains("X3Placeholder_2A058539-ED76-4476-93FE-CCE8AA559C5A_DataLogMaster")
			select t).Distinct().ToList();
		vi.TransactionManager.ReleaseBackgroundReadLock();
		return result;
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Ignore all type propagation exceptions for now because most things will fail to type prop and this is not fatal.")]
	private void AnalyzeDFIR(AsyncRecord action)
	{
		NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument virtualInstrument = VirtualInstrument;
		if (virtualInstrument == null)
		{
			return;
		}
		IEnumerable<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument> vIsThatMustBePregenerated = GetVIsThatMustBePregenerated(virtualInstrument);
		foreach (NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument item in vIsThatMustBePregenerated)
		{
			item.TransactionManager.AcquireBackgroundReadLock();
			DFIRBuilder dFIRBuilder = new DFIRBuilder();
			try
			{
				dFIRBuilder.VisitVirtualInstrument(item);
			}
			finally
			{
				item.TransactionManager.ReleaseBackgroundReadLock();
			}
		}
		virtualInstrument.TransactionManager.AcquireBackgroundReadLock();
		if (action.AnalysisCounter == AnalysisCounter)
		{
			try
			{
				action.Builder = new DFIRBuilder();
				action.Builder.VisitVirtualInstrument(virtualInstrument);
			}
			catch (Exception exception)
			{
				action.Exception = exception;
			}
			finally
			{
				virtualInstrument.TransactionManager.ReleaseBackgroundReadLock();
			}
			if (action.Exception == null)
			{
				try
				{
					action.TypeProp = new SemanticAnalyzer(action.Builder.DFIRVI, _targetServices.CompileTarget);
					action.TypeProp.CheckSemantics();
				}
				catch (Exception exception2)
				{
					action.Exception = exception2;
				}
			}
			EnqueueReflection(action);
		}
		else
		{
			virtualInstrument.TransactionManager.ReleaseBackgroundReadLock();
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Ignore all type propagation exceptions for now because most things will fail to type prop and this is not fatal.")]
	private bool ReflectDFIR(AsyncRecord action)
	{
		NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument virtualInstrument = VirtualInstrument;
		if (action.AnalysisCounter == AnalysisCounter)
		{
			ITransactionManager transactionManager = action.Compiler.VirtualInstrument.TransactionManager;
			if (transactionManager != null && transactionManager.IsTransactionStarted)
			{
				if (action.Compiler._lastAnalysisStarted == action.Compiler.AnalysisCounter)
				{
					action.Compiler.ScheduleSemanticAnalysis();
				}
			}
			else if (action.Exception == null)
			{
				try
				{
					using (IActiveTransaction activeTransaction = virtualInstrument.TransactionManager.BeginTransaction("Semantic Analysis", TransactionPurpose.NonUser))
					{
						activeTransaction.AddTag(new BasicTag("SemanticAnalysisTransaction"));
						SemanticAnalysisReflectionVisitor semanticAnalysisReflectionVisitor = new SemanticAnalysisReflectionVisitor(virtualInstrument, action.Builder.Map, action.TypeProp);
						semanticAnalysisReflectionVisitor.VisitVirtualInstrument(virtualInstrument);
						CheckLinkingValidity(virtualInstrument);
						bool flag = !CheckRecursionValidity();
						bool flag2 = action.TypeProp.AnyErrors() || flag;
						bool? isSemanticallyValid = virtualInstrument.IsSemanticallyValid;
						virtualInstrument.IsSemanticallyValid = !flag2;
						if (!isSemanticallyValid.HasValue || isSemanticallyValid.Value == flag2)
						{
							NotifyVIsOfSemanticChanges(virtualInstrument);
						}
						activeTransaction.Commit();
					}
					action.Compiler._analyzedDFIR = action.Builder.DFIRVI;
				}
				catch (Exception exception)
				{
					action.Exception = exception;
				}
			}
			if (action.Exception != null)
			{
				virtualInstrument.MessageScope.AllMessages.ClearByCategory(SemanticAnalysisReflectionVisitor.TypePropCategoryString);
				string text = "Semantic analysis failed to complete. The VI has become corrupt.\nTry undoing or deleting your most recent changes.";
				virtualInstrument.Messages.Add(new Message(virtualInstrument, MessageSeverity.Error, SemanticAnalysisReflectionVisitor.TypePropCategoryString, 0, text));
			}
			CommandManager.InvalidateRequerySuggested();
			_lastAnalysisCompleted = AnalysisCounter;
			return true;
		}
		return false;
	}

	private void SourceFileTransactionOccurred(object sender, TransactionEventArgs e)
	{
		if (AssociatedItem.Project.IsClosed || e.Scope != TransactionScope.Outer || e.TransactionInfo.GetTag("SemanticAnalysisTransaction") != null || e.TransactionInfo.Purpose == TransactionPurpose.UserNonDirtying)
		{
			return;
		}
		IEnumerable<TransactionItem> source = e.Transactions.Where((TransactionItem transaction) => transaction.ParentTransaction.GetTag("ParseTransaction") == null && TransactionManager.IsSuccessfulReason(e.Reason) && ((transaction.Hints & TransactionHints.Semantic) == TransactionHints.Semantic || transaction.TargetElement is FrontPanel || ((Element)transaction.TargetElement).GetLogicalAncestors().OfType<FrontPanel>().Any()));
		if (!source.Any())
		{
			return;
		}
		IEnumerable<TransactionItem> source2 = source.Where((TransactionItem transaction) => (transaction.Hints & TransactionHints.Semantic) == TransactionHints.Semantic);
		if (source2.Any())
		{
			AnalysisCounter++;
			if (!_deferTypeProps)
			{
				ScheduleSemanticAnalysis();
			}
		}
		CompileCounter++;
	}

	private bool HasUnresolvedDependencies()
	{
		foreach (IQualifiedDependency allDependency in VirtualInstrument.File.MainDefinition.GetAllDependencies(QualifiedDependentDepths.All))
		{
			if (!allDependency.QualifiedObjects.Any())
			{
				return true;
			}
		}
		return false;
	}

	private void HandleExecutionStopped(object sender, ExecutionStoppedEventArgs e)
	{
		Host.Dispatcher.BeginInvoke((Action)(() =>
		{
			CommandManager.InvalidateRequerySuggested();
		}));
		IExecutionVI executionVI = (IExecutionVI)sender;
		if (executionVI.Exception != null)
		{
			string errorMessage = "The VI has been aborted due to an exception during execution." + CreateExceptionMessage(executionVI.Exception);
			Host.Dispatcher.BeginInvoke((Action)(() =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				NIMessageBox.Show(errorMessage);
			}));
		}
	}

	private void DisconnectExecutionVI()
	{
		if (ExecutionVI != null)
		{
			ExecutionVI.ExecutionStopped -= HandleExecutionStopped;
			ExecutionVI.Dispose();
			ExecutionVI = null;
		}
	}

	private bool CheckRecursionValidity()
	{
		NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument virtualInstrument = VirtualInstrument;
		List<List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument>> list = RecursiveFindCycles(virtualInstrument);
		int count = list.Count;
		bool[] array = new bool[count];
		List<RecursionMessage> list2 = new List<RecursionMessage>();
		foreach (Message item in virtualInstrument.Messages.Where((Message d) => d.Category == _RecursionMessageCategoryString))
		{
			RecursionMessage recursionMessage = (RecursionMessage)item;
			int num = ListHelper.FindIndex(list, (List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument> c) => recursionMessage.Cycle.RotationallyEqual(c));
			if (num < 0)
			{
				list2.Add(recursionMessage);
			}
			else
			{
				array[num] = true;
			}
		}
		for (int num2 = 0; num2 < count; num2++)
		{
			if (array[num2])
			{
				continue;
			}
			List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument> list3 = list[num2];
			foreach (NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument item2 in list3)
			{
				item2.Messages.Add(new RecursionMessage(item2, MessageSeverity.Error, _RecursionMessageCategoryString, 0, list3, "A non-reentrant recursive cycle exists with the VIs: " + list3.RotationalToString(item2)));
				if (item2 != virtualInstrument && item2.IsSemanticallyValid == true)
				{
					item2.IsSemanticallyValid = false;
					NotifyVIsOfSemanticChanges(item2);
				}
			}
		}
		foreach (RecursionMessage item3 in list2)
		{
			foreach (NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument item4 in item3.Cycle)
			{
				MessageCollection messages = item4.Messages;
				foreach (Message item5 in messages.Where((Message d) => d.Category == _RecursionMessageCategoryString))
				{
					if (((RecursionMessage)item5).Cycle.RotationallyEqual(item3.Cycle))
					{
						messages.Remove(item5);
						if (!item4.MessageScope.AllMessages.Any((Message m) => (m.Category == SemanticAnalysisReflectionVisitor.TypePropCategoryString || m.Category == _RecursionMessageCategoryString) && m.Severity == MessageSeverity.Error))
						{
							item4.IsSemanticallyValid = true;
							NotifyVIsOfSemanticChanges(item4);
						}
						break;
					}
				}
			}
		}
		return count == 0;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private static bool CheckLinkingValidity(NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument vi)
	{
		SourceFile sourceFile = vi.File;
		List<SourceFile> list = new List<SourceFile>();
		List<QualifiedName> list2 = new List<QualifiedName>();
		ListSourceFileDependencies(vi, traverseEntireTree: false, list, list2);
		List<LinkingMessage> list3 = new List<LinkingMessage>(vi.Messages.Where((Message m) => m.Category == _LinkingMessageCategoryString && m.Code == _UnresolvedDependencyLinkingMessageCode).Cast<LinkingMessage>());
		bool[] array = new bool[list3.Count];
		List<LinkingMessage> list4 = new List<LinkingMessage>(vi.Messages.Where((Message m) => m.Category == _LinkingMessageCategoryString && m.Code == _SemanticallyInvalidDependencyLinkingMessageCode).Cast<LinkingMessage>());
		List<LinkingMessage> list5 = new List<LinkingMessage>();
		vi.MessageScope.AllMessages.ClearByCategory(_LinkingMessageCategoryString);
		bool flag = false;
		int num = 0;
		List<LinkingMessage> list6 = new List<LinkingMessage>();
		if (list2.Count > 0)
		{
			flag = true;
			foreach (QualifiedName missingVI in list2)
			{
				Predicate<LinkingMessage> match = (LinkingMessage m) => m.TargetName.Equals(missingVI);
				int num2 = ListHelper.FindIndex(list3, match);
				if (num2 >= 0)
				{
					vi.Messages.Add(list3[num2]);
					array[num2] = true;
					continue;
				}
				LinkingMessage item = new LinkingMessage(vi, MessageSeverity.Error, _LinkingMessageCategoryString, _UnresolvedDependencyLinkingMessageCode, sourceFile, missingVI, null, "Unresolvable or unloaded dependency: " + missingVI.ToString());
				vi.Messages.Add(item);
				list6.Add(item);
			}
		}
		foreach (SourceFile item3 in list.Skip(1))
		{
			NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument fileVI = (NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument)item3.MainDefinition;
			if (fileVI.IsSemanticallyValid != true)
			{
				int num3 = ListHelper.FindIndex(list4, (LinkingMessage m) => m.ReportingElement == fileVI);
				LinkingMessage item2;
				if (num3 < 0)
				{
					item2 = new LinkingMessage(fileVI, MessageSeverity.Error, _LinkingMessageCategoryString, _SemanticallyInvalidDependencyLinkingMessageCode, sourceFile, fileVI.Name, item3, "Error in dependent VI: " + fileVI.Name.ToString());
					list5.Add(item2);
				}
				else
				{
					item2 = list4[num3];
					num++;
				}
				vi.Messages.Add(item2);
				flag = true;
			}
		}
		foreach (SourceFile item4 in list.Skip(1))
		{
			NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument virtualInstrument = (NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument)item4.MainDefinition;
			foreach (LinkingMessage dependencyMessage in virtualInstrument.Messages.Where((Message m) => m.Category == _LinkingMessageCategoryString && ((LinkingMessage)m).TargetFile != sourceFile && ((LinkingMessage)m).ReportingFile != sourceFile).Cast<LinkingMessage>())
			{
				if (CollectionContainsLinkingMessage(vi.Messages, dependencyMessage))
				{
					continue;
				}
				vi.Messages.Add(dependencyMessage);
				if (dependencyMessage.Code == _SemanticallyInvalidDependencyLinkingMessageCode)
				{
					int num4 = list4.IndexOf(dependencyMessage);
					if (num4 < 0)
					{
						list5.Add(dependencyMessage);
					}
					else
					{
						num++;
					}
					continue;
				}
				int num5 = ListHelper.FindIndex(list3, (LinkingMessage m) => m.TargetName.Equals(dependencyMessage.TargetName));
				if (num5 >= 0)
				{
					array[num5] = true;
				}
				else
				{
					list6.Add(dependencyMessage);
				}
			}
		}
		bool flag2 = false;
		if (list5.Count > 0)
		{
			NotifyVIsOfLinkingChanges(vi, addMessage: true, list5);
		}
		if (list4.Count != num)
		{
			flag2 = true;
		}
		if (list6.Count > 0)
		{
			NotifyVIsOfLinkingChanges(vi, addMessage: true, list6);
		}
		if (list3.Count > 0)
		{
			List<LinkingMessage> list7 = new List<LinkingMessage>();
			for (int num6 = 0; num6 < list3.Count; num6++)
			{
				if (!array[num6])
				{
					LinkingMessage oldUnresolvedDependencyMessage = list3[num6];
					if (list.Any((SourceFile file) => file.MainDefinition.Name.Equals(oldUnresolvedDependencyMessage.TargetName.Leaf)))
					{
						list7.Add(oldUnresolvedDependencyMessage);
					}
					else
					{
						flag2 = true;
					}
				}
			}
			if (list7.Count > 0)
			{
				NotifyVIsOfLinkingChanges(vi, addMessage: false, list7);
			}
		}
		if (flag2)
		{
			foreach (IQualifiedDependency dependencySource in sourceFile.RootScope.GetDependencySources(vi))
			{
				NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument firstAncestorOfType = ((Element)dependencySource.Dependent).GetFirstAncestorOfType<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument>();
				if (firstAncestorOfType != null && firstAncestorOfType != vi)
				{
					CheckLinkingValidity(firstAncestorOfType);
				}
			}
		}
		return !flag;
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public static void ListSourceFileDependencies(NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument vi, bool traverseEntireTree, List<SourceFile> hierarchy, List<QualifiedName> unresolvedDependencies)
	{
		hierarchy.Add(vi.File);
		foreach (IQualifiedDependency externalDependency in vi.GetExternalDependencies(QualifiedDependentDepths.All))
		{
			IQualifiedObject qualifiedObject = externalDependency.QualifiedObjects.FirstOrDefault();
			if (qualifiedObject == null && !unresolvedDependencies.Contains(externalDependency.Name))
			{
				unresolvedDependencies.Add(externalDependency.Name);
			}
			else if (qualifiedObject is NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument virtualInstrument && !hierarchy.Contains(virtualInstrument.File))
			{
				if (traverseEntireTree)
				{
					ListSourceFileDependencies(virtualInstrument, traverseEntireTree, hierarchy, unresolvedDependencies);
				}
				else
				{
					hierarchy.Add(virtualInstrument.File);
				}
			}
		}
	}

	internal List<List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument>> RecursiveFindCycles(NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument startVI)
	{
		HashSet<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument> currentHierarchy = new HashSet<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument>();
		Dictionary<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument, List<List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument>>> dictionary = new Dictionary<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument, List<List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument>>>();
		RecursiveFindCyclesHelper(startVI, startVI, currentHierarchy, dictionary);
		List<List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument>> list = dictionary[startVI];
		if (!_targetServices.CompileTarget.IsRecursionSupported())
		{
			return list;
		}
		List<List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument>> list2 = new List<List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument>>();
		foreach (List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument> item in list)
		{
			bool flag = false;
			foreach (NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument item2 in item)
			{
				if (!item2.IsReentrant)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				list2.Add(item);
			}
		}
		return list2;
	}

	private void RecursiveFindCyclesHelper(NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument startVI, NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument currentVI, HashSet<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument> currentHierarchy, Dictionary<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument, List<List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument>>> viPathsBackToStart)
	{
		currentHierarchy.Add(currentVI);
		if (!viPathsBackToStart.TryGetValue(currentVI, out var value))
		{
			value = (viPathsBackToStart[currentVI] = new List<List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument>>());
		}
		foreach (IQualifiedObject allDependencyObject in currentVI.GetAllDependencyObjects(QualifiedDependentDepths.All))
		{
			if (!(allDependencyObject is NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument virtualInstrument))
			{
				continue;
			}
			if (startVI == virtualInstrument)
			{
				List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument> list2 = new List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument>();
				list2.Add(currentVI);
				value.Add(list2);
			}
			else
			{
				if (currentHierarchy.Contains(virtualInstrument))
				{
					continue;
				}
				if (!viPathsBackToStart.ContainsKey(virtualInstrument))
				{
					RecursiveFindCyclesHelper(startVI, virtualInstrument, currentHierarchy, viPathsBackToStart);
				}
				List<List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument>> list3 = viPathsBackToStart[virtualInstrument];
				if (list3 == null || list3.Count == 0)
				{
					continue;
				}
				foreach (List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument> item in list3)
				{
					List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument> list4 = new List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument>(item.Count + 1);
					list4.Add(currentVI);
					list4.AddRange(item);
					value.Add(list4);
				}
			}
		}
		currentHierarchy.Remove(currentVI);
	}

	private static List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument> FindAllVIsThatDependOnUs(NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument vi)
	{
		IQualifiedScope rootScope = vi.File.RootScope;
		List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument> list = new List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument>();
		Stack<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument> stack = new Stack<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument>();
		stack.Push(vi);
		while (stack.Count > 0)
		{
			NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument target = stack.Pop();
			foreach (IQualifiedDependency dependencySource in rootScope.GetDependencySources(target))
			{
				NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument firstAncestorOfType = ((Element)dependencySource.Dependent).GetFirstAncestorOfType<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument>();
				if (firstAncestorOfType != null && firstAncestorOfType != vi && !list.Contains(firstAncestorOfType))
				{
					list.Add(firstAncestorOfType);
					stack.Push(firstAncestorOfType);
				}
			}
		}
		return list;
	}

	private static void NotifyVIsOfSemanticChanges(NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument messagingVI)
	{
		SourceFile sourceFile = messagingVI.File;
		List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument> list = FindAllVIsThatDependOnUs(messagingVI);
		if (messagingVI.IsSemanticallyValid == true)
		{
			foreach (NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument item2 in list)
			{
				List<Message> list2 = new List<Message>(item2.Messages.Where((Message m) => m.Category == _LinkingMessageCategoryString && m.Code == _SemanticallyInvalidDependencyLinkingMessageCode && ((LinkingMessage)m).TargetFile == sourceFile));
				foreach (Message item3 in list2)
				{
					item2.Messages.Remove(item3);
				}
			}
			return;
		}
		LinkingMessage item = new LinkingMessage(messagingVI, MessageSeverity.Error, _LinkingMessageCategoryString, _SemanticallyInvalidDependencyLinkingMessageCode, sourceFile, messagingVI.Name, sourceFile, "Error in dependent VI: " + messagingVI.Name.ToString());
		foreach (NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument item4 in list)
		{
			List<Message> source = new List<Message>(item4.Messages.Where((Message m) => m.Category == _LinkingMessageCategoryString && m.Code == _SemanticallyInvalidDependencyLinkingMessageCode && ((LinkingMessage)m).TargetFile == sourceFile));
			if (!source.Any())
			{
				item4.Messages.Add(item);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private static bool CollectionContainsLinkingMessage(MessageCollection messageCollection, LinkingMessage messageToFind)
	{
		SourceFile targetFile = messageToFind.TargetFile;
		QualifiedName targetName = messageToFind.TargetName;
		int targetCode = messageToFind.Code;
		return messageCollection.Where((Message m) => m.Category == _LinkingMessageCategoryString && m.Code == targetCode && (m == messageToFind || (((LinkingMessage)m).TargetFile == targetFile && targetFile != null) || ((LinkingMessage)m).TargetName.Equals(targetName))).Any();
	}

	private static void NotifyVIsOfLinkingChanges(NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument vi, bool addMessage, IEnumerable<LinkingMessage> messagesToAddOrRemove)
	{
		messagesToAddOrRemove.VerifyArgumentIsNotNull("messagesToAddOrRemove");
		List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument> list = FindAllVIsThatDependOnUs(vi);
		if (addMessage)
		{
			foreach (NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument item in list)
			{
				MessageCollection messages = item.Messages;
				foreach (LinkingMessage item2 in messagesToAddOrRemove)
				{
					if (!CollectionContainsLinkingMessage(messages, item2) && !item.Name.Equals(item2.TargetName))
					{
						messages.Add(item2);
					}
				}
			}
			return;
		}
		foreach (NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument item3 in list)
		{
			foreach (LinkingMessage item4 in messagesToAddOrRemove)
			{
				item3.Messages.Remove(item4);
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM004:UseReturnValueInsteadOfSingleOutParameter", Justification = "TODO")]
	private void PopulateVIsFromSourceFiles(IList<SourceFile> sources, ref List<NationalInstruments.LabVIEW.DFIR.VirtualInstrument> dfirVIs, out List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument> vis)
	{
		vis = new List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument>(sources.Count);
		if (dfirVIs == null)
		{
			dfirVIs = new List<NationalInstruments.LabVIEW.DFIR.VirtualInstrument>(sources.Count);
			for (int i = 0; i < sources.Count; i++)
			{
				dfirVIs.Add(null);
			}
		}
		for (int j = 0; j < sources.Count; j++)
		{
			NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument virtualInstrument = (NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument)sources[j].MainDefinition;
			vis.Add(virtualInstrument);
			if (dfirVIs[j] != null)
			{
				continue;
			}
			NationalInstruments.LabVIEW.DFIR.VirtualInstrument virtualInstrument2 = CreateDFIRForVI(virtualInstrument);
			dfirVIs[j] = virtualInstrument2;
			bool semanticErrors = GetSemanticErrors(virtualInstrument2, out var analysisMessages);
			List<List<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument>> list = RecursiveFindCycles(virtualInstrument);
			bool flag = list.Count > 0;
			if (flag)
			{
				if (analysisMessages == null)
				{
					analysisMessages = new List<SemanticAnalysisNodeMessagePair>();
				}
				analysisMessages.Add(new SemanticAnalysisNodeMessagePair(virtualInstrument2, new SemanticUserMessage(NationalInstruments.LabVIEW.SemanticAnalysis.SemanticUserMessageSeverity.Error, SemanticUserMessageCategory.TypeOrSemantic, 0, "This VI is involved in a bad recursive cycle.")));
			}
			if (semanticErrors || flag)
			{
				throw new SemanticAnalysisException(virtualInstrument2, virtualInstrument2, analysisMessages, "We cannot compile the VI named " + virtualInstrument2.Name + "; Semantic analysis found errors in it.\nLook at the Messages window for more information.");
			}
		}
	}

	private bool GetSemanticErrors(NationalInstruments.LabVIEW.DFIR.VirtualInstrument dfirVI, out List<SemanticAnalysisNodeMessagePair> analysisMessages)
	{
		analysisMessages = null;
		SemanticAnalyzer semanticAnalyzer = new SemanticAnalyzer(dfirVI, _targetServices.CompileTarget);
		semanticAnalyzer.CheckSemantics();
		bool flag = semanticAnalyzer.AnyErrors();
		if (flag)
		{
			analysisMessages = semanticAnalyzer.ListAllNodeUserMessages(includeWarnings: false);
		}
		return flag;
	}

	private static NationalInstruments.LabVIEW.DFIR.VirtualInstrument CreateDFIRForVI(NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument vi)
	{
		DFIRBuilder dFIRBuilder = new DFIRBuilder();
		dFIRBuilder.VisitVirtualInstrument(vi);
		return dFIRBuilder.DFIRVI;
	}

	private static IList<SourceFile> ListSourceFileDependencies(NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument vi)
	{
		List<SourceFile> hierarchy = new List<SourceFile>();
		RecursiveListSourceFileDependencies(vi, ref hierarchy);
		return hierarchy;
	}

	private static void RecursiveListSourceFileDependencies(NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument vi, ref List<SourceFile> hierarchy)
	{
		hierarchy.Add(vi.File);
		foreach (IQualifiedDependency externalDependency in vi.GetExternalDependencies(QualifiedDependentDepths.All))
		{
			IQualifiedObject qualifiedObject = externalDependency.QualifiedObjects.FirstOrDefault();
			if (qualifiedObject is NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument virtualInstrument && !hierarchy.Contains(virtualInstrument.File))
			{
				RecursiveListSourceFileDependencies(virtualInstrument, ref hierarchy);
			}
		}
	}

	private static VICompilerService GetCompilerService(SourceFile file)
	{
		if (file == null || file.Envoy == null)
		{
			return null;
		}
		return file.Envoy.QueryService<IVICompilerService>().FirstOrDefault() as VICompilerService;
	}

	private ITargetCompilerServices GetTargetServices(SourceFile file)
	{
		if (file == null || file.Envoy == null)
		{
			return null;
		}
		return file.Envoy.FindTargetCompilerServices(Host);
	}

	public void Compile()
	{
		Compile(_targetServices);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Ignore all compilation exceptions. We will mark the VI as bad.")]
	public void Compile(ITargetCompilerServices targetServicesOverride)
	{
		if (SourceFile.TransactionManager.IsTransactionStarted)
		{
			DisconnectExecutionVI();
			return;
		}
		if (VirtualInstrument.File.Envoy.Project.LoadsPending)
		{
			DisconnectExecutionVI();
			return;
		}
		if (_lastCompileCompleted != _compileCounter || ExecutionVI == null)
		{
			IList<SourceFile> list = ListSourceFileDependencies(VirtualInstrument);
			if (VirtualInstrument.File.Envoy.Project.LoadsPending)
			{
				DisconnectExecutionVI();
				return;
			}
			IEnumerable<VICompilerService> enumerable = list.Select((SourceFile file) => GetCompilerService(file));
			FlushReflectionQueue(enumerable);
			if (!HasSourceErrors())
			{
				List<NationalInstruments.LabVIEW.DFIR.VirtualInstrument> dfirVIs = new List<NationalInstruments.LabVIEW.DFIR.VirtualInstrument>(list.Count);
				foreach (VICompilerService item in enumerable)
				{
					item._lastCompileCompleted = item._compileCounter;
					item.DisconnectExecutionVI();
					dfirVIs.Add(item._analyzedDFIR);
					item._analyzedDFIR = null;
				}
				try
				{
					PopulateVIsFromSourceFiles(list, ref dfirVIs, out var _);
					VICompileSpec compileSpec = new VICompileSpec(VirtualInstrument, targetServicesOverride.CompileTarget);
					IBuiltPackage package = targetServicesOverride.CompileTarget.Compile(compileSpec);
					IDeployedPackage deployedPackage = targetServicesOverride.DeployTarget.Deploy(package);
					foreach (VICompilerService item2 in enumerable)
					{
						IExecutionVI executionVI = (item2.ExecutionVI = targetServicesOverride.ExecutionTarget.GetVI(deployedPackage, item2.VirtualInstrument.Name.ToString()));
						if (executionVI != null)
						{
							IDataContext vIDataContext = item2.VIDataContext;
							item2.VIDataContext = executionVI.GetDataContext();
							if (vIDataContext != null && VirtualInstrument.IsReserved)
							{
								item2.VIDataContext.CopyMatchingFrom(vIDataContext);
							}
							else
							{
								item2.VIDataContext.CopyMatchingFrom(VirtualInstrument.GetCurrentDataSet());
							}
						}
					}
					if (ExecutionVI != null)
					{
						ExecutionVI.ExecutionStopped += HandleExecutionStopped;
					}
				}
				catch (Exception)
				{
					DisconnectExecutionVI();
					string text = "Compilation failed to complete. The VI has become corrupt.\nTry undoing or deleting your most recent changes.";
					VirtualInstrument.Messages.Add(new Message(VirtualInstrument, MessageSeverity.Error, SemanticAnalysisReflectionVisitor.TypePropCategoryString, 0, text));
				}
			}
		}
		if (VIDataContext == null && ExecutionVI != null)
		{
			VIDataContext = ExecutionVI.GetDataContext();
		}
	}

	private static string CreateExceptionMessage(Exception exception)
	{
		StringBuilder stringBuilder = new StringBuilder("\n\nException: ");
		if (exception.Message.Length == 0)
		{
			stringBuilder.Append(exception.GetType().Name);
		}
		else
		{
			stringBuilder.Append(exception.Message);
		}
		while (exception.InnerException != null)
		{
			exception = exception.InnerException;
			stringBuilder.AppendLine().Append("Inner exception: ");
			if (exception.Message.Length == 0)
			{
				stringBuilder.Append(exception.GetType().Name);
			}
			else
			{
				stringBuilder.Append(exception.Message);
			}
		}
		stringBuilder.AppendLine().Append(exception.StackTrace);
		return stringBuilder.ToString();
	}

	public void StartRun()
	{
		ExecutionVI.StartRun(VIDataContext);
	}

	public bool HasSourceErrors()
	{
		if (SourceFile == null)
		{
			return false;
		}
		if (_deferTypeProps && !IsSemanticAnalysisComplete)
		{
			if (VirtualInstrument.Messages.Count == 0)
			{
				VirtualInstrument.Messages.Add(new Message(VirtualInstrument, MessageSeverity.Error, SemanticAnalysisReflectionVisitor.TypePropCategoryString, 0, "Load is not complete."));
			}
			return true;
		}
		if (!VirtualInstrument.IsSemanticallyValid.HasValue)
		{
			if (VirtualInstrument.Messages.Count == 0)
			{
				VirtualInstrument.Messages.Add(new Message(VirtualInstrument, MessageSeverity.Error, SemanticAnalysisReflectionVisitor.TypePropCategoryString, 0, "Type propagation has not occurred yet on this VI."));
			}
			return true;
		}
		if (SourceFile.AllMessages != null)
		{
			foreach (Message allMessage in SourceFile.AllMessages)
			{
				if (allMessage.Severity == MessageSeverity.Error)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void IncrementCompileCounter()
	{
		CompileCounter++;
	}

	private void RegenerateDFIRIfNeeded()
	{
		if (_analyzedDFIR == null && _lastAnalysisStarted == AnalysisCounter && !_deferTypeProps)
		{
			AnalysisCounter++;
			ScheduleSemanticAnalysis();
		}
	}

	public void ShowRuntimePanelWindow()
	{
	}

	public void EditorAttached()
	{
		if (!_deferTypeProps)
		{
			ScheduleSemanticAnalysisIfNeeded();
		}
	}

	protected void OnPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	internal static void Reserve(NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument virtualInnstrument, bool activated)
	{
		foreach (SourceFile item in ListSourceFileDependencies(virtualInnstrument))
		{
			GetCompilerService(item).ReservedCount += (activated ? 1 : (-1));
		}
	}

	private void ReEvaluateLock()
	{
		LockModel = ReservedCount > 0;
	}
}
