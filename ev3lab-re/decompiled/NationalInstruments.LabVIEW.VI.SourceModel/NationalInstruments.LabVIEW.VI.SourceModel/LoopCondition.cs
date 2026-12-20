using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class LoopCondition : LoopBuiltIn, ICreateControls, ICreateDiagramContentFromTerminal
{
	internal const string TerminalNameForStop = "Stop";

	internal const string TerminalNameForContinue = "Continue";

	private static readonly TerminalGeometry _sharedTerminalGeometry = new TerminalGeometry(0.0, 0.0, 14.0, 14.0, 0.0, 0.5);

	private bool _continueIfTrue;

	public bool ContinueIfTrue
	{
		get
		{
			return _continueIfTrue;
		}
		set
		{
			if (ContinueIfTrue != value)
			{
				_continueIfTrue = value;
				Terminals.Single().Name = (_continueIfTrue ? "Continue" : "Stop");
				TransactionRecruiter.EnlistPropertyItem(this, "ContinueIfTrue", !value, value, (bool f, TransactionItemCallbackReason _) =>
				{
					_continueIfTrue = f;
				}, TransactionHints.Semantic);
			}
		}
	}

	public bool StopIfTrue
	{
		get
		{
			return !ContinueIfTrue;
		}
		set
		{
			ContinueIfTrue = !value;
		}
	}

	public LoopCondition()
	{
		Width = 14.0;
		Height = 14.0;
		Terminals.Add(new NodeTerminal(Direction.Input, BuiltinDataType.Boolean, "Input", "Stop", _sharedTerminalGeometry));
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitLoopCondition(this);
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

	public override void OnPropertyChanged(string propertyName)
	{
		base.OnPropertyChanged(propertyName);
		if (propertyName == "ContinueIfTrue")
		{
			base.OnPropertyChanged("StopIfTrue");
		}
	}

	public static void MoveToDefaultLocation(Loop loop)
	{
		Diagram nestedDiagram = loop.NestedDiagram;
		if (loop.Condition != null)
		{
			loop.Condition.Top = nestedDiagram.Height - loop.Condition.Height - 7.0;
			loop.Condition.Left = nestedDiagram.Width - loop.Condition.Width - 7.0;
		}
	}

	public XamlElement CreateXamlElement(PaletteElementLeaf element, IDataType type, bool indicator, Element mergeLocation)
	{
		if (File != null && element != null && mergeLocation != null)
		{
			MergeScript script = MergeScript.FromString(element.Target, File.Host);
			MergeScriptResolver mergeScriptResolver = new MergeScriptResolver(script, File.Host);
			IActiveTransaction activeTransaction = mergeLocation.TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.User);
			MergeResult mergeResult = mergeScriptResolver.Merge(mergeLocation);
			XamlElement xamlElement = mergeResult.ElementsAdded.FirstOrDefault((Element e) => e is XamlElement) as XamlElement;
			if (xamlElement != null && StopIfTrue)
			{
				xamlElement.SetValueProperty(new PropertyIdentifier("Foreground"), Brushes.Red);
				xamlElement.SetValueProperty(PropertyIdentifier.Content, "Stop");
			}
			activeTransaction.Commit();
			return xamlElement;
		}
		return null;
	}

	public IEnumerable<PaletteElementLeaf> GetControlsForType(IDataType type, bool indicator)
	{
		if (type == BuiltinDataType.Boolean && !indicator)
		{
			if (!StopIfTrue)
			{
				return GetToggleButtonControls();
			}
			return GetStopButtonControls();
		}
		return new List<PaletteElementLeaf>();
	}

	public IEnumerable<PaletteElementLeaf> GetControlsForTerminal(Terminal terminal, bool indicator)
	{
		if (terminal == Terminals.First() && !indicator)
		{
			if (!StopIfTrue)
			{
				return GetToggleButtonControls();
			}
			return GetStopButtonControls();
		}
		return new List<PaletteElementLeaf>();
	}

	private IEnumerable<PaletteElementLeaf> GetStopButtonControls()
	{
		List<PaletteElementLeaf> list = new List<PaletteElementLeaf>();
		if (File != null)
		{
			DesignerPaletteController exportedValue = File.Host.CompositionContainer.GetExportedValue<DesignerPaletteController>();
			PaletteElementLeaf item = exportedValue.GetPaletteBase("Panel").GetPaletteElement("OKButton") as PaletteElementLeaf;
			list.Add(item);
		}
		return list;
	}

	private IEnumerable<PaletteElementLeaf> GetToggleButtonControls()
	{
		List<PaletteElementLeaf> list = new List<PaletteElementLeaf>();
		if (File != null)
		{
			DesignerPaletteController exportedValue = File.Host.CompositionContainer.GetExportedValue<DesignerPaletteController>();
			PaletteElementLeaf item = exportedValue.GetPaletteBase("Panel").GetPaletteElement("BoolCtrl7") as PaletteElementLeaf;
			list.Add(item);
		}
		return list;
	}

	public DataAccessor CreateDataAccessorFromTerminal(WireableTerminal terminal, bool input)
	{
		DataAccessor dataAccessor = DataAccessor.CreateFromTerminal(terminal, input);
		dataAccessor.DataItem.IsLatched = StopIfTrue;
		return dataAccessor;
	}
}
