namespace NationalInstruments.Controls.Data;

public interface ILogarithmicRangeDataMapper<TData, TLog> : IRangeDataMapper<TData>, IDataMapper<TData>, IDataMapper
{
	TLog LogarithmBase { get; set; }

	bool CanAcceptLogarithmBase(TLog logarithmBase);
}
