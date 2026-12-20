using System;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel;

public class ResolveFailedEventArgs : EventArgs
{
	public QualifiedNameRelationship Relation { get; private set; }

	public ResolveFailedEventArgs(QualifiedNameRelationship relation)
	{
		Relation = relation;
	}
}
