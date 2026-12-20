using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public class ElementSelectionModelGeneratorContext : IModelGeneratorContext
{
	private List<SelectedWireInfo> _wireInfo;

	private List<SelectedWireableInfo> _wireableInfo;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private Dictionary<string, Dictionary<WireJoint, WireJoint>> _jointsMappings = new Dictionary<string, Dictionary<WireJoint, WireJoint>>();

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "wireable", Justification = "TODO")]
	public ElementSelectionModelGeneratorContext(IEnumerable<SelectedWireInfo> wireInfo, IEnumerable<SelectedWireableInfo> wireableInfo)
	{
		_wireInfo = new List<SelectedWireInfo>(wireInfo);
		_wireableInfo = new List<SelectedWireableInfo>(wireableInfo);
	}

	public void MergeJointMapping(string wireId, Dictionary<WireJoint, WireJoint> oldToNewJointMapping)
	{
		SelectedWireInfo selectedWireInfo = _wireInfo.First((SelectedWireInfo i) => i.WireId == wireId);
		if (selectedWireInfo.RequiresJointMappings)
		{
			WireJoint wireJoint = oldToNewJointMapping[selectedWireInfo.StartJoint];
			selectedWireInfo.NewStartJointIndex = wireJoint.Wire.Joints.IndexOf(wireJoint);
		}
	}

	public bool ShouldGenerateWireForTerminal(string wireId, string wireableId, string terminalId)
	{
		SelectedWireInfo selectedWireInfo = _wireInfo.FirstOrDefault((SelectedWireInfo w) => w.WireId == wireId);
		if (selectedWireInfo != null)
		{
			if (!selectedWireInfo.Splits.Any())
			{
				return true;
			}
			return selectedWireInfo.Splits.Any((SelectedWireSplitInfo s) => s.WireableId == wireableId && s.TerminalId == terminalId);
		}
		return false;
	}

	public bool ShouldGenerateJointForTerminal(string wireableId, string terminalId)
	{
		return _wireableInfo.Any((SelectedWireableInfo f) => f.Wireable.Identifier == wireableId);
	}

	public string MapWireIdentifier(string wireId, string wireableId, string terminalId)
	{
		SelectedWireInfo selectedWireInfo = _wireInfo.FirstOrDefault((SelectedWireInfo w) => w.WireId == wireId);
		if (selectedWireInfo != null)
		{
			if (!selectedWireInfo.Splits.Any())
			{
				return wireId;
			}
			return selectedWireInfo.Splits.First((SelectedWireSplitInfo s) => s.WireableId == wireableId && s.TerminalId == terminalId).SplitWireId;
		}
		return wireId;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "1#", Justification = "TODO")]
	public Point MapWireStartPoint(string wireId, Point defaultPoint)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		return _wireInfo.FirstOrDefault((SelectedWireInfo w) => w.WireId == wireId)?.StartPointInRoot ?? defaultPoint;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "1#", Justification = "TODO")]
	public int MapWireStartJointIndex(string wireId, int defaultJointIndex)
	{
		SelectedWireInfo selectedWireInfo = _wireInfo.FirstOrDefault((SelectedWireInfo w) => w.WireId == wireId);
		if (selectedWireInfo != null)
		{
			if (selectedWireInfo.RequiresJointMappings)
			{
				return selectedWireInfo.NewStartJointIndex;
			}
			if (selectedWireInfo.StartJoint != null)
			{
				return selectedWireInfo.StartJoint.Wire.Joints.IndexOf(selectedWireInfo.StartJoint);
			}
		}
		return defaultJointIndex;
	}

	public string MapWirableIdentifier(Wireable wireable)
	{
		SelectedWireableInfo selectedWireableInfo = _wireableInfo.FirstOrDefault((SelectedWireableInfo f) => f.Wireable == wireable);
		if (selectedWireableInfo != null)
		{
			return selectedWireableInfo.NewWireableId;
		}
		return wireable.Identifier;
	}

	public Rect MapViewElementBounds(IViewElement viewElement)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		return _wireableInfo.FirstOrDefault((SelectedWireableInfo f) => f.Wireable == viewElement)?.BoundsInRoot ?? viewElement.Bounds;
	}
}
