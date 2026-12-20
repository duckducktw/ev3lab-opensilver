using NationalInstruments.Controls.Data;

namespace NationalInstruments.Controls.Primitives;

public interface IDataMapperProxy<TData> : IProxy<IDataMapper<TData>>, IProxy<IDataMapper>, IDataMapper<TData>, IDataMapper
{
	IDataMapper<TData> DataMapper { get; }
}
