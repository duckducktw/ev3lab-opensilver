using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.X3.X3VI.Design.ViewModel.Block;

public class CasePickerItemViewModel : ViewModelBase, IWeakEventListener
{
	public const string PatternPropertyName = "Pattern";

	public const string IsVisibleDiagramName = "IsVisibleDiagram";

	public const string FlatCaseFrameTopVariantPropertyName = "FlatCaseFrameTopVariant";

	public const string FlatCaseFrameBottomVariantPropertyName = "FlatCaseFrameBottomVariant";

	public const string FlatCaseFrameHitRectVariantPropertyName = "FlatCaseFrameHitRectVariant";

	public const string AboveNubResizableHeightPropertyName = "AboveNubResizableHeight";

	public const string TopThinHeightPropertyName = "TopThinHeight";

	public const string BottomThickHeightPropertyName = "BottomThickHeight";

	private const double TopBracketAboveNubHeight = 16.0;

	private const double NubHeight = 30.0;

	private const double BottomBracketBelowNubHeight = 14.0;

	private const double NonResizableAboveNubHeight = 65.0;

	private bool _isVisibleDiagram;

	private FlatCaseFrameTopVariant _flatCaseFrameTopVariant;

	private FlatCaseFrameBottomVariant _flatCaseFrameBottomVariant;

	private FlatCaseFrameHitRectVariant _flatCaseFrameHitRectVariant;

	private GridLength _aboveNubResizableHeight;

	private GridLength _topThinHeight;

	private GridLength _bottomThickHeight;

	public ConfigurableCaseDiagram Model { get; private set; }

	public CasePickerViewModel CasePickerViewModel { get; private set; }

	public ConfigurableCaseStructureViewModel CaseViewModel
	{
		get
		{
			if (CasePickerViewModel == null)
			{
				return null;
			}
			return CasePickerViewModel.CaseViewModel;
		}
	}

	public string Pattern => Model.Pattern;

	public bool IsVisibleDiagram
	{
		get
		{
			return _isVisibleDiagram;
		}
		private set
		{
			if (_isVisibleDiagram != value)
			{
				_isVisibleDiagram = value;
				RaisePropertyChanged("IsVisibleDiagram");
			}
		}
	}

	public ITransactionManager TransactionManager => Model.TransactionManager;

	public FlatCaseFrameTopVariant FlatCaseFrameTopVariant
	{
		get
		{
			return _flatCaseFrameTopVariant;
		}
		set
		{
			if (value != _flatCaseFrameTopVariant)
			{
				_flatCaseFrameTopVariant = value;
				RaisePropertyChanged("FlatCaseFrameTopVariant");
			}
		}
	}

	public FlatCaseFrameBottomVariant FlatCaseFrameBottomVariant
	{
		get
		{
			return _flatCaseFrameBottomVariant;
		}
		set
		{
			if (value != _flatCaseFrameBottomVariant)
			{
				_flatCaseFrameBottomVariant = value;
				RaisePropertyChanged("FlatCaseFrameBottomVariant");
			}
		}
	}

	public FlatCaseFrameHitRectVariant FlatCaseFrameHitRectVariant
	{
		get
		{
			return _flatCaseFrameHitRectVariant;
		}
		set
		{
			if (value != _flatCaseFrameHitRectVariant)
			{
				_flatCaseFrameHitRectVariant = value;
				RaisePropertyChanged("FlatCaseFrameHitRectVariant");
			}
		}
	}

	public GridLength AboveNubResizableHeight
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _aboveNubResizableHeight;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			if (!(_aboveNubResizableHeight == value))
			{
				_aboveNubResizableHeight = value;
				RaisePropertyChanged("AboveNubResizableHeight");
			}
		}
	}

	public GridLength TopThinHeight
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _topThinHeight;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			if (!(_topThinHeight == value))
			{
				_topThinHeight = value;
				RaisePropertyChanged("TopThinHeight");
			}
		}
	}

	public GridLength BottomThickHeight
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _bottomThickHeight;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			if (!(_bottomThickHeight == value))
			{
				_bottomThickHeight = value;
				RaisePropertyChanged("BottomThickHeight");
			}
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "d", Justification = "TODO")]
	public CasePickerItemViewModel(CasePickerViewModel p, ConfigurableCaseDiagram d)
	{
		CasePickerViewModel = p;
		Model = d;
		AddListenersAndInitialize();
	}

	private void AddListenersAndInitialize()
	{
		PropertyChangedEventManager.AddListener(Model.Structure, this, "SelectedCase");
		PropertyChangedEventManager.AddListener(Model, this, "Pattern");
		PropertyChangedEventManager.AddListener(Model.RightSequenceNode, this, "Bounds");
		RefreshIsVisibleDiagram();
		RefreshTerminalMargins();
	}

	private void RefreshIsVisibleDiagram()
	{
		if (Model.Structure is ConfigurableFlatCaseStructure)
		{
			IsVisibleDiagram = true;
		}
		else
		{
			IsVisibleDiagram = Model.Structure != null && Model.Structure.SelectedCase == Model;
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			string propertyName = ((PropertyChangedEventArgs)e).PropertyName;
			if (sender == Model.Structure && propertyName == "SelectedCase")
			{
				RefreshIsVisibleDiagram();
			}
			if (sender == Model && propertyName == "Pattern")
			{
				RaisePropertyChanged("Pattern");
			}
			if (sender == Model.RightSequenceNode && propertyName == "Bounds")
			{
				RefreshTerminalMargins();
			}
		}
		return true;
	}

	public void MakeDiagramActive()
	{
		Model.Structure.SelectedCase = Model;
	}

	public void MakeDiagramDefault()
	{
		using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Make diagram default", TransactionPurpose.User);
		Model.Structure.DefaultCase = Model;
		activeTransaction.Commit();
	}

	public void DeleteDiagram()
	{
		using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Delete diagram", TransactionPurpose.User);
		Model.Delete();
		activeTransaction.Commit();
	}

	public void SetPattern(string pattern)
	{
		using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("SetPattern", TransactionPurpose.NonUser);
		Model.Pattern = pattern;
		activeTransaction.Commit();
	}

	private FlatCaseFrameTopVariant GetRecomputedFlatCaseFrameTopVariant()
	{
		if (this == CasePickerViewModel.Items[0])
		{
			return FlatCaseFrameTopVariant.Thin;
		}
		if (this == CasePickerViewModel.Items[1])
		{
			return FlatCaseFrameTopVariant.Selector;
		}
		return FlatCaseFrameTopVariant.Thick;
	}

	private FlatCaseFrameBottomVariant GetRecomputedFlatCaseFrameBottomVariant()
	{
		if (this == CasePickerViewModel.Items[0])
		{
			return FlatCaseFrameBottomVariant.Selector;
		}
		if (this == CasePickerViewModel.Items[CasePickerViewModel.Items.Count - 1])
		{
			return FlatCaseFrameBottomVariant.Thin;
		}
		return FlatCaseFrameBottomVariant.Thick;
	}

	public FlatCaseFrameHitRectVariant GetRecomputedFlatCaseFrameHitRectVariant()
	{
		if (this == CasePickerViewModel.Items[0])
		{
			return FlatCaseFrameHitRectVariant.First;
		}
		if (this == CasePickerViewModel.Items[CasePickerViewModel.Items.Count - 1])
		{
			return FlatCaseFrameHitRectVariant.Last;
		}
		return FlatCaseFrameHitRectVariant.Middle;
	}

	internal void RefreshFlatCaseFrameVariant()
	{
		FlatCaseFrameTopVariant = GetRecomputedFlatCaseFrameTopVariant();
		FlatCaseFrameBottomVariant = GetRecomputedFlatCaseFrameBottomVariant();
		FlatCaseFrameHitRectVariant = GetRecomputedFlatCaseFrameHitRectVariant();
	}

	private void RefreshTerminalMargins()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(0.0, Model.RightSequenceNode.Top);
		double num2 = Math.Max(0.0, num - 16.0);
		double num3 = Math.Max(0.0, num + 30.0 + 14.0);
		double num4 = Math.Max(0.0, num - 65.0);
		TopThinHeight = new GridLength(num2);
		BottomThickHeight = new GridLength(num3);
		AboveNubResizableHeight = new GridLength(num4);
	}
}
