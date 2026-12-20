using System.Collections.Generic;

namespace NationalInstruments.SourceModel.Modeling;

public interface IViewConnectable : IViewElement
{
	IEnumerable<Terminal> VisibleTerminals { get; }
}
