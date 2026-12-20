using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling;

public static class ICompositeWireJointExtensions
{
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public static IEnumerable<AdjacentOrderedPair<ICompositeWireJoint>> WalkCompositeJoints(this ICompositeWireJoint startJoint, ICompositeWireJoint skipJoint)
	{
		if (startJoint == null)
		{
			yield break;
		}
		ICompositeWireJoint previousJoint = null;
		List<AdjacentOrderedPair<ICompositeWireJoint>> walkedJoints = new List<AdjacentOrderedPair<ICompositeWireJoint>>();
		Stack<ICompositeWireJoint> pendingJoints = new Stack<ICompositeWireJoint>();
		pendingJoints.Push(startJoint);
		bool isBranchStart = false;
		bool checkForCycles = false;
		while (pendingJoints.Count > 0)
		{
			ICompositeWireJoint currentJoint = pendingJoints.Pop();
			bool singleAdjacent = currentJoint.AdjacentCompositeJoints.Count() == 1;
			AdjacentOrderedPair<ICompositeWireJoint> walkedJoint = new AdjacentOrderedPair<ICompositeWireJoint>(isCycle: checkForCycles && walkedJoints.Any((AdjacentOrderedPair<ICompositeWireJoint> w) => w.Current == currentJoint), didBranch: previousJoint != null && previousJoint.AdjacentCompositeJoints.Count() >= 3, current: currentJoint, previous: previousJoint, isBranch: isBranchStart, singleAdjacent: singleAdjacent);
			yield return walkedJoint;
			walkedJoints.Add(walkedJoint);
			isBranchStart = false;
			if (singleAdjacent && pendingJoints.Count > 0)
			{
				ICompositeWireJoint previousJoint2 = GetPreviousJoint(walkedJoints, currentJoint);
				while (previousJoint2 != null)
				{
					if (previousJoint2 == startJoint || (previousJoint2.AdjacentCompositeJoints.Count() > 2 && NotAllBranchesVisited(previousJoint2, walkedJoints)))
					{
						isBranchStart = true;
						break;
					}
					previousJoint2 = GetPreviousJoint(walkedJoints, previousJoint2);
					previousJoint = previousJoint2;
				}
				continue;
			}
			checkForCycles = checkForCycles || currentJoint.AdjacentCompositeJoints.Count() > 2;
			foreach (ICompositeWireJoint nextJoint in currentJoint.AdjacentCompositeJoints)
			{
				if (nextJoint != previousJoint && (skipJoint == null || skipJoint != nextJoint) && !walkedJoints.Any((AdjacentOrderedPair<ICompositeWireJoint> w) => w.Current == nextJoint))
				{
					pendingJoints.Push(nextJoint);
				}
			}
			previousJoint = currentJoint;
		}
	}

	private static ICompositeWireJoint GetPreviousJoint(List<AdjacentOrderedPair<ICompositeWireJoint>> walkedJoints, ICompositeWireJoint currentJoint)
	{
		return walkedJoints.First((AdjacentOrderedPair<ICompositeWireJoint> p) => p.Current == currentJoint).Previous;
	}

	private static bool NotAllBranchesVisited(ICompositeWireJoint joint, List<AdjacentOrderedPair<ICompositeWireJoint>> walkedJoints)
	{
		foreach (ICompositeWireJoint adjacentJoint in joint.AdjacentCompositeJoints)
		{
			Func<AdjacentOrderedPair<ICompositeWireJoint>, bool> predicate = (AdjacentOrderedPair<ICompositeWireJoint> p) => p.Current == adjacentJoint;
			if (!walkedJoints.Any(predicate))
			{
				return true;
			}
		}
		return false;
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public static IEnumerable<ICompositeWireJoint> GetPathBetweenCompositeJoints(this ICompositeWireJoint startJoint, ICompositeWireJoint endJoint, IEnumerable<AdjacentOrderedPair<ICompositeWireJoint>> pairsBetween)
	{
		List<ICompositeWireJoint> list = new List<ICompositeWireJoint>();
		if (startJoint == endJoint)
		{
			list.Add(startJoint);
			return list;
		}
		if (startJoint.AdjacentCompositeJoints.Contains(endJoint))
		{
			list.Add(startJoint);
			list.Add(endJoint);
			return list;
		}
		if (pairsBetween.Any())
		{
			AdjacentOrderedPair<ICompositeWireJoint> adjacentOrderedPair = null;
			foreach (AdjacentOrderedPair<ICompositeWireJoint> item in pairsBetween)
			{
				if (item.Current == endJoint)
				{
					adjacentOrderedPair = item;
					break;
				}
			}
			if (adjacentOrderedPair == null)
			{
				list.Reverse();
				return list;
			}
			while (adjacentOrderedPair.Current != startJoint)
			{
				list.Add(adjacentOrderedPair.Current);
				foreach (AdjacentOrderedPair<ICompositeWireJoint> item2 in pairsBetween)
				{
					if (item2.Current == adjacentOrderedPair.Previous)
					{
						adjacentOrderedPair = item2;
						break;
					}
				}
			}
			list.Add(adjacentOrderedPair.Current);
		}
		list.Reverse();
		return list;
	}
}
