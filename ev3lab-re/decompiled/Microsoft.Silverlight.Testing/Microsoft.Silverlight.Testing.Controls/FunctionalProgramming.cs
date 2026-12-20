using System;
using System.Collections.Generic;

namespace Microsoft.Silverlight.Testing.Controls;

internal static class FunctionalProgramming
{
	internal static IEnumerable<T> TraverseBreadthFirst<T>(T initialNode, Func<T, IEnumerable<T>> getChildNodes, Func<T, bool> traversePredicate)
	{
		Queue<T> queue = new Queue<T>();
		queue.Enqueue(initialNode);
		while (queue.Count > 0)
		{
			T node = queue.Dequeue();
			if (!traversePredicate(node))
			{
				continue;
			}
			yield return node;
			IEnumerable<T> childNodes = getChildNodes(node);
			foreach (T item in childNodes)
			{
				queue.Enqueue(item);
			}
		}
	}
}
