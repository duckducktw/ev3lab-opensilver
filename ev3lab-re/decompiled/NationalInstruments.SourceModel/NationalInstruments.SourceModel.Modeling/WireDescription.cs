using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public class WireDescription : Content
{
	private readonly List<WireDescriptionOperation> _operations;

	private readonly Wire _wire;

	public bool CanCreateContext
	{
		get
		{
			if (_wire.Parent != null)
			{
				return _wire.Parent is Diagram;
			}
			return false;
		}
	}

	public Wire Wire => _wire;

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<WireDescriptionOperation> Operations => _operations;

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public WireDescription(Wire wire, List<WireDescriptionOperation> operations)
	{
		_wire = wire;
		_operations = operations;
	}

	public IWireDescriptionContext CreateContext()
	{
		return new DiagramWireDescriptionContext(_wire.Diagram);
	}

	public bool VerifyAllTerminatingTerminalsValidlySized(IWireDescriptionContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (_operations.Count == 0)
		{
			return false;
		}
		foreach (WireDescriptionOperation item in _operations.Where((WireDescriptionOperation j) => j.Code == WireDescriptionOpcode.Terminate))
		{
			if (!context.TryGetWireableTerminal(item.WireableId, item.TerminalId, out var terminal))
			{
				return false;
			}
			double num = terminal.Width * terminal.Height;
			if (num <= 0.0 || num > double.PositiveInfinity)
			{
				return false;
			}
		}
		return true;
	}

	public bool VerifyAllTerminatingNodesExist(IWireDescriptionContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (_operations.Count == 0)
		{
			return false;
		}
		foreach (WireDescriptionOperation item in _operations.Where((WireDescriptionOperation j) => j.Code == WireDescriptionOpcode.Terminate))
		{
			if (!context.TryGetWireableTerminal(item.WireableId, item.TerminalId, out var _))
			{
				return false;
			}
		}
		return true;
	}

	public bool TryConnectAndLayoutWire(IWireDescriptionContext context)
	{
		if (VerifyAllTerminatingTerminalsValidlySized(context))
		{
			ConnectWireWithoutLayout(context);
			LayoutWireJoints(context);
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	public LayoutWireJointsResult LayoutWireJoints(IWireDescriptionContext context)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		WireJoint wireJoint = null;
		Terminal terminal = null;
		LayoutWireJointsResult layoutWireJointsResult = LayoutWireJointsResult.WireIsGood;
		bool flag = false;
		foreach (WireDescriptionOperation operation in _operations)
		{
			switch (operation.Code)
			{
			case WireDescriptionOpcode.RelativeMove:
			{
				WireJoint wireJoint4 = null;
				Point val3 = new Point(wireJoint.X + operation.RelativeX, wireJoint.Y + operation.RelativeY);
				if (!context.ValidateSegment(wireJoint.Point, val3, wireJoint.WiringBehavior))
				{
					wireJoint4 = _wire.Joints.AddNew(wireJoint.Point, wireJoint);
					flag = true;
				}
				else
				{
					wireJoint4 = _wire.Joints.AddNew(val3, wireJoint);
				}
				wireJoint = wireJoint4;
				break;
			}
			case WireDescriptionOpcode.AbsoluteMove:
			{
				Point p2 = new Point(operation.AbsoluteX, operation.AbsoluteY);
				WireJoint wireJoint6 = null;
				if (wireJoint != null)
				{
					if (!context.ValidateSegment(wireJoint.Point, new Point(operation.AbsoluteX, operation.AbsoluteY), wireJoint.WiringBehavior))
					{
						wireJoint6 = _wire.Joints.AddNew(wireJoint.Point);
						flag = true;
					}
					else
					{
						wireJoint6 = _wire.Joints.AddNew(p2);
					}
					wireJoint6.Connect(wireJoint);
				}
				else
				{
					wireJoint6 = _wire.Joints.AddNew(p2);
				}
				wireJoint = wireJoint6;
				break;
			}
			case WireDescriptionOpcode.RelativeHorizontalMove:
			{
				Point val2 = new Point(wireJoint.X + operation.RelativeX, wireJoint.Y);
				WireJoint wireJoint3 = null;
				if (!context.ValidateSegment(wireJoint.Point, val2, wireJoint.WiringBehavior))
				{
					wireJoint3 = _wire.Joints.AddNew(wireJoint.Point, wireJoint);
					flag = true;
				}
				else
				{
					wireJoint3 = _wire.Joints.AddNew(val2, wireJoint);
				}
				wireJoint = wireJoint3;
				break;
			}
			case WireDescriptionOpcode.AbsoluteHorizontalMove:
			{
				Point val5 = new Point(operation.AbsoluteX, wireJoint.Y);
				WireJoint wireJoint7 = null;
				if (!context.ValidateSegment(wireJoint.Point, val5, wireJoint.WiringBehavior))
				{
					wireJoint7 = _wire.Joints.AddNew(wireJoint.Point, wireJoint);
					flag = true;
				}
				else
				{
					wireJoint7 = _wire.Joints.AddNew(val5, wireJoint);
				}
				wireJoint = wireJoint7;
				break;
			}
			case WireDescriptionOpcode.RelativeVerticalMove:
			{
				Point val6 = new Point(wireJoint.X, wireJoint.Y + operation.RelativeY);
				WireJoint wireJoint8 = null;
				if (!context.ValidateSegment(wireJoint.Point, val6, wireJoint.WiringBehavior))
				{
					wireJoint8 = _wire.Joints.AddNew(wireJoint.Point, wireJoint);
					flag = true;
				}
				else
				{
					wireJoint8 = _wire.Joints.AddNew(val6, wireJoint);
				}
				wireJoint = wireJoint8;
				break;
			}
			case WireDescriptionOpcode.AbsoluteVerticalMove:
			{
				Point val4 = new Point(wireJoint.X, operation.AbsoluteY);
				WireJoint wireJoint5 = null;
				if (!context.ValidateSegment(wireJoint.Point, val4, wireJoint.WiringBehavior))
				{
					wireJoint5 = _wire.Joints.AddNew(wireJoint.Point, wireJoint);
					flag = true;
				}
				else
				{
					wireJoint5 = _wire.Joints.AddNew(val4, wireJoint);
				}
				wireJoint = wireJoint5;
				break;
			}
			case WireDescriptionOpcode.Terminate:
			{
				WireableTerminal wireableTerminal = context.GetWireableTerminal(operation.WireableId, operation.TerminalId);
				Point val = wireableTerminal.TransformActualHotspot(wireableTerminal.Diagram);
				WireJoint wireJoint2;
				if (terminal == null)
				{
					terminal = wireableTerminal;
					wireJoint2 = _wire.Joints.AddNew(val);
					if (wireJoint != null)
					{
						wireJoint2.Connect(wireJoint);
					}
				}
				else
				{
					Point p = default;
					if (context.ValidateSegment(wireJoint.Point, val, wireJoint.WiringBehavior))
					{
						p = val;
					}
					else
					{
						double x = val.X;
						Point point = wireJoint.Point;
						double num = Math.Abs(x - point.X);
						double y = val.Y;
						Point point2 = wireJoint.Point;
						double num2 = Math.Abs(y - point2.Y);
						if (num < num2)
						{
							Point point3 = wireJoint.Point;
							p.X = point3.X;
							p.Y = val.Y;
						}
						else
						{
							p.X = val.X;
							Point point4 = wireJoint.Point;
							p.Y = point4.Y;
						}
						layoutWireJointsResult = LayoutWireJointsResult.WireNeedsStretching;
					}
					wireJoint2 = _wire.Joints.AddNew(p);
					wireJoint.Connect(wireJoint2);
				}
				wireableTerminal.ConnectedWireTerminal.Joint = wireJoint2;
				wireJoint = wireJoint2;
				break;
			}
			case WireDescriptionOpcode.Branch:
				wireJoint = _wire.Joints[operation.Branch];
				break;
			}
		}
		if (flag)
		{
			context.ShapeWire(_wire);
		}
		else
		{
			context.SimplifyWire(_wire);
			if (layoutWireJointsResult == LayoutWireJointsResult.WireNeedsStretching && context.ShapeWire(_wire))
			{
				layoutWireJointsResult = LayoutWireJointsResult.WireIsGood;
			}
		}
		return layoutWireJointsResult;
	}

	public void ConnectWireWithoutLayout(IWireDescriptionContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		foreach (WireDescriptionOperation item in _operations.Where((WireDescriptionOperation a) => a.Code == WireDescriptionOpcode.Terminate))
		{
			if (context.TryGetWireableTerminal(item.WireableId, item.TerminalId, out var terminal))
			{
				WireTerminal wireTerminal = _wire.WireTerminals.AddNew();
				wireTerminal.ConnectedWireableTerminal = terminal;
				continue;
			}
			throw new InvalidOperationException("Unexpectedly failed to find terminating node's terminal for wire parsing");
		}
	}

	public IEnumerable<WireableTerminal> GetValidTerminals(IWireDescriptionContext context)
	{
		foreach (WireDescriptionOperation action in _operations.Where((WireDescriptionOperation a) => a.Code == WireDescriptionOpcode.Terminate))
		{
			if (context.TryGetWireableTerminal(action.WireableId, action.TerminalId, out var terminal))
			{
				double area = terminal.Width * terminal.Height;
				if (area > 0.0 && area < double.PositiveInfinity)
				{
					yield return terminal;
				}
			}
		}
	}

	public IEnumerable<Terminal> GetExistingTerminals(IWireDescriptionContext context)
	{
		foreach (WireDescriptionOperation action in _operations.Where((WireDescriptionOperation a) => a.Code == WireDescriptionOpcode.Terminate))
		{
			if (context.TryGetWireableTerminal(action.WireableId, action.TerminalId, out var terminal))
			{
				yield return terminal;
			}
		}
	}
}
