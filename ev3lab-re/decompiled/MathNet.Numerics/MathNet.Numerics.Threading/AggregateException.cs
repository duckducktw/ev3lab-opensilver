using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace MathNet.Numerics.Threading;

public class AggregateException : Exception
{
	private readonly IList<Exception> _exceptions = new List<Exception>();

	public ReadOnlyCollection<Exception> InnerExceptions => new ReadOnlyCollection<Exception>(_exceptions);

	public AggregateException(IEnumerable<Exception> exceptions)
	{
		foreach (Exception exception in exceptions)
		{
			_exceptions.Add(exception);
		}
	}
}
