using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using NationalInstruments.LabVIEW.ExecutionFramework;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;
using NationalInstruments.SourceModel.Design;

namespace NationalInstruments.LabVIEW.CoreRuntime;

[Library("VI\\.Lib")]
[SuppressMessage("Microsoft.Naming", "CA1724:TypeNamesShouldNotMatchNamespaces", Justification = "TODO")]
public static class Diagnostics
{
	private static AutoResetEvent _assertSemaphore = new AutoResetEvent(initialState: true);

	private static DebugAssertResult _assertResult = DebugAssertResult.Continue;

	private static AutoResetEvent _assertDone = new AutoResetEvent(initialState: false);

	private static OperationThrottle _logFloodReducer = new OperationThrottle(50);

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private static OperationThrottle _notifyFloodReducer = new OperationThrottle(10);

	[Parameter("call chain")]
	[VirtualInstrument("Call\\ Chain")]
	public static string[] GetCallChain()
	{
		IDataContext[] callStack = ExecutionContextManager.GetCallStack();
		string[] array = new string[callStack.Length];
		for (int i = 0; i < callStack.Length; i++)
		{
			array[i] = callStack[i].Name;
		}
		return array;
	}

	[VirtualInstrument("Log\\ Message")]
	[Obsolete("Use \"Log to Output Pane\" instead.")]
	public static void LogMessage([In] object message)
	{
		LogToOutputWindow(message);
	}

	[VirtualInstrument("Log\\ to\\ Output\\ Pane")]
	public static void LogToOutputWindow([In] object message)
	{
		string fullMessage = CreateMessage(message);
		if (_logFloodReducer.Wait())
		{
			ExecutionHelper.UIDispatcher.BeginInvoke((Action)(() =>
			{
				DebugHostSupport.LogMessage(fullMessage);
				_logFloodReducer.Signal();
			}));
		}
	}

	[VirtualInstrument("Display\\ Debug\\ Assert")]
	[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed", Justification = "Neededforcompiler")]
	public static void DisplayDebugAssert(object message, [Parameter("assertion (F)")] bool assertion)
	{
		if (assertion || WaitHandle.WaitAny(new WaitHandle[2]
		{
			_assertSemaphore,
			ExecutionContextManager.GetCurrentRunContext().AbortEvent
		}) != 0)
		{
			return;
		}
		string fullMessage = CreateMessage(message);
		ExecutionHelper.UIDispatcher.BeginInvoke((Action)(() =>
		{
			DebugHostSupport.DisplayDebugAssert(fullMessage, (DebugAssertResult parameter) =>
			{
				_assertResult = parameter;
				_assertDone.Set();
			});
		}));
		_assertDone.WaitOne();
		if (_assertResult == DebugAssertResult.Abort)
		{
			ExecutionContextManager.GetCurrentRunContext().Abort(new AbortVIException());
		}
		_assertSemaphore.Set();
		if (!ExecutionContextManager.GetCurrentRunContext().Aborting)
		{
			return;
		}
		throw new AbortVIException();
	}

	private static string CreateMessage(object obj)
	{
		string name = ExecutionContextManager.GetCallStack()[0].Name;
		string text = DataToDisplayString(obj, 2048);
		StringBuilder stringBuilder = new StringBuilder(name.Length + text.Length + 5);
		stringBuilder.Append(name).Append(": ").Append(text);
		if (text.EndsWith(Environment.NewLine, StringComparison.Ordinal))
		{
			int length = Environment.NewLine.Length;
			stringBuilder.Remove(stringBuilder.Length - length, length);
		}
		return stringBuilder.ToString();
	}

	public static string DataToDisplayString(object data, int maxLength)
	{
		if (data is Array array)
		{
			StringBuilder stringBuilder = new StringBuilder("[");
			int[] array2 = new int[array.Rank];
			for (int i = 0; i < array.Rank; i++)
			{
				stringBuilder.Append(((i == 0) ? string.Empty : ", ") + array.GetLength(i));
				array2[i] = 0;
			}
			stringBuilder.Append("] ");
			ArrayElementsToDisplayString(stringBuilder, array, 0, array2, maxLength);
			return stringBuilder.ToString();
		}
		if (data is IEnumerable enumerable && !(data is string))
		{
			StringBuilder stringBuilder2 = new StringBuilder("{");
			bool flag = true;
			foreach (object item in enumerable)
			{
				if (!flag)
				{
					stringBuilder2.Append(", ");
				}
				flag = false;
				if (!AppendElementString(stringBuilder2, item, maxLength - 6))
				{
					stringBuilder2.Append("...");
					break;
				}
			}
			stringBuilder2.Append("}");
			return stringBuilder2.ToString();
		}
		string text = ((data == null) ? "[not a reference]" : data.ToString());
		if (text.Length > maxLength)
		{
			if (maxLength > 3)
			{
				return text.Substring(0, maxLength - 3) + "...";
			}
			return string.Empty;
		}
		return text;
	}

	private static bool ArrayElementsToDisplayString(StringBuilder display, Array array, int dimension, int[] indices, int maxLength)
	{
		if (maxLength - display.Length <= 5)
		{
			return false;
		}
		display.Append("{");
		int length = array.GetLength(dimension);
		bool flag = dimension == array.Rank - 1;
		for (int i = 0; i < length; i++)
		{
			indices[dimension] = i;
			if (i != 0)
			{
				display.Append(", ");
			}
			int num = ((i + 1 == length) ? 1 : 6);
			if (!((!flag) ? ArrayElementsToDisplayString(display, array, dimension + 1, indices, maxLength - num) : AppendElementString(display, array.GetValue(indices), maxLength - num)))
			{
				display.Append("...");
				break;
			}
		}
		display.Append("}");
		indices[dimension] = 0;
		return true;
	}

	private static bool AppendElementString(StringBuilder display, object element, int maxLength)
	{
		string text = element as string;
		int num = maxLength - display.Length;
		if (text != null)
		{
			if (text.Length + 2 > num)
			{
				if (num < 5)
				{
					return false;
				}
				text = "\"" + text.Substring(0, num - 5) + "\"...";
			}
			else
			{
				text = "\"" + element.ToString() + "\"";
			}
		}
		else
		{
			text = DataToDisplayString(element, num);
		}
		if (text.Length <= num)
		{
			display.Append(text);
			return true;
		}
		return false;
	}
}
