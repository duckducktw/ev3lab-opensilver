using System;
using System.Collections.Generic;
using System.Linq;
using MathNet.Numerics.LinearAlgebra.Complex32.Solvers.StopCriterium;
using MathNet.Numerics.LinearAlgebra.Generic.Solvers.Status;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Complex32.Solvers;

public sealed class Iterator : IIterator
{
	private static readonly ICalculationStatus DefaultStatus = default(CalculationIndetermined);

	private readonly Dictionary<Type, IIterationStopCriterium> _stopCriterias = new Dictionary<Type, IIterationStopCriterium>();

	private ICalculationStatus _status = DefaultStatus;

	private bool _wasIterationCancelled;

	internal int NumberOfCriteria => _stopCriterias.Count;

	internal IEnumerator<IIterationStopCriterium> StoredStopCriteria => _stopCriterias.Select((KeyValuePair<Type, IIterationStopCriterium> criterium) => criterium.Value).GetEnumerator();

	public ICalculationStatus Status => _status;

	public static IIterator CreateDefault()
	{
		Iterator iterator = new Iterator();
		iterator.Add(new FailureStopCriterium());
		iterator.Add(new DivergenceStopCriterium());
		iterator.Add(new IterationCountStopCriterium());
		iterator.Add(new ResidualStopCriterium());
		return iterator;
	}

	public Iterator()
		: this(null)
	{
	}

	public Iterator(IEnumerable<IIterationStopCriterium> stopCriteria)
	{
		if (stopCriteria == null)
		{
			return;
		}
		foreach (IIterationStopCriterium item in stopCriteria.Where((IIterationStopCriterium stopCriterium) => stopCriterium != null))
		{
			Add(item);
		}
	}

	public void Add(IIterationStopCriterium stopCriterium)
	{
		if (stopCriterium == null)
		{
			throw new ArgumentNullException("stopCriterium");
		}
		if (_stopCriterias.ContainsKey(stopCriterium.GetType()))
		{
			throw new ArgumentException(Resources.StopCriteriumDuplicate);
		}
		_stopCriterias.Add(stopCriterium.GetType(), stopCriterium);
	}

	public void Remove(IIterationStopCriterium stopCriterium)
	{
		if (stopCriterium == null)
		{
			throw new ArgumentNullException("stopCriterium");
		}
		if (_stopCriterias.ContainsKey(stopCriterium.GetType()))
		{
			_stopCriterias.Remove(stopCriterium.GetType());
		}
	}

	public bool Contains(IIterationStopCriterium stopCriterium)
	{
		if (stopCriterium != null)
		{
			return _stopCriterias.ContainsKey(stopCriterium.GetType());
		}
		return false;
	}

	public void IterationCancelled()
	{
		_wasIterationCancelled = true;
		_status = default(CalculationCancelled);
	}

	public void DetermineStatus(int iterationNumber, Vector solutionVector, Vector sourceVector, Vector residualVector)
	{
		if (_stopCriterias.Count == 0)
		{
			throw new ArgumentException(Resources.StopCriteriumMissing);
		}
		if (iterationNumber < 0)
		{
			throw new ArgumentOutOfRangeException("iterationNumber");
		}
		if (solutionVector == null)
		{
			throw new ArgumentNullException("solutionVector");
		}
		if (sourceVector == null)
		{
			throw new ArgumentNullException("sourceVector");
		}
		if (residualVector == null)
		{
			throw new ArgumentNullException("residualVector");
		}
		if (_wasIterationCancelled)
		{
			return;
		}
		foreach (IIterationStopCriterium item in _stopCriterias.Select((KeyValuePair<Type, IIterationStopCriterium> pair) => pair.Value))
		{
			item.DetermineStatus(iterationNumber, solutionVector, sourceVector, residualVector);
			ICalculationStatus status = item.Status;
			if (!(status is CalculationRunning) && !(status is CalculationIndetermined))
			{
				_status = status;
				return;
			}
		}
		if (!(_status is CalculationRunning))
		{
			_status = default(CalculationRunning);
		}
	}

	public void ResetToPrecalculationState()
	{
		_wasIterationCancelled = false;
		_status = DefaultStatus;
		foreach (IIterationStopCriterium item in _stopCriterias.Select((KeyValuePair<Type, IIterationStopCriterium> pair) => pair.Value))
		{
			item.ResetToPrecalculationState();
		}
	}

	public IIterator Clone()
	{
		List<IIterationStopCriterium> stopCriteria = (from pair in _stopCriterias
			select pair.Value into stopCriterium
			select stopCriterium.Clone()).ToList();
		return new Iterator(stopCriteria);
	}
}
