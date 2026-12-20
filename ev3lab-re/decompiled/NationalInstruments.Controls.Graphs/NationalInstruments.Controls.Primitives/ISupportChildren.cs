using NationalInstruments.Controls.Data;

namespace NationalInstruments.Controls.Primitives;

public interface ISupportChildren
{
	ObjectCollection Children { get; }

	void AddDependentChild(object child);

	void RemoveDependentChild(object child);
}
