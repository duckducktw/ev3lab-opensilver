using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class CaseStructure : Structure
{
	private CaseDiagram _selectedCase;

	private CaseDiagram _defaultCase;

	private int _selectedIndex = -1;

	public CaseSelector Selector { get; private set; }

	public virtual IDataType SelectorType
	{
		get
		{
			return Selector.PrimaryOuterTerminal.DataType;
		}
		set
		{
			Selector.PrimaryOuterTerminal.DataType = value;
		}
	}

	public override IEnumerable<NestedDiagram> VisibleNestedDiagrams
	{
		get
		{
			yield return _selectedCase;
		}
	}

	public override NestedDiagram PrimaryNestedDiagram => SelectedCase;

	public virtual CaseDiagram SelectedCase
	{
		get
		{
			if (_selectedCase == null)
			{
				_selectedCase = (CaseDiagram)NestedDiagrams[0];
				_selectedIndex = 0;
			}
			return _selectedCase;
		}
		set
		{
			if (value == null)
			{
				return;
			}
			CaseDiagram selectedCase = _selectedCase;
			_selectedCase = value;
			_selectedIndex = NestedDiagrams.IndexOf(value);
			if (TransactionManager == null || TransactionManager.IsTransactionStarted)
			{
				using (IActiveTransaction activeTransaction = ((TransactionManager == null) ? null : ((TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction) ? TransactionManager.BeginTransaction("SelectedCase", TransactionPurpose.NonUser) : null)))
				{
					TransactionRecruiter.EnlistPropertyItem(this, "SelectedCase", selectedCase, _selectedCase, (CaseDiagram v, TransactionItemCallbackReason _) =>
					{
						ValidateSelectedCase();
					}, TransactionHints.Visual);
					activeTransaction?.Commit();
					return;
				}
			}
			OnPropertyChanged("SelectedCase");
		}
	}

	public int SelectedIndex => NestedDiagrams.IndexOf(SelectedCase);

	public virtual bool PutDefaultInPattern => true;

	public CaseDiagram DefaultCase
	{
		get
		{
			return _defaultCase;
		}
		set
		{
			if (value == _defaultCase)
			{
				return;
			}
			CaseDiagram defaultCase = _defaultCase;
			_defaultCase = value;
			TransactionRecruiter.EnlistPropertyItem(this, "DefaultCase", defaultCase, _defaultCase, (CaseDiagram d, TransactionItemCallbackReason _) =>
			{
				_defaultCase = d;
			}, TransactionHints.Semantic);
			foreach (NestedDiagram nestedDiagram in NestedDiagrams)
			{
				TransactionRecruiter.EnlistPropertyChanged(nestedDiagram, "IsDefault");
			}
			if (PutDefaultInPattern)
			{
				if (defaultCase != null)
				{
					TransactionRecruiter.EnlistPropertyChanged(defaultCase, "Pattern");
				}
				if (_defaultCase != null)
				{
					TransactionRecruiter.EnlistPropertyChanged(_defaultCase, "Pattern");
				}
			}
		}
	}

	public CaseDiagram NextCase => GetNextNestedDiagram(SelectedCase, wrap: true) as CaseDiagram;

	public CaseDiagram PreviousCase => GetPreviousNestedDiagram(SelectedCase, wrap: true) as CaseDiagram;

	public Rect UserSelectorRect
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public CaseStructure()
		: this(createCaseSelector: true)
	{
	}

	protected CaseStructure(bool createCaseSelector)
	{
		if (createCaseSelector)
		{
			Selector = new CaseSelector();
			BorderNodes.Add(Selector);
			Terminals.AddAlias(Selector.PrimaryOuterTerminal);
		}
	}

	internal virtual void ValidateSelectedCase()
	{
		if (!NestedDiagrams.Contains(_selectedCase))
		{
			CaseDiagram caseDiagram = NestedDiagrams.Skip(_selectedIndex).FirstOrDefault() as CaseDiagram;
			if (caseDiagram == null)
			{
				caseDiagram = NestedDiagrams.LastOrDefault() as CaseDiagram;
			}
			_selectedCase = caseDiagram;
			_selectedIndex = NestedDiagrams.IndexOf(_selectedCase);
			OnPropertyChanged("SelectedCase");
		}
	}

	protected IEnumerable<Rect> GetAvoidRects(BorderNode borderNode)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		List<Rect> list = new List<Rect>();
		list.Add(UserSelectorRect);
		list.AddRange(BorderNodes.Where((BorderNode node) => node != borderNode).Select((BorderNode node) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return node.Bounds;
		}));
		return list;
	}

	public override IBorderNodeGuide GetGuide(BorderNode borderNode)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (borderNode is CaseSelector)
		{
			return new RectangleGuide(new Rect(0.0, 0.0, Width, Height), RectangleSides.Left, BorderNodeDocking.None, OuterBorderThickness, GetAvoidRects(borderNode));
		}
		return new RectangleGuide(new Rect(0.0, 0.0, Width, Height), RectangleSides.All, BorderNodeDocking.None, OuterBorderThickness, GetAvoidRects(borderNode));
	}

	public override Tunnel MakeDefaultTunnel(Diagram startDiagram, Diagram endDiagram, Wire wire)
	{
		return MakeDefaultTunnelCore<CaseTunnel>(startDiagram, endDiagram, wire);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "wire", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "No")]
	protected CaseTunnel MakeDefaultTunnelCore<T>(Diagram startDiagram, Diagram endDiagram, Wire wire) where T : CaseTunnel, new()
	{
		CaseTunnel caseTunnel = MakeTunnel<T>(RelatedDiagrams);
		caseTunnel.Multiplicity = BorderNodeMultiplicity.OneToMany;
		return caseTunnel;
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitCaseStructure(this);
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.After)
			{
				base.AcceptVisitor(visitor);
			}
		}
		else
		{
			base.AcceptVisitor(visitor);
		}
	}

	public override void EnsureView()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		CoreEnsureView();
		foreach (NestedDiagram nestedDiagram in NestedDiagrams)
		{
			Thickness outerBorderThickness = OuterBorderThickness;
			nestedDiagram.Left = outerBorderThickness.Left;
			Thickness outerBorderThickness2 = OuterBorderThickness;
			nestedDiagram.Top = outerBorderThickness2.Top;
			double width = Width;
			Thickness outerBorderThickness3 = OuterBorderThickness;
			double left = outerBorderThickness3.Left;
			Thickness outerBorderThickness4 = OuterBorderThickness;
			nestedDiagram.Width = width - (left + outerBorderThickness4.Right);
			double height = Height;
			Thickness outerBorderThickness5 = OuterBorderThickness;
			double top = outerBorderThickness5.Top;
			Thickness outerBorderThickness6 = OuterBorderThickness;
			nestedDiagram.Height = height - (top + outerBorderThickness6.Bottom);
		}
		if (SelectedCase == null && NestedDiagrams.Count > 0)
		{
			SelectedCase = (CaseDiagram)NestedDiagrams[0];
		}
	}

	protected void CoreEnsureView()
	{
		base.EnsureView();
	}

	public override bool CheckModel(ValidationContext context)
	{
		context.Assert(NestedDiagrams.Count > 0, "Must have at least one case diagram.");
		return base.CheckModel(context);
	}

	public void DeleteEmptyCases()
	{
		List<NestedDiagram> list = NestedDiagrams.Where((NestedDiagram d) => !d.Connectables.Any()).ToList();
		int num = 0;
		if (list.Count == NestedDiagrams.Count)
		{
			num = 1;
		}
		for (; num < list.Count; num++)
		{
			list[num].Delete();
		}
	}

	public override NestedDiagram CreateNestedDiagram()
	{
		return new CaseDiagram();
	}

	public override void OnPropertyChanged(string propertyName)
	{
		base.OnPropertyChanged(propertyName);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "diagram", Justification = "TODO")]
	internal void OnEveryDiagramRemoved(CaseDiagram diagram)
	{
		ValidateSelectedCase();
	}
}
