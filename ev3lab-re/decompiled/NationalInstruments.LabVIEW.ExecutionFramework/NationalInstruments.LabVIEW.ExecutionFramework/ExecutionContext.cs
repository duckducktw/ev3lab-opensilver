using System.Collections.Generic;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

internal class ExecutionContext
{
	private RunContext _runContext;

	private Stack<IDataContext> _callStack;

	internal RunContext RunContext => _runContext;

	internal bool DoingRun { get; private set; }

	internal void InitNestedCall(Stack<IDataContext> callStack, RunContext runContext)
	{
		_callStack = callStack;
		_runContext = runContext;
	}

	internal IDataContext InitRun(RunContext runContext)
	{
		_runContext = runContext;
		DoingRun = true;
		return runContext.TopLevelDataContext;
	}

	internal ExecutionContext()
		: this(new Stack<IDataContext>())
	{
	}

	internal ExecutionContext(Stack<IDataContext> callStack)
	{
		_callStack = callStack;
		_runContext = null;
		DoingRun = false;
	}

	internal void Clear()
	{
		_callStack.Clear();
		_runContext = null;
		DoingRun = false;
	}

	public void PushCall(IDataContext dataContext)
	{
		DoingRun = false;
		if (_runContext == null)
		{
			_runContext = new RunContext(dataContext);
		}
		_callStack.Push(dataContext);
	}

	public void PopCall(IDataContext dataContext)
	{
		if (dataContext != _callStack.Pop())
		{
			throw new ExecutionException("Calls returned out of order");
		}
	}

	public IDataContext[] GetCallStack()
	{
		return _callStack.ToArray();
	}

	public Stack<IDataContext> DuplicateCallStack()
	{
		Stack<IDataContext> stack = new Stack<IDataContext>(_callStack.Count);
		IDataContext[] array = _callStack.ToArray();
		for (int num = array.Length - 1; num >= 0; num--)
		{
			stack.Push(array[num]);
		}
		return stack;
	}
}
