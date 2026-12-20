using System.Collections.Generic;

namespace NationalInstruments.SourceModel.Modeling;

public interface ILogicalModel
{
	ILogicalModel LogicalParent { get; }

	IEnumerable<ILogicalModel> LogicalChildren { get; }

	ILogicalModel LogicalPeer { get; }

	ITransactionManager TransactionManager { get; }

	ITransactionRecruiter TransactionRecruiter { get; }
}
