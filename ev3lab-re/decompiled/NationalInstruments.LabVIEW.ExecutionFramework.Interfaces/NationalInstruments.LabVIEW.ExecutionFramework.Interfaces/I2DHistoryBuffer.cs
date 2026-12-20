using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "Buffer is a synonym of Collection in this case")]
public interface I2DHistoryBuffer : IHistoryBuffer, IEnumerable
{
	int Width { get; }

	object GetValue(int index1, int index2);
}
[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "Buffer is a synonym of Collection in this case")]
public interface I2DHistoryBuffer<T> : I2DHistoryBuffer, IHistoryBuffer, IEnumerable<T[]>, IEnumerable
{
	[SuppressMessage("Microsoft.Design", "CA1023:IndexersShouldNotBeMultidimensional", Justification = "The purpose is to hold 2 dimensional data.")]
	T this[int index1, int index2] { get; }

	void UpdateFrom(I2DHistoryBuffer<T> source);

	[SuppressMessage("Microsoft.Performance", "CA1814:PreferJaggedArraysOverMultidimensional", MessageId = "0#", Justification = "This is non-jagged 2D data so 2D array is appropriate")]
	void Append(T[,] values);
}
