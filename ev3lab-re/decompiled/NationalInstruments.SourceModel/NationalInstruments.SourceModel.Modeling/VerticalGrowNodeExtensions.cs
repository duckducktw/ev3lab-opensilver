using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling;

public static class VerticalGrowNodeExtensions
{
	public const double NodeTerminalStandardHeight = 14.0;

	public const int MaxVerticalChunkCount = 10000;

	public static void RecalculateNodeHeight(this IViewVerticalGrowNode growNode)
	{
		double num = growNode.TopMargin + (double)growNode.VerticalChunkCount * growNode.VerticalChunkHeight + growNode.BottomMargin;
		if (growNode.Height != num)
		{
			growNode.Height = num;
		}
	}

	public static int EnsureVerticalChunkCount(this IVerticalGrowNode growNode, int desiredChunkCount, GrowNodeResizeDirection direction)
	{
		int val = 0;
		switch (direction)
		{
		case GrowNodeResizeDirection.Bottom:
			val = growNode.GetLargestWiredVerticalChunk() + 1;
			break;
		case GrowNodeResizeDirection.Top:
		{
			int smallestWiredVerticalChunk = growNode.GetSmallestWiredVerticalChunk();
			if (smallestWiredVerticalChunk >= 0)
			{
				val = growNode.VerticalChunkCount - smallestWiredVerticalChunk;
			}
			break;
		}
		}
		desiredChunkCount = Math.Max(desiredChunkCount, val);
		desiredChunkCount = Math.Max(desiredChunkCount, growNode.MinVerticalChunkCount);
		desiredChunkCount = Math.Min(desiredChunkCount, 10000);
		return desiredChunkCount;
	}

	public static int GetSmallestWiredVerticalChunk(this IVerticalGrowNode growNode)
	{
		for (int i = 0; i < growNode.VerticalChunkCount; i++)
		{
			if (growNode.IsChunkWired(i))
			{
				return i;
			}
		}
		return -1;
	}

	public static int GetLargestWiredVerticalChunk(this IVerticalGrowNode growNode)
	{
		for (int num = growNode.VerticalChunkCount - 1; num >= 0; num--)
		{
			if (growNode.IsChunkWired(num))
			{
				return num;
			}
		}
		return -1;
	}

	public static bool IsChunkWired(this IVerticalGrowNode growNode, int chunkIndex)
	{
		if (chunkIndex >= growNode.VerticalChunkCount || chunkIndex < 0)
		{
			return false;
		}
		if (growNode is Wireable wireable)
		{
			int indexOfFirstTerminalInVerticalChunk = growNode.GetIndexOfFirstTerminalInVerticalChunk(chunkIndex);
			for (int i = 0; i < growNode.TerminalsPerVerticalChunk; i++)
			{
				int num = indexOfFirstTerminalInVerticalChunk + i;
				if (num < wireable.WireableTerminals.Count && num >= growNode.FixedTerminalCount)
				{
					Terminal terminal = wireable.WireableTerminals[num];
					if (terminal.ConnectedTerminal != null)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "vert", Justification = "TODO")]
	public static int SetVerticalChunkCount(this IVerticalGrowNode vertGrowNode, int desiredChunkCount, GrowNodeResizeDirection direction)
	{
		vertGrowNode.CheckChunkCountConsistency();
		int num = vertGrowNode.EnsureVerticalChunkCount(desiredChunkCount, direction);
		for (bool flag = true; flag && num > vertGrowNode.VerticalChunkCount; flag = direction switch
		{
			GrowNodeResizeDirection.Top => vertGrowNode.InsertVerticalChunk(0), 
			GrowNodeResizeDirection.Bottom => vertGrowNode.InsertVerticalChunk(vertGrowNode.VerticalChunkCount), 
			_ => false, 
		})
		{
		}
		for (bool flag2 = true; flag2 && num < vertGrowNode.VerticalChunkCount; flag2 = direction switch
		{
			GrowNodeResizeDirection.Top => vertGrowNode.DeleteVerticalChunk(0), 
			GrowNodeResizeDirection.Bottom => vertGrowNode.DeleteVerticalChunk(vertGrowNode.VerticalChunkCount - 1), 
			_ => false, 
		})
		{
		}
		return vertGrowNode.VerticalChunkCount;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "vert", Justification = "TODO")]
	public static bool InsertVerticalChunk(this IVerticalGrowNode vertGrowNode, int chunkIndex)
	{
		if (!(vertGrowNode is Wireable wireable))
		{
			return false;
		}
		int num = vertGrowNode.VerticalChunkCount + 1;
		if (num >= 10000)
		{
			return false;
		}
		if (chunkIndex >= num)
		{
			chunkIndex = vertGrowNode.VerticalChunkCount;
		}
		int num2 = vertGrowNode.GetIndexOfFirstTerminalInVerticalChunk(chunkIndex);
		if (num2 <= wireable.WireableTerminals.Count && num2 >= vertGrowNode.FixedTerminalCount)
		{
			List<WireableTerminal> newTerminals = new List<WireableTerminal>(vertGrowNode.TerminalsPerVerticalChunk);
			vertGrowNode.CreateOneChunkOfTerminalsVertical(ref newTerminals);
			FixTerminalIDsBeforeInsert(vertGrowNode, newTerminals, chunkIndex);
			if (vertGrowNode is IViewVerticalGrowNode viewVertGrowNode)
			{
				FixTerminalPositions(viewVertGrowNode, newTerminals, chunkIndex);
			}
			foreach (WireableTerminal item in newTerminals)
			{
				wireable.WireableTerminals.Insert(num2, item);
				num2++;
			}
			vertGrowNode.VerticalChunkCount = num;
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "vert", Justification = "TODO")]
	public static bool DeleteVerticalChunk(this IVerticalGrowNode vertGrowNode, int chunkIndex)
	{
		if (!(vertGrowNode is Wireable wireable))
		{
			return false;
		}
		if (vertGrowNode.IsChunkWired(chunkIndex) || chunkIndex < 0 || chunkIndex >= vertGrowNode.VerticalChunkCount)
		{
			return false;
		}
		int indexOfFirstTerminalInVerticalChunk = vertGrowNode.GetIndexOfFirstTerminalInVerticalChunk(chunkIndex);
		if (indexOfFirstTerminalInVerticalChunk < wireable.WireableTerminals.Count && indexOfFirstTerminalInVerticalChunk >= vertGrowNode.FixedTerminalCount)
		{
			for (int i = 0; i < vertGrowNode.TerminalsPerVerticalChunk; i++)
			{
				wireable.WireableTerminals.RemoveAt(indexOfFirstTerminalInVerticalChunk);
			}
			FixTerminalIDsAfterDelete(vertGrowNode, chunkIndex);
			if (vertGrowNode is IViewVerticalGrowNode viewVerticalGrowNode)
			{
				double deletedChunkTopOffset = viewVerticalGrowNode.TopMargin + (double)chunkIndex * viewVerticalGrowNode.VerticalChunkHeight;
				foreach (WireableTerminal item in wireable.WireableTerminals.Where((WireableTerminal t) => t.Top >= deletedChunkTopOffset))
				{
					item.Top -= viewVerticalGrowNode.VerticalChunkHeight;
				}
			}
			vertGrowNode.VerticalChunkCount--;
			return true;
		}
		return false;
	}

	public static void CheckChunkCountConsistency(this IVerticalGrowNode verticalGrowNode)
	{
		int num = verticalGrowNode.VerticalChunkCount * verticalGrowNode.TerminalsPerVerticalChunk + verticalGrowNode.FixedTerminalCount;
		int count = (verticalGrowNode as Node).Terminals.Count;
		if (num != count)
		{
			throw new InvalidOperationException("The grow node's terminal count is not consistent with its chunk count.");
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "vert", Justification = "TODO")]
	public static int GetIndexOfFirstTerminalInVerticalChunk(this IVerticalGrowNode vertGrowNode, int chunk)
	{
		return vertGrowNode.FixedTerminalCount + chunk * vertGrowNode.TerminalsPerVerticalChunk;
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public static string CreateTerminalIDString(int chunk, int terminalIndex)
	{
		return string.Format(CultureInfo.InvariantCulture, "c{0}t{1}v", new object[2] { chunk, terminalIndex });
	}

	private static void FixTerminalPositions(IViewVerticalGrowNode viewVertGrowNode, List<WireableTerminal> newTerminals, int chunkIndex)
	{
		Wireable wireable = viewVertGrowNode as Wireable;
		double chunkTopOffset = viewVertGrowNode.TopMargin + (double)chunkIndex * viewVertGrowNode.VerticalChunkHeight;
		double num = chunkTopOffset;
		double num2 = chunkTopOffset;
		foreach (WireableTerminal item in wireable.WireableTerminals.Where((WireableTerminal t, int i) => t.Top > chunkTopOffset || (t.Top == chunkTopOffset && i >= viewVertGrowNode.FixedTerminalCount)))
		{
			item.Top += viewVertGrowNode.VerticalChunkHeight;
		}
		foreach (WireableTerminal newTerminal in newTerminals)
		{
			if (newTerminal.Direction == Direction.Input)
			{
				newTerminal.Top = num;
				num += 14.0;
				continue;
			}
			if (newTerminal.Direction == Direction.Output)
			{
				newTerminal.Top = num2;
				num2 += 14.0;
				continue;
			}
			throw new InvalidOperationException("Unable to insert terminal that is not an input or output terminal");
		}
	}

	private static void FixTerminalIDsBeforeInsert(IVerticalGrowNode vertGrowNode, List<WireableTerminal> newTerminals, int chunkIndex)
	{
		int num = 0;
		foreach (WireableTerminal newTerminal in newTerminals)
		{
			newTerminal.Identifier = CreateTerminalIDString(chunkIndex, num);
			num++;
		}
		FixTerminalIDsBelowChunkIndex(vertGrowNode, chunkIndex, inserting: true);
	}

	private static void FixTerminalIDsAfterDelete(IVerticalGrowNode vertGrowNode, int chunkIndex)
	{
		FixTerminalIDsBelowChunkIndex(vertGrowNode, chunkIndex, inserting: false);
	}

	private static void FixTerminalIDsBelowChunkIndex(IVerticalGrowNode vertGrowNode, int chunkIndex, bool inserting)
	{
		Wireable wireable = vertGrowNode as Wireable;
		int num = 0;
		if (inserting)
		{
			num = 1;
		}
		int firstTerminalIndexInChunkBelowNewChunk = vertGrowNode.GetIndexOfFirstTerminalInVerticalChunk(chunkIndex);
		int num2 = chunkIndex;
		int num3 = 0;
		foreach (WireableTerminal item in wireable.WireableTerminals.Where((WireableTerminal t, int i) => i >= firstTerminalIndexInChunkBelowNewChunk))
		{
			item.Identifier = CreateTerminalIDString(num2 + num, num3);
			num3++;
			if (num3 % vertGrowNode.TerminalsPerVerticalChunk == 0)
			{
				num2++;
				num3 = 0;
			}
		}
	}
}
