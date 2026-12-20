using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("Microsoft.Maintainability", "CA1501:AvoidExcessiveInheritance", Justification = "TODO")]
public class Tunnel : BorderNode, ICompositeWireJoint
{
	public virtual IDataType DataType
	{
		get
		{
			Terminal terminal = Terminals.FirstOrDefault();
			if (terminal != null)
			{
				return terminal.DataType;
			}
			return BuiltinDataType.Void;
		}
	}

	public BorderNodeTerminal OuterTerminal => PrimaryOuterTerminal;

	protected virtual double InnerTerminalScaleFactor => 0.5;

	private double OuterTerminalScaleFactor => 1.0 - InnerTerminalScaleFactor;

	public IEnumerable<ICompositeWireJoint> AdjacentCompositeJoints => (from t in BorderNodeTerminals
		where t.Connected
		select t.ConnectedWireTerminal.Joint).Cast<ICompositeWireJoint>();

	public Wire ElementalWire => null;

	public bool IsCompositeBranch => BorderNodeTerminals.Where((BorderNodeTerminal t) => t.Connected).Count() > 2;

	public bool IsCompositeDangling => BorderNodeTerminals.Where((BorderNodeTerminal t) => t.Connected).Count() == 1;

	public virtual bool CanTrimCompositeWireJoint => true;

	public override bool CheckModel(ValidationContext context)
	{
		return base.CheckModel(context);
	}

	public override void EnsureView()
	{
		base.EnsureView();
		ArrangeTerminals();
	}

	protected virtual void ArrangeTerminals()
	{
		if (Relationship == BorderNodeRelationship.AncestorToDescendant && Multiplicity == BorderNodeMultiplicity.OneToMany)
		{
			foreach (BorderNodeTerminal primaryInnerTerminal in PrimaryInnerTerminals)
			{
				SetInnerTerminalGeometry(Docking, primaryInnerTerminal);
			}
			SetOuterTerminalGeometry(Docking, PrimaryOuterTerminal);
		}
		else if (Relationship == BorderNodeRelationship.AncestorToDescendant && Multiplicity == BorderNodeMultiplicity.OneToOne)
		{
			SetInnerTerminalGeometry(Docking, PrimaryInnerTerminals.First());
			SetOuterTerminalGeometry(Docking, PrimaryOuterTerminal);
		}
		else
		{
			if (Relationship != BorderNodeRelationship.SiblingToSibling || Multiplicity != BorderNodeMultiplicity.OneToOne)
			{
				return;
			}
			if (Docking == BorderNodeDocking.VerticalSplitter)
			{
				BorderNodeTerminal borderNodeTerminal;
				BorderNodeTerminal borderNodeTerminal2;
				if (Terminals[0].Diagram.Left <= Terminals[1].Diagram.Left)
				{
					borderNodeTerminal = BorderNodeTerminals[0];
					borderNodeTerminal2 = BorderNodeTerminals[1];
				}
				else
				{
					borderNodeTerminal = BorderNodeTerminals[1];
					borderNodeTerminal2 = BorderNodeTerminals[0];
				}
				borderNodeTerminal.Left = 0.0;
				borderNodeTerminal.Top = 0.0;
				borderNodeTerminal.Width = Width / 2.0;
				borderNodeTerminal.Height = Height;
				borderNodeTerminal.RelativeHotspotX = 0.0;
				borderNodeTerminal.RelativeHotspotY = 0.5;
				borderNodeTerminal2.Left = Width / 2.0;
				borderNodeTerminal2.Top = 0.0;
				borderNodeTerminal2.Width = Width / 2.0;
				borderNodeTerminal2.Height = Height;
				borderNodeTerminal2.RelativeHotspotX = 1.0;
				borderNodeTerminal2.RelativeHotspotY = 0.5;
			}
			else if (Docking == BorderNodeDocking.HorizontalSplitter)
			{
				BorderNodeTerminal borderNodeTerminal3;
				BorderNodeTerminal borderNodeTerminal4;
				if (BorderNodeTerminals[0].Diagram.Top <= BorderNodeTerminals[1].Diagram.Top)
				{
					borderNodeTerminal3 = BorderNodeTerminals[0];
					borderNodeTerminal4 = BorderNodeTerminals[1];
				}
				else
				{
					borderNodeTerminal3 = BorderNodeTerminals[1];
					borderNodeTerminal4 = BorderNodeTerminals[0];
				}
				borderNodeTerminal3.Left = 0.0;
				borderNodeTerminal3.Top = 0.0;
				borderNodeTerminal3.Width = Width;
				borderNodeTerminal3.Height = Height / 2.0;
				borderNodeTerminal3.RelativeHotspotX = 0.5;
				borderNodeTerminal3.RelativeHotspotY = 0.0;
				borderNodeTerminal4.Left = 0.0;
				borderNodeTerminal4.Top = Height / 2.0;
				borderNodeTerminal4.Width = Width;
				borderNodeTerminal4.Height = Height / 2.0;
				borderNodeTerminal4.RelativeHotspotX = 0.5;
				borderNodeTerminal4.RelativeHotspotY = 1.0;
			}
		}
	}

	private void SetOuterTerminalGeometry(BorderNodeDocking docking, BorderNodeTerminal terminal)
	{
		switch (docking)
		{
		case BorderNodeDocking.Left:
			terminal.Left = 0.0;
			terminal.Top = 0.0;
			terminal.Width = Width * OuterTerminalScaleFactor;
			terminal.Height = Height;
			terminal.RelativeHotspotX = 0.0;
			terminal.RelativeHotspotY = 0.5;
			break;
		case BorderNodeDocking.Top:
			terminal.Left = 0.0;
			terminal.Top = 0.0;
			terminal.Width = Width;
			terminal.Height = Height * OuterTerminalScaleFactor;
			terminal.RelativeHotspotX = 0.5;
			terminal.RelativeHotspotY = 0.0;
			break;
		case BorderNodeDocking.Right:
			terminal.Left = Width * (1.0 - OuterTerminalScaleFactor);
			terminal.Top = 0.0;
			terminal.Width = Width * OuterTerminalScaleFactor;
			terminal.Height = Height;
			terminal.RelativeHotspotX = 1.0;
			terminal.RelativeHotspotY = 0.5;
			break;
		case BorderNodeDocking.Bottom:
			terminal.Left = 0.0;
			terminal.Top = Height * (1.0 - OuterTerminalScaleFactor);
			terminal.Width = Width;
			terminal.Height = Height * OuterTerminalScaleFactor;
			terminal.RelativeHotspotX = 0.5;
			terminal.RelativeHotspotY = 1.0;
			break;
		}
	}

	private void SetInnerTerminalGeometry(BorderNodeDocking docking, BorderNodeTerminal terminal)
	{
		switch (docking)
		{
		case BorderNodeDocking.Left:
			terminal.Left = Width * (1.0 - InnerTerminalScaleFactor);
			terminal.Top = 0.0;
			terminal.Width = Width * InnerTerminalScaleFactor;
			terminal.Height = Height;
			terminal.RelativeHotspotX = 1.0;
			terminal.RelativeHotspotY = 0.5;
			break;
		case BorderNodeDocking.Top:
			terminal.Left = 0.0;
			terminal.Top = Height * (1.0 - InnerTerminalScaleFactor);
			terminal.Width = Width;
			terminal.Height = Height * InnerTerminalScaleFactor;
			terminal.RelativeHotspotX = 0.5;
			terminal.RelativeHotspotY = 1.0;
			break;
		case BorderNodeDocking.Right:
			terminal.Left = 0.0;
			terminal.Top = 0.0;
			terminal.Width = Width * InnerTerminalScaleFactor;
			terminal.Height = Height;
			terminal.RelativeHotspotX = 0.0;
			terminal.RelativeHotspotY = 0.5;
			break;
		case BorderNodeDocking.Bottom:
			terminal.Left = 0.0;
			terminal.Top = 0.0;
			terminal.Width = Width;
			terminal.Height = Height * InnerTerminalScaleFactor;
			terminal.RelativeHotspotX = 0.5;
			terminal.RelativeHotspotY = 0.0;
			break;
		}
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor.BaseCalling == ElementVisitorBaseCalling.Before)
		{
			base.AcceptVisitor(visitor);
		}
		visitor.VisitTunnel(this);
		if (visitor.BaseCalling == ElementVisitorBaseCalling.After)
		{
			base.AcceptVisitor(visitor);
		}
	}

	public IWiringStart GetWiringStart(Diagram diagram)
	{
		return BorderNodeTerminals.FirstOrDefault((BorderNodeTerminal t) => t.Diagram == diagram);
	}

	public void TrimCompositeWireJoint()
	{
		if (RemoveOnDisconnected)
		{
			Delete();
		}
		else
		{
			Disconnect();
		}
	}
}
