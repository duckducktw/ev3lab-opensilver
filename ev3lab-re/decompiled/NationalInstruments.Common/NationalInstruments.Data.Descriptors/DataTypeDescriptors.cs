using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using NationalInstruments.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Descriptors;

public static class DataTypeDescriptors
{
	private sealed class DescriptorEntry
	{
		private object _instance;

		private Type _descriptorType;

		public Type DescriptorType
		{
			get
			{
				return _descriptorType;
			}
			set
			{
				_descriptorType = value;
				if (!_descriptorType.ContainsGenericParameters)
				{
					_instance = InstantiateType(_descriptorType);
				}
			}
		}

		public object Instance => _instance;
	}

	private enum ConversionCost
	{
		Lossless = 1,
		Normal = 10,
		CrossContinuous = 100,
		Maximum = 1000
	}

	private sealed class ConversionPath
	{
		public static readonly ConversionPath Invalid = new ConversionPath(ConversionCost.Maximum);

		private readonly int _cost;

		private readonly uint _signedSizeChange;

		private readonly object _converter;

		private readonly Type[] _path;

		private static readonly IGenericMaker<Func<ConversionPath, ConversionPath, object>> CreateIntermediateConverterMaker = GenericMemberUtility.CreateMethodMaker<ConversionPath, ConversionPath, object>(new Expression<Func<object>>[1]
		{
			() => CreateIntermediateConverter<object, object, object>(null, null)
		});

		public int Cost => _cost;

		public uint SignedSizeChange => _signedSizeChange;

		public object Converter => _converter;

		public IList<Type> Path => _path;

		public bool IsValid => !object.ReferenceEquals(_converter, null);

		public ConversionPath(Type dataType, Type resultType, object converter, ConversionCost cost, uint signedSizeChange)
			: this((int)cost, signedSizeChange, converter, dataType, resultType)
		{
		}

		private ConversionPath(ConversionCost cost)
			: this((int)cost, 0u, null, Type.EmptyTypes)
		{
		}

		private ConversionPath(int cost, uint signedSizeChange, object converter, params Type[] path)
		{
			_cost = cost;
			_signedSizeChange = signedSizeChange;
			_converter = converter;
			_path = path;
		}

		public Type GetLeadingType(bool end)
		{
			int num = (end ? (_path.Length - 1) : 0);
			return _path[num];
		}

		public ConversionPath Append(ConversionPath other)
		{
			Type type = _path[0];
			Type type2 = other._path[0];
			Type type3 = other._path[other._path.Length - 1];
			ConversionPathDictionary conversionPathDictionary = _typeConverters[type];
			if (!conversionPathDictionary.TryGetValue(type3, out var instance))
			{
				Log.Info("Data Type Conversions", "Creating indirect conversion from {0} to {1} via {2}.", type.GetDisplayName(), type3.GetDisplayName(), type2.GetDisplayName());
				Func<ConversionPath, ConversionPath, object> func = CreateIntermediateConverterMaker.Make(type, type2, type3);
				object converter = func(this, other);
				Type[] array = new Type[_path.Length + other._path.Length - 1];
				Array.Copy(_path, 0, array, 0, _path.Length);
				Array.Copy(other._path, 1, array, _path.Length, other._path.Length - 1);
				int cost = _cost + other._cost;
				uint signedSizeChange = 1 + _signedSizeChange + other._signedSizeChange;
				instance = new ConversionPath(cost, signedSizeChange, converter, array);
				conversionPathDictionary.Update(type3, instance);
			}
			return instance;
		}

		private static object CreateIntermediateConverter<TData, TIntermediate, TResult>(ConversionPath firstResult, ConversionPath secondResult)
		{
			IOpConversion<TData, TIntermediate> opConversion = firstResult.Converter.AssertType<IOpConversion<TData, TIntermediate>>(new string[0]);
			IOpConversion<TIntermediate, TResult> opConversion2 = secondResult.Converter.AssertType<IOpConversion<TIntermediate, TResult>>(new string[0]);
			IOpLosslessConversion<TData, TIntermediate> opLosslessConversion = opConversion as IOpLosslessConversion<TData, TIntermediate>;
			IOpLosslessConversion<TIntermediate, TResult> opLosslessConversion2 = opConversion2 as IOpLosslessConversion<TIntermediate, TResult>;
			return (opLosslessConversion != null && opLosslessConversion2 != null) ? ((object)new IntermediateLosslessConverter<TData, TIntermediate, TResult>(opLosslessConversion, opLosslessConversion2)) : ((object)new IntermediateNormalConverter<TData, TIntermediate, TResult>(opConversion, opConversion2));
		}
	}

	private sealed class ConversionPathDictionary
	{
		private readonly Dictionary<Type, ConversionPath> _conversions = new Dictionary<Type, ConversionPath>();

		private readonly IList<Type> _toKeys = new List<Type>();

		private readonly IList<Type> _fromKeys = new List<Type>();

		private readonly Type _dataType;

		private int _minimumCost = 1000;

		private Type _descriptorType;

		private bool _isContinuous;

		private int _signedBitCount;

		private static readonly IGenericMaker<Func<object, int>> _getSignedBitCountMaker = GenericMemberUtility.CreateMethodMaker<object, int>(new Expression<Func<int>>[1]
		{
			() => GetSignedBitCount<object>(null)
		}).DisableCaching();

		public int Count => _conversions.Count;

		public int MinimumCost
		{
			get
			{
				EnsureDescriptorConversions();
				return _minimumCost;
			}
		}

		public ConversionPath this[Type resultType] => _conversions[resultType];

		public ConversionPathDictionary(Type dataType)
		{
			_dataType = dataType;
		}

		public IList<Type> GetKeys(bool isForwardSearch)
		{
			EnsureDescriptorConversions();
			return isForwardSearch ? _toKeys : _fromKeys;
		}

		public bool ContainsKey(Type resultType)
		{
			return _conversions.ContainsKey(resultType);
		}

		public bool TryGetValue(Type resultType, out ConversionPath instance)
		{
			return _conversions.TryGetValue(resultType, out instance);
		}

		public void Update(Type resultType, ConversionPath instance)
		{
			bool flag = _conversions.ContainsKey(resultType);
			if (!flag || instance.Cost < _conversions[resultType].Cost)
			{
				if (instance.Cost < _minimumCost)
				{
					_minimumCost = instance.Cost;
				}
				Log.Verbose("Data Type Conversions", "Updating conversion from {0} to {1} to use {2}.", _dataType.GetDisplayName(), resultType.GetDisplayName(), instance.Converter ?? "<null>");
				_conversions[resultType] = instance;
				if (!flag)
				{
					_toKeys.Add(resultType);
					ConversionPathDictionary conversionPathDictionary = _typeConverters[resultType];
					conversionPathDictionary._fromKeys.Add(_dataType);
				}
			}
		}

		private void EnsureDescriptorConversions()
		{
			if ((object)_descriptorType == null)
			{
				DescriptorEntry descriptorEntry = UnlockedGetFixedDescriptorEntry(_dataType);
				_descriptorType = descriptorEntry.DescriptorType;
				if ((object)_descriptorType == null)
				{
					_descriptorType = typeof(object);
					_isContinuous = false;
					_signedBitCount = 0;
					return;
				}
				Log.Verbose("Data Type Conversions", "Examining {0} descriptor {1} for conversions.", _dataType.GetDisplayName(), _descriptorType.GetDisplayName());
				Type type = typeof(IOpContinuous<>).MakeGenericType(_dataType);
				_isContinuous = type.IsAssignableFrom(_descriptorType);
				_signedBitCount = _getSignedBitCountMaker.Make(_dataType)(descriptorEntry.Instance);
				object instance = descriptorEntry.Instance;
				AddDirectConversions(instance, ConversionCost.Lossless, LosslessConversionType);
				AddDirectConversions(instance, ConversionCost.Normal, NormalConversionType);
			}
		}

		private void AddDirectConversions(object converter, ConversionCost cost, Type conversionType)
		{
			ReadOnlyCollection<TypeArgumentAssignments> assignedTypeArguments = GenericMemberUtility.GetAssignedTypeArguments(conversionType, _descriptorType);
			foreach (TypeArgumentAssignments item in assignedTypeArguments)
			{
				Type type = item.Assignments[0];
				Type type2 = item.Assignments[1];
				ConversionPathDictionary conversionPathDictionary = _typeConverters[type];
				ConversionPathDictionary conversionPathDictionary2 = _typeConverters[type2];
				conversionPathDictionary.EnsureDescriptorConversions();
				conversionPathDictionary2.EnsureDescriptorConversions();
				ConversionCost cost2 = ((conversionPathDictionary._isContinuous != conversionPathDictionary2._isContinuous) ? ConversionCost.CrossContinuous : cost);
				uint signedSizeChange = uint.MaxValue;
				if (Math.Sign(conversionPathDictionary._signedBitCount) != Math.Sign(conversionPathDictionary2._signedBitCount))
				{
					int num = Math.Abs(conversionPathDictionary._signedBitCount);
					int num2 = Math.Abs(conversionPathDictionary2._signedBitCount);
					if (num >= num2)
					{
						signedSizeChange = (uint)(num + num - num2);
					}
				}
				ConversionPath instance = new ConversionPath(type, type2, converter, cost2, signedSizeChange);
				conversionPathDictionary.Update(type2, instance);
			}
		}

		private static int GetSignedBitCount<T>(IDataTypeDescriptor<T> descriptor)
		{
			if (!(descriptor is IOpBitwise<T> opBitwise))
			{
				return 0;
			}
			if (!(descriptor is IOpSigned<T>))
			{
				return opBitwise.BitCount;
			}
			return -opBitwise.BitCount;
		}
	}

	private abstract class IntermediateConverterBase<TData, TIntermediate, TResult>
	{
		protected abstract IOpConversion<TData, TIntermediate> FirstConverter { get; }

		protected abstract IOpConversion<TIntermediate, TResult> SecondConverter { get; }

		public ConversionResult TryConvert(TData value, out TResult result)
		{
			ConversionResult conversionResult = FirstConverter.TryConvert(value, out var result2);
			ConversionResult conversionResult2 = SecondConverter.TryConvert(result2, out result);
			if (conversionResult < conversionResult2)
			{
				return conversionResult2;
			}
			return conversionResult;
		}
	}

	private sealed class IntermediateNormalConverter<TData, TIntermediate, TResult> : IntermediateConverterBase<TData, TIntermediate, TResult>, IOpConversion<TData, TResult>
	{
		private readonly IOpConversion<TData, TIntermediate> _firstConverter;

		private readonly IOpConversion<TIntermediate, TResult> _secondConverter;

		protected override IOpConversion<TData, TIntermediate> FirstConverter => _firstConverter;

		protected override IOpConversion<TIntermediate, TResult> SecondConverter => _secondConverter;

		public IntermediateNormalConverter(IOpConversion<TData, TIntermediate> firstConverter, IOpConversion<TIntermediate, TResult> secondConverter)
		{
			_firstConverter = firstConverter;
			_secondConverter = secondConverter;
		}

		public override string ToString()
		{
			return "IOpConversion<" + typeof(TData).GetDisplayName() + ", " + typeof(TResult).GetDisplayName() + ">";
		}
	}

	private sealed class IntermediateLosslessConverter<TData, TIntermediate, TResult> : IntermediateConverterBase<TData, TIntermediate, TResult>, IOpLosslessConversion<TData, TResult>, IOpConversion<TData, TResult>
	{
		private readonly IOpLosslessConversion<TData, TIntermediate> _firstConverter;

		private readonly IOpLosslessConversion<TIntermediate, TResult> _secondConverter;

		protected override IOpConversion<TData, TIntermediate> FirstConverter => _firstConverter;

		protected override IOpConversion<TIntermediate, TResult> SecondConverter => _secondConverter;

		public IntermediateLosslessConverter(IOpLosslessConversion<TData, TIntermediate> firstConverter, IOpLosslessConversion<TIntermediate, TResult> secondConverter)
		{
			_firstConverter = firstConverter;
			_secondConverter = secondConverter;
		}

		public TResult Convert(TData value)
		{
			TIntermediate value2 = _firstConverter.Convert(value);
			return _secondConverter.Convert(value2);
		}

		public override string ToString()
		{
			return "IOpLosslessConversion<" + typeof(TData).GetDisplayName() + ", " + typeof(TResult).GetDisplayName() + ">";
		}
	}

	private sealed class ConversionSearch : IEquatable<ConversionSearch>, IComparable<ConversionSearch>
	{
		private readonly ConversionPath[] _conversions;

		private readonly IList<Type>[] _paths;

		private readonly int _frontierIndex;

		private readonly int _directedEstimatedCost;

		private readonly uint _signedSizeChange;

		private readonly int _hashCode;

		public bool IsForwardSearch => _directedEstimatedCost > 0;

		public int EstimatedCost => Math.Abs(_directedEstimatedCost);

		public bool IsComplete => _frontierIndex < 0;

		public ConversionSearch(Type dataType, Type resultType, bool isForwardSearch)
			: this(null, new IList<Type>[1] { new Type[2] { dataType, resultType } }, 0, isForwardSearch)
		{
		}

		private ConversionSearch(ConversionPath[] conversions, IList<Type>[] paths, int frontierIndex, bool isForwardSearch)
		{
			_frontierIndex = frontierIndex;
			_paths = paths;
			_conversions = conversions;
			GetWeights(isForwardSearch, GetLeadingType(), conversions, out _directedEstimatedCost, out _signedSizeChange);
			_hashCode = GetHashCode(_frontierIndex, _directedEstimatedCost, GetFlattenedPath());
		}

		public ConversionPath GetPath()
		{
			return _conversions.Aggregate((ConversionPath l, ConversionPath r) => l.Append(r));
		}

		public bool IsIllegalType(Type type)
		{
			bool flag;
			if ((object)type == typeof(string))
			{
				flag = true;
			}
			else
			{
				IList<Type> list = _paths[_frontierIndex];
				flag = (object)list[0] != list[1] && (object)list[(!IsForwardSearch) ? 1 : 0] == type;
				if (!flag && _conversions != null)
				{
					flag = _paths.Where((IList<Type> path, int i) => _conversions[i] != null).Any((IList<Type> path) => path.Contains(type));
				}
			}
			return flag;
		}

		public Type GetLeadingType()
		{
			if (_frontierIndex < 0)
			{
				return null;
			}
			IList<Type> list = _paths[_frontierIndex];
			return list[(!IsForwardSearch) ? 1 : 0];
		}

		public ConversionSearch[] Append(Type type)
		{
			IList<Type> list = _paths[_frontierIndex];
			Type type2;
			ConversionPath conversionPath;
			if (IsForwardSearch)
			{
				Type key = list[0];
				type2 = list[1];
				conversionPath = _typeConverters[key][type];
			}
			else
			{
				Type resultType = list[1];
				type2 = list[0];
				conversionPath = _typeConverters[type][resultType];
			}
			int num = _paths.Length;
			IList<Type> path = conversionPath.Path;
			if (path.Take(path.Count - 1).Skip(1).Any(IsIllegalType))
			{
				return new ConversionSearch[0];
			}
			if ((object)type == type2)
			{
				IList<Type>[] array = new IList<Type>[num];
				ConversionPath[] array2 = new ConversionPath[num];
				if (num > 1)
				{
					Array.Copy(_paths, array, num);
					Array.Copy(_conversions, array2, num);
				}
				array[_frontierIndex] = path;
				array2[_frontierIndex] = conversionPath;
				ConversionSearch conversionSearch = new ConversionSearch(array2, array, -1, isForwardSearch: true);
				return new ConversionSearch[1] { conversionSearch };
			}
			IList<Type>[] array3 = new IList<Type>[num + 1];
			ConversionPath[] array4 = new ConversionPath[num + 1];
			for (int i = 0; i < num; i++)
			{
				if (i == _frontierIndex)
				{
					if (IsForwardSearch)
					{
						array3[i] = path;
						array3[i + 1] = new Type[2] { type, type2 };
						array4[i] = conversionPath;
					}
					else
					{
						array3[i] = new Type[2] { type2, type };
						array3[i + 1] = path;
						array4[i + 1] = conversionPath;
					}
				}
				else
				{
					int num2 = i + ((i >= _frontierIndex) ? 1 : 0);
					array3[num2] = _paths[i];
					array4[num2] = _conversions[i];
				}
			}
			int frontierIndex = _frontierIndex + (IsForwardSearch ? 1 : 0);
			bool isForwardSearch = true;
			ConversionSearch conversionSearch2 = new ConversionSearch(array4, array3, frontierIndex, isForwardSearch);
			bool isForwardSearch2 = false;
			ConversionSearch conversionSearch3 = new ConversionSearch(array4, array3, frontierIndex, isForwardSearch2);
			return new ConversionSearch[2] { conversionSearch2, conversionSearch3 };
		}

		private IEnumerable<Type> GetFlattenedPath()
		{
			for (int i = 0; i < _paths.Length; i++)
			{
				IList<Type> path = _paths[i];
				for (int j = ((i > 0) ? 1 : 0); j < path.Count; j++)
				{
					yield return path[j];
				}
			}
		}

		private static void GetWeights(bool isForwardSearch, Type leadingType, ConversionPath[] conversions, out int directedEstimatedCost, out uint signedSizeChange)
		{
			int num = (((object)leadingType != null) ? _typeConverters[leadingType].MinimumCost : 0);
			if (conversions == null)
			{
				directedEstimatedCost = num;
				signedSizeChange = 0u;
				return;
			}
			directedEstimatedCost = 0;
			signedSizeChange = uint.MaxValue;
			foreach (ConversionPath conversionPath in conversions)
			{
				if (conversionPath == null)
				{
					directedEstimatedCost += num;
					continue;
				}
				directedEstimatedCost += conversionPath.Cost;
				signedSizeChange += 1 + conversionPath.SignedSizeChange;
			}
			if (!isForwardSearch)
			{
				directedEstimatedCost = -directedEstimatedCost;
			}
		}

		public override bool Equals(object obj)
		{
			return Equals(obj as ConversionSearch);
		}

		public bool Equals(ConversionSearch other)
		{
			if (object.ReferenceEquals(this, other))
			{
				return true;
			}
			if (!object.ReferenceEquals(other, null))
			{
				int frontierIndex = _frontierIndex;
				if (frontierIndex.Equals(other._frontierIndex))
				{
					int directedEstimatedCost = _directedEstimatedCost;
					if (directedEstimatedCost.Equals(other._directedEstimatedCost))
					{
						return GetFlattenedPath().SequenceEqual(other.GetFlattenedPath());
					}
				}
			}
			return false;
		}

		public int CompareTo(ConversionSearch other)
		{
			if (object.ReferenceEquals(other, null))
			{
				return -1;
			}
			int num = EstimatedCost.CompareTo(other.EstimatedCost);
			if (num == 0)
			{
				uint signedSizeChange = other._signedSizeChange;
				num = signedSizeChange.CompareTo(_signedSizeChange);
			}
			return num;
		}

		public override int GetHashCode()
		{
			return _hashCode;
		}

		private static int GetHashCode(int frontierIndex, int estimatedCost, IEnumerable<Type> flattenedPath)
		{
			int hashCode = frontierIndex.GetHashCode();
			hashCode = ((hashCode << 5) + hashCode) ^ estimatedCost.GetHashCode();
			foreach (Type item in flattenedPath)
			{
				hashCode = ((hashCode << 5) + hashCode) ^ item.GetHashCode();
			}
			return hashCode;
		}
	}

	private sealed class PrioritySearchQueue
	{
		private sealed class ReverseSearchComparer : IComparer<ConversionSearch>
		{
			public static readonly ReverseSearchComparer Instance = new ReverseSearchComparer();

			private ReverseSearchComparer()
			{
			}

			public int Compare(ConversionSearch x, ConversionSearch y)
			{
				return y.CompareTo(x);
			}
		}

		private readonly HashSet<ConversionSearch> _unique = new HashSet<ConversionSearch>();

		private readonly List<ConversionSearch> _queue = new List<ConversionSearch>();

		private ConversionSearch _bestCompleted;

		private int _totalEnqueued;

		public PrioritySearchQueue(Type dataType, Type resultType)
		{
			bool isForwardSearch = true;
			ConversionSearch conversionSearch = new ConversionSearch(dataType, resultType, isForwardSearch);
			bool isForwardSearch2 = false;
			ConversionSearch conversionSearch2 = new ConversionSearch(dataType, resultType, isForwardSearch2);
			Enqueue(conversionSearch, conversionSearch2);
		}

		public void Enqueue(params ConversionSearch[] searches)
		{
			_totalEnqueued += searches.Length;
			foreach (ConversionSearch conversionSearch in searches)
			{
				if (conversionSearch.CompareTo(_bestCompleted) > 0 || !_unique.Add(conversionSearch))
				{
					continue;
				}
				int num = _queue.BinarySearch(conversionSearch, ReverseSearchComparer.Instance);
				if (num < 0)
				{
					num = ~num;
				}
				else if (num < _queue.Count)
				{
					while (num > 0 && _queue[num - 1].CompareTo(conversionSearch) == 0)
					{
						num--;
					}
				}
				_queue.Insert(num, conversionSearch);
				if (conversionSearch.IsComplete)
				{
					_bestCompleted = conversionSearch;
					_queue.RemoveRange(0, num);
				}
			}
		}

		public bool Dequeue(out ConversionSearch search)
		{
			int num = _queue.Count - 1;
			if (num < 0)
			{
				search = null;
				return false;
			}
			search = _queue[num];
			_queue.RemoveAt(num);
			return true;
		}
	}

	private const string DescriptorLogCategory = "Data Type Descriptors";

	private const string ConversionLogCategory = "Data Type Conversions";

	private static readonly ConcurrentDictionary<Type, DescriptorEntry> _fixedDescriptors;

	private static readonly Dictionary<Type, DescriptorEntry> _registeredDescriptors;

	private static readonly object _descriptorsLock;

	private static readonly Type LosslessConversionType;

	private static readonly Type NormalConversionType;

	private static readonly LazyMap<Type, ConversionPathDictionary> _typeConverters;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public static Func<Type, object> InstantiateType;

	public static Type GetDescriptorType(Type dataType)
	{
		dataType.GuardParam("dataType").NotNull().Satisfies(!dataType.IsInterface, "Data type must be a non-interface type.", new object[0])
			.Satisfies(!dataType.ContainsGenericParameters, "Data type must be a non-generic type or a closed generic type.", new object[0]);
		DescriptorEntry fixedDescriptorEntry = GetFixedDescriptorEntry(dataType);
		return fixedDescriptorEntry.DescriptorType;
	}

	public static IDataTypeDescriptor<T> GetDescriptorInstance<T>()
	{
		typeof(T).GuardParam("dataType").Satisfies(!typeof(T).IsInterface, "Data type must be a non-interface type.", new object[0]);
		DescriptorEntry fixedDescriptorEntry = GetFixedDescriptorEntry(typeof(T));
		return fixedDescriptorEntry.Instance.AssertTypeOrNull<IDataTypeDescriptor<T>>(new string[0]);
	}

	public static IEnumerable<Type> ExamineAssembly(Assembly assembly)
	{
		assembly.GuardParam("assembly").NotNull();
		IEnumerable<Type> source = CommonExtensions.GetCustomAttributes<AssemblyDataTypeDescriptorsAttribute>(assembly).SelectMany((AssemblyDataTypeDescriptorsAttribute attribute) => attribute.DescriptorTypes).WhereNotNull()
			.Distinct();
		IEnumerable<IGrouping<Type, Type>> enumerable = from dataTypeAssignment in source.SelectMany((Type descriptorType) => GenericMemberUtility.GetAssignedTypeArguments(typeof(IDataTypeDescriptor<>), descriptorType))
			group dataTypeAssignment.DerivedType by dataTypeAssignment.Assignments.Single();
		List<Type> list = new List<Type>();
		lock (_descriptorsLock)
		{
			foreach (IGrouping<Type, Type> item in enumerable)
			{
				Type key = item.Key;
				Type type = item.First();
				if (!_fixedDescriptors.TryGetValue(key, out var value))
				{
					if (!_registeredDescriptors.TryGetValue(key, out value))
					{
						value = new DescriptorEntry();
						_registeredDescriptors.Add(key, value);
					}
					value.DescriptorType = type;
				}
				if ((object)value.DescriptorType == type)
				{
					list.Add(key);
				}
			}
			return list;
		}
	}

	public static Type[] GetCurrentRegisteredDataTypes()
	{
		lock (_descriptorsLock)
		{
			return _fixedDescriptors.Keys.Concat(_registeredDescriptors.Keys).ToArray();
		}
	}

	public static IOpLosslessConversion<TData, TResult> GetLosslessConverter<TData, TResult>()
	{
		object converter = GetConverter(typeof(TData), typeof(TResult));
		return converter as IOpLosslessConversion<TData, TResult>;
	}

	public static IOpConversion<TData, TResult> GetConverter<TData, TResult>()
	{
		object converter = GetConverter(typeof(TData), typeof(TResult));
		return converter as IOpConversion<TData, TResult>;
	}

	static DataTypeDescriptors()
	{
		_fixedDescriptors = new ConcurrentDictionary<Type, DescriptorEntry>();
		_registeredDescriptors = new Dictionary<Type, DescriptorEntry>();
		_descriptorsLock = _registeredDescriptors;
		LosslessConversionType = typeof(IOpLosslessConversion<, >);
		NormalConversionType = typeof(IOpConversion<, >);
		_typeConverters = new LazyMap<Type, ConversionPathDictionary>((Type dataType) => new ConversionPathDictionary(dataType));
		InstantiateType = (Type type) => Activator.CreateInstance(type);
		try
		{
			ExamineAssembly(typeof(DataTypeDescriptors).Assembly);
		}
		catch (Exception exception)
		{
			Log.Error("Data Type Descriptors", exception);
		}
	}

	private static DescriptorEntry GetFixedDescriptorEntry(Type dataType)
	{
		if (!_fixedDescriptors.TryGetValue(dataType, out var value))
		{
			lock (_descriptorsLock)
			{
				return UnlockedGetFixedDescriptorEntry(dataType);
			}
		}
		return value;
	}

	private static DescriptorEntry UnlockedGetFixedDescriptorEntry(Type dataType)
	{
		string displayName = dataType.GetDisplayName();
		Log.Verbose("Data Type Descriptors", "Retrieving descriptor for data type {0}.", displayName);
		if (!_fixedDescriptors.TryGetValue(dataType, out var value))
		{
			if (_registeredDescriptors.TryGetValue(dataType, out value))
			{
				_registeredDescriptors.Remove(dataType);
			}
			else
			{
				value = UnlockedGetRegisteredDescriptor(dataType);
			}
			Log.Info("Data Type Descriptors", "Fixing descriptor used for data type {0} to {1}.", displayName, value.DescriptorType.GetDisplayName() ?? "<null>");
			_fixedDescriptors[dataType] = value;
		}
		else
		{
			Log.Info("Data Type Descriptors", "Using descriptor {1} for data type {0}.", displayName, value.DescriptorType.GetDisplayName() ?? "<null>");
		}
		return value;
	}

	private static DescriptorEntry UnlockedGetRegisteredDescriptor(Type dataType)
	{
		Type descriptorBase = typeof(IDataTypeDescriptor<>).MakeGenericType(dataType);
		string displayName = dataType.GetDisplayName();
		Log.Verbose("Data Type Descriptors", "Searching for DataTypeDescriptor attributes on data type {0}.", displayName);
		bool inherit = true;
		IEnumerable<Type> descriptorTypes = from attribute in CommonExtensions.GetCustomAttributes<DataTypeDescriptorAttribute>(dataType, inherit)
			select attribute.DescriptorType into type2
			where type2?.IsValueType ?? false
			select type2;
		Type type = GetCompatibleDescriptor(dataType, descriptorBase, descriptorTypes).FirstOrDefault();
		if ((object)type == null)
		{
			Log.Verbose("Data Type Descriptors", "Searching for compatible generic descriptors for data type {0}.", displayName);
			IEnumerable<Type> descriptorTypes2 = from e in _fixedDescriptors.Values.Concat(_registeredDescriptors.Values)
				select e.DescriptorType into t
				where t?.IsGenericTypeDefinition ?? false
				select t;
			IEnumerable<Type> compatibleDescriptor = GetCompatibleDescriptor(dataType, descriptorBase, descriptorTypes2);
			type = compatibleDescriptor.OrderByDescending((Type t) => GetGenericDescriptorProximityScore(dataType, t)).FirstOrDefault();
		}
		DescriptorEntry descriptorEntry = new DescriptorEntry();
		if ((object)type != null)
		{
			descriptorEntry.DescriptorType = type;
		}
		return descriptorEntry;
	}

	private static int GetGenericDescriptorProximityScore(Type dataType, Type closedDescriptorType)
	{
		Type genericTypeDefinition = closedDescriptorType.GetGenericTypeDefinition();
		ReadOnlyCollection<TypeArgumentAssignments> assignedTypeArguments = GenericMemberUtility.GetAssignedTypeArguments(typeof(IDataTypeDescriptor<>), genericTypeDefinition);
		ReadOnlyCollection<TypeArgumentAssignments> assignedTypeArguments2 = GenericMemberUtility.GetAssignedTypeArguments(typeof(IDataTypeDescriptor<>), closedDescriptorType);
		ReadOnlyCollection<TypeArgumentAssignments> assignedTypeArguments3 = GenericMemberUtility.GetAssignedTypeArguments(genericTypeDefinition, closedDescriptorType);
		List<Type[]> list = new List<Type[]>();
		for (int i = 0; i < assignedTypeArguments.Count; i++)
		{
			TypeArgumentAssignments typeArgumentAssignments = assignedTypeArguments[i];
			Type type = typeArgumentAssignments.Assignments.Single();
			foreach (TypeArgumentAssignments item2 in assignedTypeArguments3)
			{
				int num = item2.Arguments.IndexOf(type);
				if (num < 0)
				{
					Type type2 = assignedTypeArguments2[i].Assignments.Single();
					list.Add(new Type[1] { type2 });
					continue;
				}
				Type assignment = item2.Assignments[num];
				if (assignment.IsAssignableFrom(dataType))
				{
					Type[] genericParameterConstraints = type.GetGenericParameterConstraints();
					Type[] item = (from a in genericParameterConstraints.SelectMany((Type constraint) => GenericMemberUtility.GetAssignedTypeArguments(constraint, assignment))
						select a.ClosedBaseType).ToArray();
					list.Add(item);
				}
			}
		}
		int num2 = 0;
		foreach (Type[] item3 in list)
		{
			int num3 = 0;
			Type[] array = item3;
			foreach (Type type3 in array)
			{
				Type type4 = dataType;
				int num5 = 268435455;
				while (type3.IsAssignableFrom(type4.BaseType))
				{
					num5 /= 2;
					type4 = type4.BaseType;
				}
				int num6 = (type3.IsInterface ? (type3.Namespace.StartsWith("System") ? 1 : 2) : 8);
				num3 += num5 * num6;
			}
			num2 = Math.Max(num2, num3);
		}
		return num2;
	}

	private static IEnumerable<Type> GetCompatibleDescriptor(Type dataType, Type descriptorBase, IEnumerable<Type> descriptorTypes)
	{
		string dataTypeName = dataType.GetDisplayName();
		foreach (Type descriptorCandidate in descriptorTypes)
		{
			string descriptorCandidateName = descriptorCandidate.GetDisplayName();
			Log.Verbose("Data Type Descriptors", "Testing whether descriptor {1} can be used for data type {0}.", dataTypeName, descriptorCandidateName);
			if (descriptorBase.IsAssignableFrom(descriptorCandidate))
			{
				Log.Info("Data Type Descriptors", "Found compatible descriptor {1} for data type {0}.", dataTypeName, descriptorCandidateName);
				yield return descriptorCandidate;
				continue;
			}
			IEnumerable<Type> resolvedTypes = ResolveGenericDescriptor(dataType, dataTypeName, descriptorCandidate, descriptorCandidateName);
			foreach (Type resolvedType in resolvedTypes)
			{
				Log.Info("Data Type Descriptors", "Found compatible descriptor {1} for data type {0}.", dataTypeName, resolvedType.GetDisplayName());
				yield return resolvedType;
			}
		}
	}

	private static IEnumerable<Type> ResolveGenericDescriptor(Type dataType, string dataTypeName, Type descriptorCandidate, string descriptorCandidateName)
	{
		ReadOnlyCollection<TypeArgumentAssignments> descriptorAssignments = GenericMemberUtility.GetAssignedTypeArguments(typeof(IDataTypeDescriptor<>), descriptorCandidate);
		Log.Verbose("Data Type Descriptors", "Resolving among {2} type assignments for generic descriptor {1} for data type {0}.", dataTypeName, descriptorCandidateName, descriptorAssignments.Count);
		foreach (TypeArgumentAssignments assignment in descriptorAssignments)
		{
			Type implementationDataType = assignment.Assignments[0];
			ReadOnlyCollection<TypeArgumentAssignments> dataTypeAssignments = GenericMemberUtility.GetAssignedTypeArguments(implementationDataType, dataType);
			TypeArgumentAssignments dataTypeAssignment = dataTypeAssignments.FirstOrDefault();
			if (dataTypeAssignment != null && dataTypeAssignment.Assignments.Count > 0)
			{
				Log.Verbose("Data Type Descriptors", "Resolving generic descriptor {1} implementation {2} for data type {0}.", dataTypeName, descriptorCandidateName, implementationDataType.GetDisplayName());
				Type dataTypeArgument = dataTypeAssignment.Assignments[0];
				IGenericMaker<Func<object>> maker = GenericMemberUtility.CreateTypeMaker<object>(new Type[1] { descriptorCandidate });
				Func<object> ctor = maker.Make(dataTypeArgument);
				if (ctor != null)
				{
					object descriptor = ctor();
					yield return descriptor.GetType();
				}
			}
		}
	}

	private static object GetConverter(Type dataType, Type resultType)
	{
		string displayName = dataType.GetDisplayName();
		string displayName2 = resultType.GetDisplayName();
		Log.Verbose("Data Type Conversions", "Retrieving converter from {0} to {1}.", displayName, displayName2);
		ConversionPathDictionary conversionPathDictionary = _typeConverters[dataType];
		if (!conversionPathDictionary.TryGetValue(resultType, out var instance))
		{
			lock (_descriptorsLock)
			{
				if (!conversionPathDictionary.TryGetValue(resultType, out instance))
				{
					instance = UnlockedFindConverter(dataType, resultType);
					if (!instance.IsValid)
					{
						Log.Info("Data Type Conversions", "Could not find converter from {0} to {1}.", dataType.GetDisplayName(), resultType.GetDisplayName());
						if (!conversionPathDictionary.ContainsKey(resultType))
						{
							conversionPathDictionary.Update(resultType, instance);
						}
					}
				}
			}
		}
		Log.Info("Data Type Conversions", "Using converter {2} for conversion from {0} to {1}.", displayName, displayName2, instance.Converter ?? "<null>");
		return instance.Converter;
	}

	private static ConversionPath UnlockedFindConverter(Type dataType, Type resultType)
	{
		ConversionPath conversionPath = ConversionPath.Invalid;
		PrioritySearchQueue prioritySearchQueue = new PrioritySearchQueue(dataType, resultType);
		ConversionSearch search;
		while (prioritySearchQueue.Dequeue(out search) && search.EstimatedCost < conversionPath.Cost)
		{
			if (search.IsComplete)
			{
				conversionPath = search.GetPath();
				break;
			}
			Type leadingType = search.GetLeadingType();
			ConversionPathDictionary conversionPathDictionary = _typeConverters[leadingType];
			IList<Type> keys = conversionPathDictionary.GetKeys(search.IsForwardSearch);
			foreach (Type item in keys)
			{
				if (!search.IsIllegalType(item))
				{
					ConversionSearch[] searches = search.Append(item);
					prioritySearchQueue.Enqueue(searches);
				}
			}
		}
		return conversionPath;
	}
}
