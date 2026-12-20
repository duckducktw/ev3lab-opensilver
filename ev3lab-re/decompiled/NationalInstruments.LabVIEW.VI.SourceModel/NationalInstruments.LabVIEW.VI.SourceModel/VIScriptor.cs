using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Scriptor", Justification = "TODO")]
public class VIScriptor
{
	private VirtualInstrument _vi;

	private List<WiringConnection> _connections = new List<WiringConnection>();

	public VIScriptor(VirtualInstrument vi)
	{
		vi.VerifyArgumentIsNotNull("vi");
		_vi = vi;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	public Primitive CreatePrimitive(Point p, PrimitiveKind kind)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return CreatePrimitive(_vi.BlockDiagram, p, kind);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "diag", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	public static Primitive CreatePrimitive(Diagram diag, Point p, PrimitiveKind kind)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		diag.VerifyArgumentIsNotNull("diag");
		Primitive primitive = CreateNode<Primitive>(diag, p);
		primitive.Kind = kind;
		return primitive;
	}

	public MethodCall CreateStaticMethodCall(string name, Point pos)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return CreateStaticMethodCall(name, "LibraryCallFacade", pos);
	}

	public MethodCall CreateStaticMethodCall(string name, string facade, Point pos)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		name.VerifyArgumentIsNotNullOrEmpty("name");
		return CreateStaticMethodCall(_vi.BlockDiagram, name, facade, pos);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "diag", Justification = "TODO")]
	public static MethodCall CreateStaticMethodCall(Diagram diag, string name, Point pos)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return CreateStaticMethodCall(diag, name, "LibraryCallFacade", pos);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "diag", Justification = "TODO")]
	public static MethodCall CreateStaticMethodCall(Diagram diag, string name, string facade, Point pos)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		diag.VerifyArgumentIsNotNull("diag");
		name.VerifyArgumentIsNotNullOrEmpty("name");
		MethodCall methodCall = CreateNodeNoAddToDiagram<MethodCall>(pos);
		methodCall.Target = QualifiedName.Parse(name);
		methodCall.Facade = facade;
		diag.Children.Add(methodCall);
		methodCall.LayoutMethodCall(MethodCallSignatureChangeReason.Relink);
		return methodCall;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "diag", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "Notinthiscase")]
	public static T CreateNode<T>(Diagram diag, Point pos) where T : Node, new()
	{
		diag.VerifyArgumentIsNotNull("diag");
		T val = new T();
		double y = pos.Y;
		val.Top = y;
		double x = pos.X;
		val.Left = x;
		diag.Children.Add(val);
		return val;
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "Not in this case")]
	public static T CreateNodeNoAddToDiagram<T>(Point pos) where T : Node, new()
	{
		T result = new T();
		double y = pos.Y;
		result.Top = y;
		double x = pos.X;
		result.Left = x;
		return result;
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "Not in this case")]
	public T CreateNode<T>(Point pos) where T : Node, new()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return CreateNode<T>(_vi.BlockDiagram, pos);
	}

	public Literal CreateLiteral(Point pos, IDataType dataType, LiteralInterpretation interpretation)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return CreateLiteral(_vi.BlockDiagram, null, pos, dataType, interpretation);
	}

	public Literal CreateLiteral(string content, Point pos, IDataType dataType, LiteralInterpretation interpretation)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return CreateLiteral(_vi.BlockDiagram, content, pos, dataType, interpretation);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "diag", Justification = "TODO")]
	public static Literal CreateLiteral(Diagram diag, string content, Point pos, IDataType dataType, LiteralInterpretation interpretation)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		diag.VerifyArgumentIsNotNull("diag");
		Literal literal = CreateNode<Literal>(diag, pos);
		literal.SetDataFromType(dataType);
		if (content != null)
		{
			literal.SetDataFromText(content, CultureInfo.InvariantCulture);
		}
		Size minimumSize = literal.MinimumSize;
		literal.Width = minimumSize.Width;
		Size minimumSize2 = literal.MinimumSize;
		literal.Height = minimumSize2.Height;
		literal.Interpretation = interpretation;
		return literal;
	}

	public DataAccessor CreateDataAccessor(string name, IDataType type, Direction dir, ParameterCallUsage callUsage, Point pos, bool addToConPane)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		name.VerifyArgumentIsNotNullOrEmpty("name");
		type.VerifyArgumentIsNotNull("type");
		DataItem dataItem = new DataItem();
		dataItem.Name = new QualifiedName(name);
		dataItem.DataType = type;
		_vi.DataItems.Add(dataItem);
		DataAccessor dataAccessor = CreateNode<DataAccessor>(pos);
		if (addToConPane)
		{
			dataItem.CallDirection = DataItem.ParameterCallDirectionFromDirection(dir);
			dataItem.CallUsage = callUsage;
		}
		dataAccessor.Direction = Terminal.GetOppositeDirection(dir);
		dataAccessor.DataItem = dataItem;
		return dataAccessor;
	}

	public void CreateWiresForConnections()
	{
		foreach (WiringConnection connection in _connections)
		{
			connection.CreateWire(_vi.BlockDiagram.RootDiagram);
		}
	}

	public void ClearConnections()
	{
		_connections.Clear();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "src", Justification = "TODO")]
	public void RegisterConnection(Terminal srcTerm, Terminal dstTerm)
	{
		srcTerm.VerifyArgumentIsNotNull("srcTerm");
		dstTerm.VerifyArgumentIsNotNull("dstTerm");
		_connections.Add(new WiringConnection((WireableTerminal)srcTerm, (WireableTerminal)dstTerm));
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "src", Justification = "TODO")]
	public void RegisterConnection(Terminal srcTerm, Node node, string termName)
	{
		srcTerm.VerifyArgumentIsNotNull("srcTerm");
		node.VerifyArgumentIsNotNull("node");
		termName.VerifyArgumentIsNotNullOrEmpty("termName");
		_connections.Add(new WiringConnection((WireableTerminal)srcTerm, node, termName));
	}

	public void RegisterConnection(DataAccessor accessor, Node node, string termName)
	{
		accessor.VerifyArgumentIsNotNull("accessor");
		node.VerifyArgumentIsNotNull("node");
		termName.VerifyArgumentIsNotNullOrEmpty("termName");
		_connections.Add(new WiringConnection(accessor.Terminal, node, termName));
	}

	public void RegisterConnection(Literal constant, Node node, string termName)
	{
		constant.VerifyArgumentIsNotNull("constant");
		node.VerifyArgumentIsNotNull("node");
		termName.VerifyArgumentIsNotNullOrEmpty("termName");
		_connections.Add(new WiringConnection(constant.OutputTerminal, node, termName));
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "dest", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "src", Justification = "TODO")]
	public void RegisterConnection(Node srcNode, string srcTermName, Node destNode, string destTermName)
	{
		srcNode.VerifyArgumentIsNotNull("srcNode");
		srcTermName.VerifyArgumentIsNotNullOrEmpty("srcTermName");
		destNode.VerifyArgumentIsNotNull("destNode");
		destTermName.VerifyArgumentIsNotNullOrEmpty("destTermName");
		_connections.Add(new WiringConnection(srcNode, srcTermName, destNode, destTermName));
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "src", Justification = "TODO")]
	public void RegisterConnection(Node srcNode, string srcTermName, DataAccessor accessor)
	{
		srcNode.VerifyArgumentIsNotNull("srcNode");
		srcTermName.VerifyArgumentIsNotNullOrEmpty("srcTermName");
		accessor.VerifyArgumentIsNotNull("accessor");
		_connections.Add(new WiringConnection(srcNode, srcTermName, accessor.Terminal));
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "src", Justification = "TODO")]
	public void CreateWire(Terminal srcTerm, Terminal dstTerm)
	{
		srcTerm.VerifyArgumentIsNotNull("srcTerm");
		dstTerm.VerifyArgumentIsNotNull("dstTerm");
		WiringConnection wiringConnection = new WiringConnection((WireableTerminal)srcTerm, (WireableTerminal)dstTerm);
		wiringConnection.CreateWire(_vi.BlockDiagram);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "src", Justification = "TODO")]
	public void CreateWire(Terminal srcTerm, Node node, string termName)
	{
		srcTerm.VerifyArgumentIsNotNull("srcTerm");
		node.VerifyArgumentIsNotNull("node");
		termName.VerifyArgumentIsNotNullOrEmpty("termName");
		WiringConnection wiringConnection = new WiringConnection((WireableTerminal)srcTerm, node, termName);
		wiringConnection.CreateWire(_vi.BlockDiagram);
	}

	public void CreateWire(DataAccessor accessor, Node node, string termName)
	{
		accessor.VerifyArgumentIsNotNull("accessor");
		node.VerifyArgumentIsNotNull("node");
		termName.VerifyArgumentIsNotNullOrEmpty("termName");
		WiringConnection wiringConnection = new WiringConnection(accessor.Terminal, node, termName);
		wiringConnection.CreateWire(_vi.BlockDiagram);
	}

	public void CreateWire(Literal constant, Node node, string termName)
	{
		constant.VerifyArgumentIsNotNull("constant");
		node.VerifyArgumentIsNotNull("node");
		termName.VerifyArgumentIsNotNullOrEmpty("termName");
		WiringConnection wiringConnection = new WiringConnection(constant.OutputTerminal, node, termName);
		wiringConnection.CreateWire(_vi.BlockDiagram);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "src", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "dest", Justification = "TODO")]
	public void CreateWire(Node srcNode, string srcTermName, Node destNode, string destTermName)
	{
		srcNode.VerifyArgumentIsNotNull("srcNode");
		srcTermName.VerifyArgumentIsNotNullOrEmpty("srcTermName");
		destNode.VerifyArgumentIsNotNull("destNode");
		destTermName.VerifyArgumentIsNotNullOrEmpty("destTermName");
		WiringConnection wiringConnection = new WiringConnection(srcNode, srcTermName, destNode, destTermName);
		wiringConnection.CreateWire(_vi.BlockDiagram);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "src", Justification = "TODO")]
	public void CreateWire(Node srcNode, string srcTermName, DataAccessor accessor)
	{
		srcNode.VerifyArgumentIsNotNull("srcNode");
		srcTermName.VerifyArgumentIsNotNullOrEmpty("srcTermName");
		accessor.VerifyArgumentIsNotNull("accessor");
		WiringConnection wiringConnection = new WiringConnection(srcNode, srcTermName, accessor.Terminal);
		wiringConnection.CreateWire(_vi.BlockDiagram);
	}
}
