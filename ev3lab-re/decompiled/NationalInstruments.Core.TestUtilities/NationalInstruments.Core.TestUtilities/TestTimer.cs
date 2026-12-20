using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NationalInstruments.Core.TestUtilities;

public class TestTimer
{
	private DateTime _startTime;

	private List<int> _times;

	private TestContext _context;

	public string Name { get; private set; }

	public TestTimer(TestContext context, string name)
		: this(context, name, 4)
	{
	}

	public TestTimer(TestContext context, string name, int numberOfLaps)
	{
		_context = context;
		Name = name;
		_times = new List<int>(numberOfLaps);
		_startTime = DateTime.MinValue;
	}

	public void StartTimer()
	{
		_startTime = DateTime.Now;
	}

	public int GetTotalElapsedTime()
	{
		return _times.Sum();
	}

	public List<int> GetElapsedTimes()
	{
		return _times;
	}

	public int StopTimer()
	{
		int num = (int)(DateTime.Now - _startTime).TotalMilliseconds;
		_times.Add(num);
		return num;
	}

	public void NextLap(bool startNextLap)
	{
		DateTime now = DateTime.Now;
		_times.Add((int)(now - _startTime).TotalMilliseconds);
		_startTime = (startNextLap ? now : DateTime.MinValue);
	}
}
