using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Data;

namespace NationalInstruments.Controls.Primitives;

[SuppressMessage("Microsoft.Naming", "CA1711:IdentifiersShouldNotHaveIncorrectSuffix", Justification = "By design.")]
public interface IGraphDataCollection
{
	int Count { get; }

	event EventHandler<GraphCollectionChangedEventArgs> DataChanged;

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "Result requires calculation.")]
	ReadOnlyCollection<Type> GetDataTypes();

	IBuffer[] GetDataBuffers(Trait decomposeOption);

	void LoadDataBuffers(IList<IBuffer> dimensionValues);
}
