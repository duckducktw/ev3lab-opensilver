using System;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class ConfigurableWhileLoop : WhileLoop, ISlaveSequenceTerminals
{
	private const double BuiltInBufferFromTop = 41.0;

	private const double BuiltInBufferFromBottom = 15.0;

	private BuiltInConfigurableMethodCall _builtInMethodStopCondition;

	private BuiltInConfigurableMethodCall _builtInMethodLoopIndex;

	private NodeTerminal _sequenceInTerminal;

	private NodeTerminal _sequenceOutTerminal;

	private string _interruptName;

	public BuiltInConfigurableMethodCall BuiltInMethodStopCondition
	{
		get
		{
			return _builtInMethodStopCondition;
		}
		internal set
		{
			if (value != _builtInMethodStopCondition)
			{
				if (_builtInMethodStopCondition != null)
				{
					_builtInMethodStopCondition.Remove();
				}
				_builtInMethodStopCondition = value;
				if (_builtInMethodStopCondition != null)
				{
					NestedDiagram.Nodes.Add(value);
				}
			}
		}
	}

	public BuiltInConfigurableMethodCall BuiltInMethodLoopIndex
	{
		get
		{
			return _builtInMethodLoopIndex;
		}
		internal set
		{
			if (value != _builtInMethodLoopIndex)
			{
				if (_builtInMethodLoopIndex != null)
				{
					_builtInMethodLoopIndex.Remove();
				}
				_builtInMethodLoopIndex = value;
				if (_builtInMethodLoopIndex != null)
				{
					NestedDiagram.Nodes.Add(value);
				}
			}
		}
	}

	public double DiagramWidthBasedOnLoopWidth
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			double width = Width;
			Thickness outerBorderThickness = OuterBorderThickness;
			double num = width - outerBorderThickness.Left;
			Thickness outerBorderThickness2 = OuterBorderThickness;
			return num - outerBorderThickness2.Right;
		}
	}

	public NodeTerminal SequenceInTerminal
	{
		get
		{
			return _sequenceInTerminal;
		}
		set
		{
			if (value != _sequenceInTerminal)
			{
				_sequenceInTerminal = value;
				SlaveSequenceTerminalsToBuiltIns();
			}
		}
	}

	public NodeTerminal SequenceOutTerminal
	{
		get
		{
			return _sequenceOutTerminal;
		}
		set
		{
			if (value != _sequenceOutTerminal)
			{
				_sequenceOutTerminal = value;
				SlaveSequenceTerminalsToBuiltIns();
			}
		}
	}

	public string InterruptName
	{
		get
		{
			return _interruptName;
		}
		set
		{
			if (_interruptName != value)
			{
				string interruptName = _interruptName;
				_interruptName = value;
				TransactionRecruiter.EnlistPropertyItem(this, "InterruptName", interruptName, _interruptName, (string t, TransactionItemCallbackReason _) =>
				{
					_interruptName = t;
				}, TransactionHints.Semantic | TransactionHints.Visual);
			}
		}
	}

	public ConfigurableWhileLoop()
		: base(createBuiltIns: false)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		MinimumSize = new Size(182.0, 175.0);
		OuterBorderThickness = new Thickness(16.0, 10.0, 18.0, 3.0);
	}

	public override Tunnel MakeDefaultTunnel(Diagram startDiagram, Diagram endDiagram, Wire wire)
	{
		return MakeDefaultTunnelCore<ConfigurableLoopTunnel>(startDiagram, endDiagram, wire);
	}

	public override IBorderNodeGuide GetGuide(BorderNode borderNode)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		return new ConfigurableStructureGuide(new Rect(0.0, 0.0, Width, Height), OuterBorderThickness);
	}

	public void SnapBuiltInsToSides()
	{
		if (BuiltInMethodStopCondition != null)
		{
			BuiltInMethodStopCondition.Left = DiagramWidthBasedOnLoopWidth - BuiltInMethodStopCondition.Width;
			KeepAwayFromTopAndBottom(BuiltInMethodStopCondition);
		}
		if (BuiltInMethodLoopIndex != null)
		{
			BuiltInMethodLoopIndex.Left = 0.0;
			KeepAwayFromTopAndBottom(BuiltInMethodLoopIndex);
		}
	}

	private void SetTopKeepingAwayFromTopAndBottom(BuiltInConfigurableMethodCall builtIn, double desiredTop)
	{
		double val = Math.Max(desiredTop, 41.0);
		val = Math.Min(val, NestedDiagram.Height - builtIn.Height - 15.0);
		builtIn.Top = Math.Round(val);
	}

	private void KeepAwayFromTopAndBottom(BuiltInConfigurableMethodCall builtIn)
	{
		SetTopKeepingAwayFromTopAndBottom(builtIn, builtIn.Top);
	}

	public void SnapSidesToBuiltIns()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		double left = BuiltInMethodLoopIndex.Left;
		Rect bounds = BuiltInMethodStopCondition.Bounds;
		double num = bounds.Right - DiagramWidthBasedOnLoopWidth;
		Left += left;
		double width = Width;
		double val = left - num;
		double width2 = Width;
		Size minimumSize = MinimumSize;
		Width = width - Math.Min(val, width2 - minimumSize.Width);
		SnapBuiltInsToSides();
	}

	public void SlaveSequenceTerminalsToBuiltIns()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		NodeTerminal masterSequenceTerminal = GetMasterSequenceTerminal(this);
		if (masterSequenceTerminal != null)
		{
			Point val = masterSequenceTerminal.Node.TransformPoint(masterSequenceTerminal.ActualHotspot, NestedDiagram);
			double y = val.Y;
			Point val2 = masterSequenceTerminal.Node.TransformPoint(masterSequenceTerminal.ActualHotspot, Diagram);
			double y2 = val2.Y;
			if (SequenceInTerminal != null)
			{
				NodeTerminal sequenceInTerminal = SequenceInTerminal;
				double top = sequenceInTerminal.Top;
				Point point = SequenceInTerminal.HotspotDiagramPoint.Point;
				sequenceInTerminal.Top = top + (y2 - point.Y);
			}
			if (SequenceOutTerminal != null)
			{
				NodeTerminal sequenceOutTerminal = SequenceOutTerminal;
				double top2 = sequenceOutTerminal.Top;
				Point point2 = SequenceOutTerminal.HotspotDiagramPoint.Point;
				sequenceOutTerminal.Top = top2 + (y2 - point2.Y);
				SequenceOutTerminal.Left = Width - SequenceOutTerminal.Width;
			}
			if (BuiltInMethodStopCondition != null)
			{
				double num = BuiltInMethodStopCondition.Top + y;
				Point point3 = BuiltInMethodStopCondition.SequenceInTerminal.HotspotDiagramPoint.Point;
				double desiredTop = num - point3.Y;
				SetTopKeepingAwayFromTopAndBottom(BuiltInMethodStopCondition, desiredTop);
			}
		}
	}

	public override bool CheckModel(ValidationContext context)
	{
		ConfigurableMethodCall.ValidateSequenceTerminalPositioning(context, this, SequenceInTerminal, SequenceOutTerminal);
		return base.CheckModel(context);
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitConfigurableWhileLoop(this);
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

	public NodeTerminal GetMasterSequenceTerminal(Node n)
	{
		if (BuiltInMethodLoopIndex != null)
		{
			return BuiltInMethodLoopIndex.SequenceOutTerminal;
		}
		return null;
	}
}
