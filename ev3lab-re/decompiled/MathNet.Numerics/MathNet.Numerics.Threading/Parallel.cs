using System;
using System.Collections.Generic;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.Threading;

internal static class Parallel
{
	private const int ScalingFactor = 2;

	private const int MaxBlockSize = 65536;

	private const int IntialBlockSize = 1024;

	public static void For(int fromInclusive, int toExclusive, Action<int> body)
	{
		if (body == null)
		{
			throw new ArgumentNullException("body");
		}
		int num = toExclusive - fromInclusive;
		if (num <= 1)
		{
			if (num == 1)
			{
				body(fromInclusive);
			}
			return;
		}
		if (Control.DisableParallelization || ThreadQueue.ThreadCount <= 1 || ThreadQueue.IsInWorkerThread)
		{
			for (int i = fromInclusive; i < toExclusive; i++)
			{
				body(i);
			}
			return;
		}
		Action[] actions = new Action[ThreadQueue.ThreadCount];
		int size = num / actions.Length;
		for (int j = 0; j < actions.Length - 1; j++)
		{
			int start = fromInclusive + j * size;
			int stop = fromInclusive + (j + 1) * size;
			actions[j] = () =>
			{
				for (int k = start; k < stop; k++)
				{
					body(k);
				}
			};
		}
		actions[actions.Length - 1] = () =>
		{
			for (int k = fromInclusive + (actions.Length - 1) * size; k < toExclusive; k++)
			{
				body(k);
			}
		};
		Invoke(actions);
	}

	public static void For<T>(int fromInclusive, int toExclusive, Func<T> localInit, Func<int, T, T> body, Action<T> localFinally)
	{
		int num = toExclusive - fromInclusive;
		Task<T>[] tasks = new Task<T>[ThreadQueue.ThreadCount];
		int size = num / tasks.Length;
		if (num <= 1)
		{
			if (num == 1)
			{
				localFinally(body(fromInclusive, localInit()));
			}
			return;
		}
		if (Control.DisableParallelization || ThreadQueue.ThreadCount <= 1 || ThreadQueue.IsInWorkerThread)
		{
			T val = localInit();
			for (int i = fromInclusive; i < toExclusive; i++)
			{
				val = body(i, val);
			}
			localFinally(val);
			return;
		}
		for (int j = 0; j < tasks.Length - 1; j++)
		{
			int start = fromInclusive + j * size;
			int stop = fromInclusive + (j + 1) * size;
			tasks[j] = new Task<T>((object localData) =>
			{
				T val2 = (T)localData;
				for (int k = start; k < stop; k++)
				{
					val2 = body(k, val2);
				}
				return val2;
			}, localInit());
			ThreadQueue.Enqueue(tasks[j]);
		}
		tasks[tasks.Length - 1] = new Task<T>((object localData) =>
		{
			T val2 = (T)localData;
			for (int k = fromInclusive + (tasks.Length - 1) * size; k < toExclusive; k++)
			{
				val2 = body(k, val2);
			}
			return val2;
		}, localInit());
		ThreadQueue.Enqueue(tasks[tasks.Length - 1]);
		if (tasks.Length > 0)
		{
			WaitForTasksToComplete(tasks);
			Task<T>[] array = tasks;
			foreach (Task<T> task in array)
			{
				localFinally(task.Result);
			}
			CollectExceptions(tasks);
		}
	}

	public static void ForEach<T>(IEnumerable<T> source, Action<T> body)
	{
		if (body == null)
		{
			throw new ArgumentNullException("body");
		}
		if (Control.DisableParallelization || ThreadQueue.ThreadCount <= 1 || ThreadQueue.IsInWorkerThread)
		{
			foreach (T item in source)
			{
				body(item);
			}
			return;
		}
		if (source is IList<T>)
		{
			IList<T> list = (IList<T>)source;
			For(0, list.Count, (int i) =>
			{
				body(list[i]);
			});
			return;
		}
		int num = 1024;
		List<Task> list2 = new List<Task>();
		IEnumerator<T> enumerator2 = source.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			int pos = 0;
			T[] list3 = new T[num];
			list3[pos++] = enumerator2.Current;
			for (int num2 = 1; num2 < num; num2++)
			{
				if (!enumerator2.MoveNext())
				{
					break;
				}
				list3[pos++] = enumerator2.Current;
			}
			Task task = new Task(() =>
			{
				for (int i = 0; i < pos; i++)
				{
					body(list3[i]);
				}
			});
			ThreadQueue.Enqueue(task);
			list2.Add(task);
			num = Math.Min(65536, num * 2);
		}
		if (list2.Count > 0)
		{
			WaitForTasksToComplete(list2.ToArray());
			CollectExceptions(list2);
		}
	}

	public static void ForEach<TSource, TLocal>(IEnumerable<TSource> source, Func<TLocal> localInit, Func<TSource, TLocal, TLocal> body, Action<TLocal> localFinally)
	{
		if (body == null)
		{
			throw new ArgumentNullException("body");
		}
		if (Control.DisableParallelization || ThreadQueue.ThreadCount <= 1 || ThreadQueue.IsInWorkerThread)
		{
			TLocal val = localInit();
			foreach (TSource item in source)
			{
				val = body(item, val);
			}
			localFinally(val);
			return;
		}
		if (source is IList<TSource>)
		{
			IList<TSource> list = (IList<TSource>)source;
			For(0, list.Count, localInit, (int i, TLocal local) => body(list[i], local), localFinally);
			return;
		}
		int num = 1024;
		List<Task<TLocal>> list2 = new List<Task<TLocal>>();
		IEnumerator<TSource> enumerator2 = source.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			int pos = 0;
			TSource[] list3 = new TSource[num];
			list3[pos++] = enumerator2.Current;
			for (int num2 = 1; num2 < num; num2++)
			{
				if (!enumerator2.MoveNext())
				{
					break;
				}
				list3[pos++] = enumerator2.Current;
			}
			Task<TLocal> task = new Task<TLocal>((object localData) =>
			{
				object obj = localData;
				for (int i = 0; i < pos; i++)
				{
					obj = body(list3[i], (TLocal)obj);
				}
				return (TLocal)obj;
			}, localInit());
			ThreadQueue.Enqueue(task);
			list2.Add(task);
			num = Math.Min(65536, num * 2);
		}
		if (list2.Count > 0)
		{
			Task<TLocal>[] array = list2.ToArray();
			WaitForTasksToComplete(array);
			for (int num3 = 0; num3 < array.Length; num3++)
			{
				localFinally(list2[num3].Result);
			}
			CollectExceptions(array);
		}
	}

	public static void Run(params Action[] actions)
	{
		if (actions == null)
		{
			throw new ArgumentNullException("actions");
		}
		if (actions.Length <= 1)
		{
			if (actions.Length == 1)
			{
				actions[0]();
			}
		}
		else if (Control.DisableParallelization || ThreadQueue.ThreadCount <= 1 || ThreadQueue.IsInWorkerThread)
		{
			for (int i = 0; i < actions.Length; i++)
			{
				actions[i]();
			}
		}
		else
		{
			Invoke(actions);
		}
	}

	internal static void Invoke(params Action[] actions)
	{
		Task[] array = new Task[actions.Length];
		for (int i = 0; i < array.Length; i++)
		{
			Action action = actions[i];
			if (action == null)
			{
				throw new ArgumentException(string.Format(Resources.ArgumentItemNull, "actions"), "actions");
			}
			array[i] = new Task(action);
		}
		ThreadQueue.Enqueue(array);
		WaitForTasksToComplete(array);
		CollectExceptions(array);
	}

	private static void WaitForTasksToComplete(Task[] tasks)
	{
		foreach (Task task in tasks)
		{
			task.Wait();
		}
	}

	private static void CollectExceptions(IEnumerable<Task> tasks)
	{
		List<Exception> list = new List<Exception>();
		foreach (Task task in tasks)
		{
			if (task.IsFaulted)
			{
				list.Add(task.Exception);
			}
		}
		if (list.Count > 0)
		{
			throw new AggregateException(list);
		}
	}
}
