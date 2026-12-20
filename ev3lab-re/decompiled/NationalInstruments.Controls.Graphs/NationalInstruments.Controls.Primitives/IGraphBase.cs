using System;

namespace NationalInstruments.Controls.Primitives;

public interface IGraphBase
{
	DataCollection Data { get; }

	object DataSource { get; set; }

	event EventHandler<DataProcessedEventArgs> DataProcessed;
}
