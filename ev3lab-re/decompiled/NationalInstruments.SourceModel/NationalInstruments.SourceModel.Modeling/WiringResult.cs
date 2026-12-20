using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling;

public class WiringResult
{
	private IEnumerable<WireJoint> _joints;

	private IEnumerable<Mapping<WireJoint>> _mappings;

	private List<SingleWireResult> _singleResults;

	private static WiringResult _empty;

	public static WiringResult Empty
	{
		get
		{
			if (_empty == null)
			{
				_empty = new WiringResult();
			}
			return _empty;
		}
	}

	public IList<SingleWireResult> SingleResults => _singleResults;

	public IEnumerable<WireJoint> Joints => _joints;

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IEnumerable<Mapping<WireJoint>> Mappings => _mappings;

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public WiringResult(IEnumerable<WireJoint> joints, IEnumerable<Mapping<WireJoint>> mappings)
	{
		if (joints == null)
		{
			throw new ArgumentNullException("joints");
		}
		if (mappings == null)
		{
			throw new ArgumentNullException("joints");
		}
		_joints = joints;
		_mappings = mappings;
		_singleResults = ComputeSingleResults(joints);
	}

	private WiringResult()
	{
		_joints = Enumerable.Empty<WireJoint>();
		_mappings = Enumerable.Empty<Mapping<WireJoint>>();
		_singleResults = new List<SingleWireResult>();
	}

	public WireJoint Map(WireJoint joint)
	{
		IEnumerable<WireJoint> source = from m in _mappings
			where m.From == joint
			select m.To;
		if (source.Any())
		{
			return source.First();
		}
		return joint;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private List<SingleWireResult> ComputeSingleResults(IEnumerable<WireJoint> joints)
	{
		List<SingleWireResult> list = new List<SingleWireResult>();
		IEnumerator<WireJoint> enumerator = joints.GetEnumerator();
		if (!enumerator.MoveNext())
		{
			throw new InvalidOperationException("Each diagram must have at least 1 joint");
		}
		List<WireJoint> list2;
		while (true)
		{
			list2 = new List<WireJoint>();
			WireJoint current = enumerator.Current;
			list2.Add(current);
			if (!enumerator.MoveNext())
			{
				break;
			}
			WireJoint current2 = enumerator.Current;
			Wire wire = current.Wire;
			while (current2.Wire == wire)
			{
				list2.Add(current2);
				if (enumerator.MoveNext())
				{
					current2 = enumerator.Current;
					continue;
				}
				list.Add(MakeSingleResult(list2));
				return list;
			}
			list.Add(MakeSingleResult(list2));
			list2.Clear();
		}
		list.Add(MakeSingleResult(list2));
		return list;
	}

	private static SingleWireResult MakeSingleResult(List<WireJoint> diagramJoints)
	{
		WireJoint joint = diagramJoints[0];
		if (diagramJoints.Count == 1)
		{
			return new SingleWireResult(new List<WireJoint>(diagramJoints), SingleWireResultAction.Modify);
		}
		WireJoint joint2 = diagramJoints[diagramJoints.Count - 1];
		SingleWireResultAction action = SingleWireResultAction.Modify;
		if (IsNewTerminalJoint(joint) && IsNewTerminalJoint(joint2))
		{
			action = SingleWireResultAction.New;
		}
		return new SingleWireResult(new List<WireJoint>(diagramJoints), action);
	}

	private static bool IsNewTerminalJoint(WireJoint joint)
	{
		return joint.Purpose == WireJointPurpose.TerminalEnd;
	}
}
