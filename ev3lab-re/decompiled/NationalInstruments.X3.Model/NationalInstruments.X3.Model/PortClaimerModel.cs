using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Linq;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Model.Block;

namespace NationalInstruments.X3.Model;

[Export(typeof(PortClaimerModel))]
[PartMetadata("ForRootCatalog", null)]
public class PortClaimerModel : IPartImportsSatisfiedNotification, INotifyPropertyChanged
{
	private enum MatchStage
	{
		FullMatch,
		MatchAndAvailable,
		Available,
		MatchAndConflict,
		AvailableAndConflict,
		Conflict,
		End
	}

	public const char DaisyChainSeparator = '.';

	public const string DefaultDaisyChainValue = "1";

	public const char PortSeparator = '+';

	private string _target;

	private Dictionary<string, PortClaim> _portClaims;

	public List<PortClaim> PortClaims
	{
		get
		{
			List<PortClaim> list = new List<PortClaim>();
			foreach (KeyValuePair<string, PortClaim> portClaim in _portClaims)
			{
				list.Add(portClaim.Value);
			}
			return list;
		}
	}

	[Import]
	public BlockCollectionModelCore BlockCollectionModelCore { get; set; }

	[Import]
	public IClient Client { get; set; }

	[Import]
	public DeviceModel DeviceModel { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	public void Initialize(string target)
	{
		foreach (string key in _portClaims.Keys)
		{
			RemovePortClaim(key);
		}
		if (!(target != _target))
		{
			return;
		}
		_target = target;
		ObservableCollection<string> observableCollection = new ObservableCollection<string>();
		observableCollection.Add("1.1");
		observableCollection.Add("1.2");
		observableCollection.Add("1.3");
		observableCollection.Add("1.4");
		observableCollection.Add("1.A");
		observableCollection.Add("1.B");
		observableCollection.Add("1.C");
		observableCollection.Add("1.D");
		observableCollection.Add("2.1");
		observableCollection.Add("2.2");
		observableCollection.Add("2.3");
		observableCollection.Add("2.4");
		observableCollection.Add("2.A");
		observableCollection.Add("2.B");
		observableCollection.Add("2.C");
		observableCollection.Add("2.D");
		observableCollection.Add("3.1");
		observableCollection.Add("3.2");
		observableCollection.Add("3.3");
		observableCollection.Add("3.4");
		observableCollection.Add("3.A");
		observableCollection.Add("3.B");
		observableCollection.Add("3.C");
		observableCollection.Add("3.D");
		observableCollection.Add("4.1");
		observableCollection.Add("4.2");
		observableCollection.Add("4.3");
		observableCollection.Add("4.4");
		observableCollection.Add("4.A");
		observableCollection.Add("4.B");
		observableCollection.Add("4.C");
		observableCollection.Add("4.D");
		ObservableCollection<string> observableCollection2 = observableCollection;
		if (target == "NXT")
		{
			ObservableCollection<string> observableCollection3 = new ObservableCollection<string>();
			observableCollection3.Add("1.1");
			observableCollection3.Add("1.2");
			observableCollection3.Add("1.3");
			observableCollection3.Add("1.4");
			observableCollection3.Add("1.A");
			observableCollection3.Add("1.B");
			observableCollection3.Add("1.C");
			observableCollection2 = observableCollection3;
		}
		_portClaims = new Dictionary<string, PortClaim>();
		foreach (string item in observableCollection2)
		{
			_portClaims.Add(item, new PortClaim(item, PortClaimerPortStatus.NotConfigured, null));
		}
		NotifyPropertyChanged("Port1.AClaimManager");
	}

	private bool PortClaimDiffers(PortClaim a, PortClaim b)
	{
		if (a.Block == b.Block)
		{
			return a.PortStatus != b.PortStatus;
		}
		return true;
	}

	public void AddPortClaim(PortClaim newPortClaim)
	{
		bool flag = false;
		if (!_portClaims.ContainsKey(newPortClaim.Port))
		{
			return;
		}
		PortClaim portClaim = _portClaims[newPortClaim.Port];
		switch (newPortClaim.PortStatus)
		{
		case PortClaimerPortStatus.AutoIDModeUpdatePending:
			flag = true;
			break;
		case PortClaimerPortStatus.AutoIDConfigured:
			if (newPortClaim.Block == null)
			{
				if (portClaim.PortStatus == PortClaimerPortStatus.ManuallyConfigured)
				{
					break;
				}
				newPortClaim.Clear();
			}
			flag = true;
			break;
		case PortClaimerPortStatus.ManuallyConfigured:
			flag = true;
			if (newPortClaim.Block == null || newPortClaim.Block.Mode == "NoSensor")
			{
				newPortClaim.Clear();
			}
			if (portClaim.IsPortClaimed && portClaim.PortStatus == PortClaimerPortStatus.AutoIDConfigured)
			{
				if (newPortClaim.Block.PolyGroupName == portClaim.Block.PolyGroupName && newPortClaim.Block.Mode != portClaim.Block.Mode)
				{
					newPortClaim.PortStatus = PortClaimerPortStatus.AutoIDModeUpdatePending;
				}
				else
				{
					flag = false;
				}
			}
			break;
		case PortClaimerPortStatus.DataloggerConfigured:
			if (newPortClaim.Block == null || newPortClaim.Block.Mode == "NoSensor")
			{
				newPortClaim.Clear();
			}
			else if (portClaim.IsPortClaimed && newPortClaim.Block.PolyGroupName == portClaim.Block.PolyGroupName && portClaim.PortStatus == PortClaimerPortStatus.AutoIDConfigured)
			{
				if (portClaim.Block.HardwareModeInfo.DataloggingModeID != newPortClaim.Block.HardwareModeInfo.DataloggingModeID)
				{
					flag = true;
					newPortClaim.PortStatus = PortClaimerPortStatus.AutoIDModeUpdatePending;
				}
				else if (portClaim.Block.HardwareModeInfo.DataloggingDatasetIndex < newPortClaim.Block.HardwareModeInfo.DataloggingDatasetIndex)
				{
					flag = true;
					newPortClaim.PortStatus = PortClaimerPortStatus.AutoIDModeUpdatePending;
				}
			}
			break;
		}
		if (PortClaimDiffers(newPortClaim, portClaim) && flag)
		{
			_portClaims[newPortClaim.Port] = newPortClaim;
			NotifyPropertyChanged("Port" + newPortClaim.Port + "ClaimManager");
		}
	}

	public void RemovePortClaim(string portID)
	{
		if (_portClaims.ContainsKey(portID) && _portClaims[portID].IsPortClaimed)
		{
			_portClaims[portID].Clear();
			NotifyPropertyChanged("Port" + portID + "ClaimManager");
		}
	}

	public static string[] GetSeparatedPorts(string ports)
	{
		if (ports == null)
		{
			return new string[0];
		}
		string ports2 = GetPorts(ports);
		return ports2.Split(new char[1] { '+' });
	}

	public static string GetPorts(string ports)
	{
		if (ports == null)
		{
			return null;
		}
		string[] array = ports.Split(new char[1] { '.' });
		if (array.Length != 1)
		{
			return array[1];
		}
		return array[0];
	}

	public static string GetDaisyChain(string ports)
	{
		if (ports == null)
		{
			return "1";
		}
		string[] array = ports.Split(new char[1] { '.' });
		if (array.Length != 1)
		{
			return array[0];
		}
		return "1";
	}

	public bool IsPortClaimValid(string configuredValue, PolyGroup hardwarePolyGroup)
	{
		string daisyChain = GetDaisyChain(configuredValue);
		string[] array = (from s in GetSeparatedPorts(configuredValue)
			select daisyChain + '.' + s).ToArray();
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!_portClaims.ContainsKey(text))
			{
				return false;
			}
			if (!_portClaims[text].IsPortClaimValid(text, hardwarePolyGroup))
			{
				return false;
			}
		}
		return true;
	}

	public PortClaim GetPortClaim(string portID)
	{
		if (!string.IsNullOrWhiteSpace(portID) && _portClaims.ContainsKey(portID))
		{
			return _portClaims[portID];
		}
		return null;
	}

	public void SetPortValue(string portID, double value)
	{
		if (!_portClaims.ContainsKey(portID))
		{
			return;
		}
		PortClaim portClaim = _portClaims[portID];
		if (portClaim.IsPortClaimed && portClaim.Block.PolyGroup.Hardware.EV3AutoID != "-1")
		{
			if (double.IsNaN(value))
			{
				value = 0.0;
			}
			_portClaims[portID].Value = value;
			NotifyPropertyChanged("Port" + portID + "Value");
		}
	}

	public string GetPortIDForAvailableHardware(PolyGroup hardwarePolyGroup, PortType portType, bool searchDaisyChainPorts)
	{
		bool flag = hardwarePolyGroup.Hardware.EV3AutoID != "-1";
		PortDirection direction = ((portType != PortType.InputPort) ? PortDirection.Output : PortDirection.Input);
		string[] defaults = GetSeparatedPorts(hardwarePolyGroup.Hardware.DefaultPort);
		List<PortClaim> list = (from pc in PortClaims
			where (searchDaisyChainPorts || GetDaisyChain(pc.Port) == "1") && pc.PortDirection == direction
			orderby !Enumerable.Contains(defaults, GetPorts(pc.Port))
			select pc).ToList();
		int num = ((!searchDaisyChainPorts) ? 1 : 4);
		IEnumerable<PortClaim> source = list.Where((PortClaim pc) => pc.Block != null && hardwarePolyGroup.IsMatchingPolyGroup(pc.Block.PolyGroup));
		IEnumerable<PortClaim> source2 = (flag ? list.Where((PortClaim pc) => pc.PortStatus == PortClaimerPortStatus.NotConfigured) : list);
		IEnumerable<PortClaim> source3 = (flag ? list.Where((PortClaim pc) => pc.Block != null && !hardwarePolyGroup.IsMatchingPolyGroup(pc.Block.PolyGroup)) : Enumerable.Empty<PortClaim>());
		for (MatchStage matchStage = MatchStage.FullMatch; matchStage != MatchStage.End; matchStage++)
		{
			int i;
			for (i = 1; i <= num; i++)
			{
				IEnumerable<PortClaim> source4;
				switch (matchStage)
				{
				case MatchStage.FullMatch:
					source4 = source.Where((PortClaim pc) => GetDaisyChain(pc.Port) == i.ToString());
					break;
				case MatchStage.MatchAndAvailable:
					source4 = source.Where((PortClaim pc) => GetDaisyChain(pc.Port) == i.ToString()).Concat(source2.Where((PortClaim pc) => GetDaisyChain(pc.Port) == i.ToString()).Take(1));
					break;
				case MatchStage.Available:
					source4 = source2.Where((PortClaim pc) => GetDaisyChain(pc.Port) == i.ToString());
					break;
				case MatchStage.MatchAndConflict:
					source4 = source.Where((PortClaim pc) => GetDaisyChain(pc.Port) == i.ToString()).Concat(source3.Where((PortClaim pc) => GetDaisyChain(pc.Port) == i.ToString()).Take(1));
					break;
				case MatchStage.AvailableAndConflict:
					source4 = source2.Where((PortClaim pc) => GetDaisyChain(pc.Port) == i.ToString()).Concat(source3.Where((PortClaim pc) => GetDaisyChain(pc.Port) == i.ToString()).Take(1));
					break;
				case MatchStage.Conflict:
					source4 = source3.Where((PortClaim pc) => GetDaisyChain(pc.Port) == i.ToString());
					break;
				default:
					return string.Empty;
				}
				switch (portType)
				{
				case PortType.DualOutputPort:
					if (source4.Count() >= 2)
					{
						string port = source4.ElementAt(0).Port;
						string port2 = source4.ElementAt(1).Port;
						bool flag2 = port.CompareTo(port2) < 0;
						string text = (flag2 ? GetPorts(port) : GetPorts(port2));
						string text2 = (flag2 ? GetPorts(port2) : GetPorts(port));
						return i.ToString() + '.' + text + '+' + text2;
					}
					break;
				case PortType.InputPort:
				case PortType.OutputPort:
					if (source4.Count() > 0)
					{
						return source4.FirstOrDefault().Port;
					}
					break;
				}
			}
		}
		return string.Empty;
	}

	public BlockDefinition GetBlockDefinitionFromAutoID(string autoID, int mode, byte datasetIndex)
	{
		IEnumerable<BlockDefinition> source = BlockCollectionModelCore.PolyGroups.Where((PolyGroup t) => t.Hardware != null && (t.Hardware.EV3AutoID == autoID || t.Hardware.OtherAutoIDs.Contains(autoID))).SelectMany((PolyGroup t) => t.Blocks);
		IEnumerable<BlockDefinition> source2 = source.Where((BlockDefinition t) => t.ShowInHardwarePage && t.HardwareModeInfo != null && t.HardwareModeInfo.ID == mode);
		if (source2.Any())
		{
			return source2.OrderBy((BlockDefinition t) => t.HardwareModeInfo.DataloggingDatasetIndex != datasetIndex).First();
		}
		IEnumerable<BlockDefinition> source3 = source.Where((BlockDefinition t) => t.ShowInHardwarePage && t.HardwareModeInfo != null && t.HardwareModeInfo.DataloggingModeID == mode && t.HardwareModeInfo.DataloggingDatasetIndex == datasetIndex);
		return source3.FirstOrDefault();
	}

	public string IsHardwareAvailable(PolyGroup hardwarePolyGroup, string port)
	{
		if (string.IsNullOrEmpty(port))
		{
			List<PortClaim> list = PortClaims.Where((PortClaim x) => GetDaisyChain(x.Port) == "1").ToList();
			foreach (PortClaim item in list)
			{
				if (item.Block != null && hardwarePolyGroup.IsMatchingPolyGroup(item.Block.PolyGroup))
				{
					return "Available";
				}
			}
		}
		else
		{
			PortClaim portClaim = GetPortClaim(port);
			if (portClaim != null)
			{
				if (portClaim.Block != null && hardwarePolyGroup.IsMatchingPolyGroup(portClaim.Block.PolyGroup))
				{
					return "Available";
				}
				if (portClaim.PortStatus == PortClaimerPortStatus.NotConfigured || hardwarePolyGroup.Hardware.EV3AutoID == "-1")
				{
					return "Unknown";
				}
				return "Conflict";
			}
		}
		return "Unknown";
	}

	public void OnImportsSatisfied()
	{
		_portClaims = new Dictionary<string, PortClaim>();
		_target = string.Empty;
	}

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
