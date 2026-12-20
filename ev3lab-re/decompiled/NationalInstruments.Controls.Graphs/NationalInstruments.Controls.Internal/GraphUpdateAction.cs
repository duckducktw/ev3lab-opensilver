using System;
using System.Collections.Generic;

namespace NationalInstruments.Controls.Internal;

internal sealed class GraphUpdateAction
{
	private Action _update;

	private int _priority;

	private readonly HashSet<int> _invalidatedPlots = new HashSet<int>();

	public int Priority => _priority;

	public HashSet<int> InvalidatedPlots => _invalidatedPlots;

	public Action ChangeUpdateAction(Action update, int priority)
	{
		Action result = null;
		if (_update == null || priority > Priority)
		{
			if (_update == null)
			{
				result = DoUpdate;
			}
			_update = update;
			_priority = priority;
		}
		return result;
	}

	private void DoUpdate()
	{
		_update();
		_update = null;
		_priority = 0;
		_invalidatedPlots.Clear();
	}
}
