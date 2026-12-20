using System;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

public class ArrayBindableData<T> : NonAtomicBindableData<T[]>
{
	protected override void AssignmentHelper(ref T[] destination, T[] source)
	{
		int num = source?.Length ?? 0;
		if (num == 0)
		{
			if (destination != null && destination.Length != 0)
			{
				destination = null;
			}
			return;
		}
		if (destination == null || destination.Length != num)
		{
			destination = new T[num];
		}
		Array.Copy(source, destination, num);
	}
}
