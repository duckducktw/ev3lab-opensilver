using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "Buffer is a synonym of Collection in this case")]
public interface IHistoryBuffer : IEnumerable
{
	int Capacity { get; }

	int Count { get; }

	int TotalCount { get; }

	int Verifier { get; }

	event EventHandler<HistoryBufferDataChangedEventArgs> DataChanged;
}
[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "Buffer is a synonym of Collection in this case")]
public interface IHistoryBuffer<T> : IHistoryBuffer, IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	void UpdateFrom(IHistoryBuffer<T> source);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "val", Justification = "TODO")]
	void Append(T val);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "val", Justification = "TODO")]
	void Append(IEnumerable<T> val);
}
