using System.Linq;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class LoopTunnel : SimpleTunnel
{
	private bool _autoIndex;

	public Loop Loop => Structure as Loop;

	public bool AutoIndex
	{
		get
		{
			return _autoIndex;
		}
		set
		{
			if (_autoIndex != value)
			{
				bool autoIndex = _autoIndex;
				_autoIndex = value;
				TransactionRecruiter.EnlistPropertyItem(this, "AutoIndex", autoIndex, _autoIndex, (bool y, TransactionItemCallbackReason _) =>
				{
					_autoIndex = y;
				}, TransactionHints.Semantic);
			}
		}
	}

	public bool CanSetAutoIndex
	{
		get
		{
			if (!PrimaryOuterTerminal.DataType.IsArray)
			{
				return PrimaryOuterTerminal.Direction == Direction.Output;
			}
			return true;
		}
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitLoopTunnel(this);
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

	public void ConvertToShiftRegister()
	{
		Loop loop = Structure as Loop;
		RightShiftRegister rightShiftRegister = loop.MakeShiftRegisters();
		BorderNode borderNode = rightShiftRegister.LeftShiftRegister;
		rightShiftRegister.Top = Top;
		rightShiftRegister.EnsureDocking();
		if (PrimaryOuterTerminal.Direction == Direction.Output)
		{
			borderNode = rightShiftRegister;
		}
		RootDiagram rootDiagram = AncestorDiagram.RootDiagram;
		foreach (BorderNodeTerminal item in BorderNodeTerminals.Where((BorderNodeTerminal t) => t.Connected))
		{
			WireTerminal connectedWireTerminal = item.ConnectedWireTerminal;
			_ = connectedWireTerminal.Joint;
			item.ConnectedWireTerminal = null;
			BorderNodeTerminal primaryTerminal = borderNode.GetPrimaryTerminal(item.Diagram);
			rootDiagram.WireBetween(connectedWireTerminal.Joint, primaryTerminal);
		}
		Delete();
	}
}
