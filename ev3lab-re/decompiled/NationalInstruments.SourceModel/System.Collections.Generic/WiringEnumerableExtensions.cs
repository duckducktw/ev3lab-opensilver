using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.Modeling;

namespace System.Collections.Generic;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public static class WiringEnumerableExtensions
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "wireables", Justification = "TODO")]
	public static IEnumerable<Wire> GetIntraWires<T>(this IEnumerable<T> wireables) where T : Wireable
	{
		return wireables.Cast<IWireShapingElement>().GetIntraWires();
	}

	public static IEnumerable<Wire> GetIntraWires(this IEnumerable<IWireShapingElement> elements)
	{
		List<WireJoint> effectedJoints = elements.SelectMany((IWireShapingElement e) => e.EffectedJoints).Distinct().ToList();
		List<Wire> visitedWires = new List<Wire>();
		foreach (IWireShapingElement element in elements)
		{
			foreach (WireJoint joint in element.EffectedJoints)
			{
				Wire wire = joint.Wire;
				if (visitedWires.Contains(wire))
				{
					continue;
				}
				visitedWires.Add(wire);
				if (wire.Terminals.Count <= 1 || wire.Connectivity != WireConnectivity.Fully)
				{
					continue;
				}
				bool interWire = false;
				foreach (WireTerminal wireTerminal in wire.WireTerminals)
				{
					if (wireTerminal.Joint != joint && !effectedJoints.Contains(wireTerminal.Joint))
					{
						interWire = true;
						break;
					}
				}
				if (!interWire)
				{
					yield return wire;
				}
			}
		}
	}

	public static IEnumerable<Wire> GetWires<T>(this IEnumerable<T> elements) where T : Wireable
	{
		return elements.Cast<IWireShapingElement>().GetWires();
	}

	public static IEnumerable<Wire> GetWires(this IEnumerable<IWireShapingElement> elements)
	{
		return (from t in elements.SelectMany((IWireShapingElement e) => e.EffectedJoints)
			select t.Wire).Distinct();
	}
}
