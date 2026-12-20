using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Reflection;
using MathNet.Numerics.LinearAlgebra.Generic.Solvers.Status;
using MathNet.Numerics.Properties;

namespace MathNet.Numerics.LinearAlgebra.Complex.Solvers.Iterative;

public sealed class CompositeSolver : IIterativeSolver
{
	public sealed class DoubleComparer : IComparer<double>
	{
		public int Compare(double x, double y)
		{
			return x.CompareTo(y, 1L);
		}
	}

	private static readonly ICalculationStatus NonRunningStatus = default(CalculationIndetermined);

	private static readonly ICalculationStatus RunningStatus = default(CalculationRunning);

	private static readonly Dictionary<double, List<IIterativeSolverSetup>> SolverSetups = new Dictionary<double, List<IIterativeSolverSetup>>();

	private readonly List<IIterativeSolver> _solvers = new List<IIterativeSolver>();

	private ICalculationStatus _status = NonRunningStatus;

	private IIterator _iterator;

	private bool _hasBeenStopped;

	private IIterativeSolver _currentSolver;

	public ICalculationStatus IterationResult => _status;

	public static void LoadSolverInformation()
	{
		LoadSolverInformation(new Type[0]);
	}

	public static void LoadSolverInformation(Type[] typesToExclude)
	{
		LoadSolverInformationFromAssembly(Assembly.GetExecutingAssembly(), typesToExclude);
	}

	public static void LoadSolverInformationFromAssembly(string assemblyLocation)
	{
		LoadSolverInformationFromAssembly(assemblyLocation, new Type[0]);
	}

	public static void LoadSolverInformationFromAssembly(string assemblyLocation, params Type[] typesToExclude)
	{
		if (assemblyLocation == null)
		{
			throw new ArgumentNullException("assemblyLocation");
		}
		if (assemblyLocation.Length == 0)
		{
			throw new ArgumentException();
		}
		if (!File.Exists(assemblyLocation))
		{
			throw new FileNotFoundException();
		}
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(assemblyLocation);
		AssemblyName assemblyRef = new AssemblyName(fileNameWithoutExtension);
		Assembly assembly = Assembly.Load(assemblyRef);
		LoadSolverInformationFromAssembly(assembly, typesToExclude);
	}

	public static void LoadSolverInformationFromAssembly(AssemblyName assemblyName)
	{
		LoadSolverInformationFromAssembly(assemblyName, new Type[0]);
	}

	public static void LoadSolverInformationFromAssembly(AssemblyName assemblyName, params Type[] typesToExclude)
	{
		if (assemblyName == null)
		{
			throw new ArgumentNullException("assemblyName");
		}
		Assembly assembly = Assembly.Load(assemblyName);
		LoadSolverInformationFromAssembly(assembly, typesToExclude);
	}

	public static void LoadSolverInformationFromAssembly(Type typeInAssembly)
	{
		LoadSolverInformationFromAssembly(typeInAssembly, new Type[0]);
	}

	public static void LoadSolverInformationFromAssembly(Type typeInAssembly, params Type[] typesToExclude)
	{
		if ((object)typeInAssembly == null)
		{
			throw new ArgumentNullException("typeInAssembly");
		}
		LoadSolverInformationFromAssembly(typeInAssembly.Assembly, typesToExclude);
	}

	public static void LoadSolverInformationFromAssembly(Assembly assembly)
	{
		LoadSolverInformationFromAssembly(assembly, new Type[0]);
	}

	public static void LoadSolverInformationFromAssembly(Assembly assembly, params Type[] typesToExclude)
	{
		if ((object)assembly == null)
		{
			throw new ArgumentNullException("Assembly");
		}
		if (typesToExclude == null)
		{
			throw new ArgumentNullException("typesToExclude");
		}
		List<Type> source = new List<Type>(typesToExclude);
		List<Type> list = new List<Type>();
		foreach (Type item in from type in assembly.GetTypes()
			where !type.IsAbstract && !type.IsEnum && !type.IsInterface && type.IsVisible
			select type)
		{
			list.Clear();
			list.AddRange(item.GetInterfaces());
			if (!list.Any((Type match) => typeof(IIterativeSolverSetup).IsAssignableFrom(match)))
			{
				continue;
			}
			IIterativeSolverSetup setup;
			try
			{
				setup = (IIterativeSolverSetup)Activator.CreateInstance(item);
			}
			catch (ArgumentException)
			{
				continue;
			}
			catch (NotSupportedException)
			{
				continue;
			}
			catch (TargetInvocationException)
			{
				continue;
			}
			catch (MethodAccessException)
			{
				continue;
			}
			catch (MissingMethodException)
			{
				continue;
			}
			catch (MemberAccessException)
			{
				continue;
			}
			catch (TypeLoadException)
			{
				continue;
			}
			if (!source.Any((Type match) => match.IsAssignableFrom(setup.SolverType) || match.IsAssignableFrom(setup.PreconditionerType)))
			{
				double key = setup.SolutionSpeed / setup.Reliability;
				if (!SolverSetups.ContainsKey(key))
				{
					SolverSetups.Add(key, new List<IIterativeSolverSetup>());
				}
				List<IIterativeSolverSetup> list2 = SolverSetups[key];
				list2.Add(setup);
			}
		}
	}

	public CompositeSolver()
		: this(null)
	{
	}

	public CompositeSolver(IIterator iterator)
	{
		_iterator = iterator;
	}

	public void SetIterator(IIterator iterator)
	{
		_iterator = iterator;
	}

	public void StopSolve()
	{
		_hasBeenStopped = true;
		if (_currentSolver != null)
		{
			_currentSolver.StopSolve();
		}
	}

	public Vector Solve(Matrix matrix, Vector vector)
	{
		if (vector == null)
		{
			throw new ArgumentNullException();
		}
		Vector result = new DenseVector(matrix.RowCount);
		Solve(matrix, vector, result);
		return result;
	}

	public void Solve(Matrix matrix, Vector input, Vector result)
	{
		_hasBeenStopped = false;
		_currentSolver = null;
		if (matrix == null)
		{
			throw new ArgumentNullException("matrix");
		}
		if (matrix.RowCount != matrix.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixSquare, "matrix");
		}
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (result.Count != input.Count)
		{
			throw new ArgumentException(Resources.ArgumentVectorsSameLength);
		}
		if (_iterator == null)
		{
			_iterator = Iterator.CreateDefault();
		}
		if (_solvers.Count == 0)
		{
			LoadSolvers();
		}
		Vector vector = (Vector)input.Clone();
		Vector vector2 = (Vector)result.Clone();
		foreach (IIterativeSolver item in _solvers.TakeWhile((IIterativeSolver solver) => !_hasBeenStopped))
		{
			IIterativeSolver iterativeSolver = (_currentSolver = item);
			try
			{
				_iterator.ResetToPrecalculationState();
				iterativeSolver.SetIterator(_iterator);
				iterativeSolver.Solve(matrix, vector, vector2);
			}
			catch (Exception)
			{
				input.CopyTo(vector);
				_status = RunningStatus;
				continue;
			}
			if (_iterator.Status is CalculationConverged)
			{
				vector2.CopyTo(result);
				break;
			}
			if (_iterator.Status is CalculationStoppedWithoutConvergence)
			{
				vector2.CopyTo(result);
			}
			else
			{
				input.CopyTo(vector);
			}
		}
		_currentSolver = null;
		_status = _iterator.Status;
	}

	private void LoadSolvers()
	{
		if (SolverSetups.Count == 0)
		{
			throw new Exception("IIterativeSolverSetup objects not found");
		}
		foreach (IIterativeSolverSetup item in (from pair in SolverSetups.OrderBy((KeyValuePair<double, List<IIterativeSolverSetup>> solver) => solver.Key, new DoubleComparer())
			select pair.Value).SelectMany((List<IIterativeSolverSetup> setups) => setups))
		{
			_solvers.Add(item.CreateNew());
		}
	}

	public Matrix Solve(Matrix matrix, Matrix input)
	{
		if (matrix == null)
		{
			throw new ArgumentNullException("matrix");
		}
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		Matrix result = (Matrix)matrix.CreateMatrix(input.RowCount, input.ColumnCount);
		Solve(matrix, input, result);
		return result;
	}

	public void Solve(Matrix matrix, Matrix input, Matrix result)
	{
		if (matrix == null)
		{
			throw new ArgumentNullException("matrix");
		}
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		if (result == null)
		{
			throw new ArgumentNullException("result");
		}
		if (matrix.RowCount != input.RowCount || input.RowCount != result.RowCount || input.ColumnCount != result.ColumnCount)
		{
			throw new ArgumentException(Resources.ArgumentMatrixDimensions);
		}
		for (int i = 0; i < input.ColumnCount; i++)
		{
			Vector vector = Solve(matrix, (Vector)input.Column(i));
			foreach (Tuple<int, System.Numerics.Complex> item in vector.GetIndexedEnumerator())
			{
				result.At(item.Item1, i, item.Item2);
			}
		}
	}
}
