using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.DFIR;

namespace NationalInstruments.LabVIEW.SemanticAnalysis;

public class SemanticAnalysisException : Exception
{
	public VirtualInstrument VI { get; private set; }

	public Node Node { get; private set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<SemanticAnalysisNodeMessagePair> MessagesList { get; private set; }

	public SemanticAnalysisException()
	{
	}

	public SemanticAnalysisException(string message)
		: base(message)
	{
	}

	public SemanticAnalysisException(VirtualInstrument vi, Node node, string message)
		: base(message)
	{
		VI = vi;
		Node = node;
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public SemanticAnalysisException(VirtualInstrument vi, Node node, List<SemanticAnalysisNodeMessagePair> messagesList, string message)
		: base(message)
	{
		VI = vi;
		Node = node;
		MessagesList = messagesList;
	}

	public SemanticAnalysisException(string message, Exception inner)
		: base(message, inner)
	{
	}
}
