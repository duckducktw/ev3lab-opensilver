using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.WireRouting.HighTowerRouting;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class RouteIterator
{
	private RoutingLineSegment _currentLineSource;

	private LineListType _currentLineType;

	private List<RoutingLineSegment>[] _lineLists;

	internal RouteIterator(RoutingLineSegment startLine, ref LineListType startLineType, List<RoutingLineSegment>[] lineLists)
	{
		_lineLists = lineLists;
		_currentLineSource = startLine;
		_currentLineType = startLineType;
	}

	internal bool MoveTowardsEndPoint(ref RoutingLineSegment lineOut, ref LineListType lineTypeOut)
	{
		if (_currentLineSource.GenerationLineIndex < 0)
		{
			return false;
		}
		_currentLineType = _currentLineType.GetOtherList();
		_currentLineSource = _lineLists[(int)_currentLineType][_currentLineSource.GenerationLineIndex];
		if (lineOut != null)
		{
			lineOut = _currentLineSource;
		}
		lineTypeOut = _currentLineType;
		return true;
	}
}
