using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Target;

public class ExecutionHighlighting
{
	private int[] _lastRawCounts;

	public int MemoryOffset { get; private set; }

	public int MemoryLength { get; private set; }

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public Dictionary<string, ExHighlightInfo> HighlightInfo { get; set; }

	public ExecutionHighlighting()
	{
		HighlightInfo = new Dictionary<string, ExHighlightInfo>();
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public bool IsExHighlightSymbol(string name)
	{
		if (!name.StartsWith("EHBegin:", StringComparison.Ordinal))
		{
			return name.StartsWith("EHEnd:", StringComparison.Ordinal);
		}
		return true;
	}

	public void SetupExHighlightSymbols(IExecutionVI executionVI)
	{
		ExecutionAndDebugVI executionAndDebugVI = executionVI as ExecutionAndDebugVI;
		BuiltPackage package = executionAndDebugVI.DeployedPackage.Package;
		SetupExHighlightSymbols(package.SymbolOffsets);
	}

	public void SetupExHighlightSymbols(Dictionary<string, SymbolInfo> symbols)
	{
		lock (HighlightInfo)
		{
			HighlightInfo.Clear();
			int num = int.MaxValue;
			int num2 = int.MinValue;
			bool flag = false;
			foreach (KeyValuePair<string, SymbolInfo> symbol in symbols)
			{
				if (IsExHighlightSymbol(symbol.Key))
				{
					flag = true;
					if (symbol.Value.Offset < num)
					{
						num = symbol.Value.Offset;
					}
					if (symbol.Value.Offset > num2)
					{
						num2 = symbol.Value.Offset;
					}
				}
			}
			if (flag)
			{
				MemoryOffset = num;
				MemoryLength = num2 - num + 4;
			}
			else
			{
				MemoryOffset = 0;
				MemoryLength = 0;
			}
			_lastRawCounts = new int[MemoryLength / 4];
			foreach (KeyValuePair<string, SymbolInfo> symbol2 in symbols)
			{
				if (IsExHighlightSymbol(symbol2.Key))
				{
					FindOrAddExHighlightSymbolName(symbol2.Key, (symbol2.Value.Offset - MemoryOffset) / 4);
				}
			}
		}
	}

	public void ProcessUpdate(byte[] buffer)
	{
		if (buffer == null || buffer.Length < _lastRawCounts.Length * 4)
		{
			return;
		}
		lock (HighlightInfo)
		{
			for (int i = 0; i < _lastRawCounts.Length; i++)
			{
				_lastRawCounts[i] = BitConverter.ToInt32(buffer, i * 4);
			}
			foreach (KeyValuePair<string, ExHighlightInfo> item in HighlightInfo)
			{
				int num = _lastRawCounts[item.Value.StartTickIndex];
				int num2 = _lastRawCounts[item.Value.EndTickIndex];
				item.Value.IsRunning = num > num2;
				item.Value.RunsSinceLastQuery = num2 - item.Value.LastEndValue;
				item.Value.LastStartValue = num;
				item.Value.LastEndValue = num2;
			}
		}
	}

	public void FindOrAddExHighlightSymbolName(string name, int index)
	{
		string[] array = name.Split(new char[1] { ':' });
		string text = name.Substring(array[0].Length + 1);
		ExHighlightInfo value = null;
		if (!HighlightInfo.TryGetValue(text, out value))
		{
			value = new ExHighlightInfo();
			HighlightInfo.Add(text, value);
			value.VIName = array[1];
			value.SymbolPath = text.Substring(array[1].Length + 1);
		}
		if (name.StartsWith("EHBegin:", StringComparison.Ordinal))
		{
			value.StartTickIndex = index;
		}
		else if (name.StartsWith("EHEnd:", StringComparison.Ordinal))
		{
			value.EndTickIndex = index;
		}
	}
}
