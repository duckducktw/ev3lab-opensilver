using System.Collections.Generic;
using System.Linq;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR.Transforms.Decomposition;

public sealed class PolymorphicDecomposition : IDFIRTransform
{
	internal SparseAttributeToken<bool> ModifiedNodesAttributeToken { get; set; }

	private static Tunnel CreateTunnel(ForLoop forloop, Direction directionOfTunnel, IDataType outsideType)
	{
		bool isArray = outsideType.IsArray;
		TunnelIndexingMode indexingMode = (isArray ? TunnelIndexingMode.Indexing : TunnelIndexingMode.NonIndexing);
		IDataType innerType = (isArray ? DecrementArrayDimension(outsideType) : outsideType);
		return forloop.CreateTunnel(directionOfTunnel, indexingMode, outsideType, innerType);
	}

	private static IDataType DecrementArrayDimension(IDataType arrayType)
	{
		if (arrayType.IsArray)
		{
			int arrayRank = arrayType.GetArrayRank();
			return arrayType.GetElementType().MakeArrayOrScalar(arrayRank - 1);
		}
		return arrayType;
	}

	private static IEnumerable<Terminal> GetPolymorphicTerminals(Node node)
	{
		IEnumerable<Terminal> result = node.Terminals.Where((Terminal t) => t.IsConnected);
		if (node is SelectPrimitive selectPrimitive)
		{
			result = new Terminal[1] { selectPrimitive.STerminal };
		}
		return result;
	}

	internal static bool IsStructurallyPolymorphic(Node node)
	{
		bool result = false;
		if (node is Primitive primitive)
		{
			switch (primitive.TypeSpecificData.ResourceId)
			{
			case 1814:
			case 1815:
				result = false;
				break;
			case 1049:
			case 1054:
			case 1055:
			case 1057:
			case 1058:
			case 1059:
			case 1060:
			case 1064:
			case 1069:
			case 1075:
			case 1076:
			case 1140:
			case 1141:
			case 1142:
			case 1143:
			case 1144:
			case 1145:
			case 1146:
			case 1147:
			case 1150:
			case 1155:
			case 1156:
			case 1162:
			case 1163:
			case 1167:
			case 1170:
			case 23059:
				result = true;
				break;
			case 1200:
			case 1201:
			case 1202:
			case 1203:
			case 1204:
			case 1205:
			case 1206:
			case 1207:
			case 1208:
			case 1214:
			case 1215:
			case 1216:
			case 1217:
			case 1218:
			case 1219:
			case 1220:
			case 1227:
			case 23050:
			case 23051:
			case 23052:
			case 23053:
			case 23054:
			case 23055:
			case 23056:
			case 23057:
			case 23058:
				result = true;
				break;
			case 1209:
			case 1210:
			case 1211:
			case 1212:
			case 1221:
			case 1222:
			case 1223:
			case 1225:
				result = true;
				break;
			case 1050:
			case 1051:
			case 1052:
			case 1053:
			case 1056:
			case 1061:
			case 1062:
			case 1063:
			case 1071:
			case 1072:
			case 1073:
			case 1074:
			case 1080:
			case 1081:
			case 1082:
			case 1171:
			case 1213:
			case 1224:
			case 1228:
			case 1606:
			case 1607:
			case 23062:
				result = true;
				break;
			case 1113:
			case 1114:
			case 1115:
			case 1116:
			case 1117:
			case 1118:
			case 1128:
			case 1516:
				result = true;
				break;
			case 1102:
			case 1103:
			case 1104:
			case 1105:
			case 1108:
			case 1110:
			case 1111:
			case 1127:
				result = !((IHasCompareAggregatesProperty)primitive).CompareAggregates;
				break;
			case 1112:
			case 1119:
			case 1123:
			case 1124:
			case 1125:
			case 1129:
			case 1180:
			case 1181:
			case 1182:
			case 1183:
			case 1184:
			case 1185:
			case 1186:
			case 1187:
			case 1188:
			case 1189:
			case 1502:
			case 1505:
			case 1506:
			case 1536:
			case 1537:
				result = true;
				break;
			default:
				result = false;
				break;
			}
		}
		return result;
	}

	internal static bool NeedToDecompose(Node node)
	{
		if (IsStructurallyPolymorphic(node))
		{
			foreach (Terminal polymorphicTerminal in GetPolymorphicTerminals(node))
			{
				if (polymorphicTerminal.DataType.IsArray)
				{
					return true;
				}
			}
		}
		return false;
	}

	internal void ExpandPolymorphicNodes(Structure structure)
	{
		foreach (Diagram diagram in structure.Diagrams)
		{
			ExpandPolymorphicNodes(diagram);
		}
	}

	internal void ExpandPolymorphicNodes(Diagram diagram)
	{
		List<Node> list = diagram.Nodes.Where(NeedToDecompose).ToList();
		List<Structure> list2 = diagram.Nodes.OfType<Structure>().ToList();
		foreach (Node item in list)
		{
			ForLoop forLoop = ForLoop.Create(item.ParentDiagram);
			if (ModifiedNodesAttributeToken != null)
			{
				item.SetAttribute(ModifiedNodesAttributeToken, value: true);
				forLoop.SetAttribute(ModifiedNodesAttributeToken, value: true);
			}
			foreach (Node item2 in item.OrderDownstreamNodes.ToList())
			{
				Node.DestroyOrderConnection(item, item2);
				Node.CreateOrderConnection(forLoop, item2);
			}
			foreach (Node item3 in item.OrderUpstreamNodes.ToList())
			{
				Node.DestroyOrderConnection(item3, item);
				Node.CreateOrderConnection(item3, forLoop);
			}
			Dictionary<Terminal, Terminal> dictionary = new Dictionary<Terminal, Terminal>();
			foreach (Terminal item4 in item.Terminals.Where((Terminal t) => t.IsConnected))
			{
				Tunnel tunnel = CreateTunnel(forLoop, item4.Direction, item4.DataType);
				tunnel.GetOuterTerminal(0).ConnectTo(item4.ConnectedTerminal);
				Wire wire = Wire.Create(forLoop.Diagram, tunnel.GetInnerTerminal(0, 0), item4);
				if (ModifiedNodesAttributeToken != null)
				{
					tunnel.SetAttribute(ModifiedNodesAttributeToken, value: true);
					wire.SetAttribute(ModifiedNodesAttributeToken, value: true);
					tunnel.GetOuterTerminal(0).ConnectedTerminal.ParentNode.SetAttribute(ModifiedNodesAttributeToken, value: true);
				}
				dictionary.Add(item4, item4.ConnectedTerminal);
				item4.DataType = DecrementArrayDimension(item4.DataType);
			}
			forLoop.Diagram.DisconnectAndMove(item);
			foreach (KeyValuePair<Terminal, Terminal> item5 in dictionary)
			{
				item5.Key.ConnectTo(item5.Value);
			}
			list2.Add(forLoop);
		}
		foreach (Structure item6 in list2)
		{
			ExpandPolymorphicNodes(item6);
		}
	}

	void IDFIRTransform.Execute(VirtualInstrument dfirVI)
	{
		dfirVI.VerifyArgumentIsNotNull("dfirVI");
		if (dfirVI.HasNamedBaseAttributeToken("DFIRTransformSemanticAnalysisNodeMarkingToken"))
		{
			ModifiedNodesAttributeToken = dfirVI.GetNamedSparseAttributeToken<bool>("DFIRTransformSemanticAnalysisNodeMarkingToken");
		}
		else
		{
			ModifiedNodesAttributeToken = null;
		}
		ExpandPolymorphicNodes(dfirVI);
	}
}
