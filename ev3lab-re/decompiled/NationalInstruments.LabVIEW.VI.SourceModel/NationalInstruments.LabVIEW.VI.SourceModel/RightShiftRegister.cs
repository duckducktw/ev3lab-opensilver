using System;
using System.Linq;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class RightShiftRegister : SimpleTunnel
{
	private bool _deleting;

	public LeftShiftRegister LeftShiftRegister { get; set; }

	public override bool CanTrimCompositeWireJoint => false;

	public override bool RemoveOnDisconnected => false;

	public RightShiftRegister()
	{
		Docking = BorderNodeDocking.Right;
		PrimaryOuterTerminal.Direction = Direction.Output;
		PrimaryInnerTerminals.First().Direction = Direction.Input;
	}

	public void ConvertToTunnels()
	{
		if (Enumerable.Count(LeftShiftRegister.Terminals) > 2)
		{
			throw new InvalidOperationException("Cannot convert shift registers to tunnels when they have history.");
		}
		ConvertToTunnel(this);
		ConvertToTunnel(LeftShiftRegister);
		Delete();
	}

	protected static void ConvertToTunnel(BorderNode register)
	{
		if (!register.Terminals.Any((Terminal t) => t.Connected))
		{
			return;
		}
		Loop loop = register.Structure as Loop;
		LoopTunnel loopTunnel = loop.MakeSimpleTunnel<LoopTunnel>();
		loopTunnel.Left = register.Left;
		loopTunnel.Top = register.Top;
		foreach (Terminal terminal in register.Terminals)
		{
			if (terminal.Connected)
			{
				terminal.ConnectedTerminal.ConnectedTerminal = loopTunnel.GetPrimaryTerminal(terminal.Diagram);
			}
		}
	}

	public override void EnsureView()
	{
		if (Structure != null)
		{
			Left = Structure.Width - Width;
			Docking = BorderNodeDocking.Right;
			base.EnsureView();
			LeftShiftRegister.Top = Top;
			EnsureTerminals();
		}
	}

	protected override void OnDeleting()
	{
		if (!_deleting)
		{
			_deleting = true;
			base.OnDeleting();
			LeftShiftRegister.Delete();
			_deleting = false;
		}
	}

	protected override void OnChildInserted(Element child)
	{
		base.OnChildInserted(child);
		int num = Children.IndexOf(child);
		if (child is BorderNodeTerminal borderNodeTerminal)
		{
			if (num % 2 == 0)
			{
				borderNodeTerminal.Direction = Direction.Input;
				borderNodeTerminal.Role = BorderNodeTerminalRole.Outer;
			}
			else
			{
				borderNodeTerminal.Direction = Direction.Output;
				borderNodeTerminal.Role = BorderNodeTerminalRole.Inner;
			}
		}
	}

	private void EnsureTerminals()
	{
		PrimaryOuterTerminal.Direction = Direction.Output;
		PrimaryInnerTerminals.First().Direction = Direction.Input;
	}

	protected override void OnParse(ContentState oldState)
	{
		base.OnParse(oldState);
		EnsureTerminals();
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitRightShiftRegister(this);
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
}
