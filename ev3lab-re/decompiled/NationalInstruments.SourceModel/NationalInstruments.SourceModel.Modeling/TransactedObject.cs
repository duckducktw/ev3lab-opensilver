using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class TransactedObject<T> where T : class
{
	private ITransactionManager _transactionManager;

	private T _object;

	public T Object => _object;

	public ITransactionManager TransactionManager => _transactionManager;

	public TransactedObject(T o)
		: this(o, (ITransactionManager)null)
	{
	}

	public TransactedObject(T o, ITransactionManager tm)
	{
		_object = o;
		_transactionManager = tm;
	}
}
