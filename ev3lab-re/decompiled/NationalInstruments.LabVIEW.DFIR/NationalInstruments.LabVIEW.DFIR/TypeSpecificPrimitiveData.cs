using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.DFIR;

public class TypeSpecificPrimitiveData
{
	public PrimitiveProc Proc { get; private set; }

	public int SubCode { get; private set; }

	public string ResourceName { get; private set; }

	public int ResourceId { get; private set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Num", Justification = "TODO")]
	public int NumTerminals { get; private set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Num", Justification = "TODO")]
	public int NumInputTerminals { get; private set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Num", Justification = "TODO")]
	public int NumOutputTerminals { get; private set; }

	public int ConnectorPanePatternRaw { get; private set; }

	public int ConnectorPanePattern { get; private set; }

	public int ConnectorPaneRotation { get; private set; }

	public bool ConnectorPaneFlip { get; private set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<TypeSpecificTerminalData> TerminalData { get; private set; }

	public bool Functional { get; private set; }

	public bool Async { get; private set; }

	public bool OperatorOverloading { get; private set; }

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "num", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public TypeSpecificPrimitiveData(PrimitiveProc proc, int subCode, string resourceName, int resourceId, int numTerminals, int numInputTerminals, int numOutputTerminals, int connectorPanePatternRaw, int connectorPanePattern, int connectorPaneRotation, bool connectorPaneFlip, List<TypeSpecificTerminalData> terminalData, bool functional, bool async, bool operatorOverloading)
	{
		Proc = proc;
		SubCode = subCode;
		ResourceName = resourceName;
		ResourceId = resourceId;
		NumTerminals = numTerminals;
		NumInputTerminals = numInputTerminals;
		NumOutputTerminals = numOutputTerminals;
		ConnectorPanePatternRaw = connectorPanePatternRaw;
		ConnectorPanePattern = connectorPanePattern;
		ConnectorPaneRotation = connectorPaneRotation;
		ConnectorPaneFlip = connectorPaneFlip;
		TerminalData = terminalData;
		Functional = functional;
		Async = async;
		OperatorOverloading = operatorOverloading;
	}
}
