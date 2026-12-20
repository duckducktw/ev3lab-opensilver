using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using NationalInstruments.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Descriptors;

public static class GenericMemberUtility
{
	private sealed class StructParameterlessConstructorProxy
	{
		public static readonly KeyValuePair<ConstructorInfo, ParameterInfo[]> Value = new KeyValuePair<ConstructorInfo, ParameterInfo[]>(typeof(StructParameterlessConstructorProxy).GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic, null, Type.EmptyTypes, null), new ParameterInfo[0]);

		private StructParameterlessConstructorProxy()
		{
		}
	}

	private abstract class GenericMaker<TDelegate, TMember> : IGenericMaker<TDelegate> where TDelegate : class where TMember : MemberInfo
	{
		protected sealed class KnownTypeArgument : IEquatable<KnownTypeArgument>
		{
			public readonly int Position;

			public readonly Type Type;

			public KnownTypeArgument(int position, Type type)
			{
				Position = position;
				Type = type;
			}

			public bool Equals(KnownTypeArgument other)
			{
				if (other != null && other.Position == Position)
				{
					return (object)other.Type == Type;
				}
				return false;
			}

			public override bool Equals(object obj)
			{
				return Equals(obj as KnownTypeArgument);
			}

			public override int GetHashCode()
			{
				return ArrayEqualityComparer<Type>.IncorporateElementHash(Position, Type);
			}

			public override string ToString()
			{
				return "{0}: {1}".FormatWithCurrentCulture(Position, Type.Name);
			}

			public static KnownTypeArgument[] GetArguments(Type[] knownTypeArguments)
			{
				return knownTypeArguments.Select((Type t, int i) => ((object)t != null) ? new KnownTypeArgument(i, t) : null).WhereNotNull().ToArray();
			}

			public static Type[] InitializeAssignedTypes(int openTypeArgumentCount, KnownTypeArgument[] knownTypeArguments)
			{
				Type[] array = new Type[openTypeArgumentCount];
				foreach (KnownTypeArgument knownTypeArgument in knownTypeArguments)
				{
					if (knownTypeArgument.Position >= openTypeArgumentCount)
					{
						break;
					}
					array[knownTypeArgument.Position] = knownTypeArgument.Type;
				}
				return array;
			}
		}

		protected sealed class OpenTypeArgument
		{
			private static readonly ReadOnlyCollection<OpenTypeArgument> EmptyTypeArguments = new OpenTypeArgument[0].ToReadOnlyCollection();

			public readonly Type TypeArgument;

			public readonly ReadOnlyCollection<Type> DerivationConstraints;

			public readonly ReadOnlyCollection<Type> DescriptorTypeAssignments;

			public int Position => TypeArgument.GenericParameterPosition;

			public OpenTypeArgument(Type argument)
			{
				TypeArgument = argument;
				DerivationConstraints = TypeArgument.GetGenericParameterConstraints().ToReadOnlyCollection();
				DescriptorTypeAssignments = (from ta in DerivationConstraints.SelectMany((Type t) => GetAssignedTypeArguments(typeof(IDataTypeDescriptor<>), t))
					select ta.Assignments.Single()).ToArray().ToReadOnlyCollection();
			}

			private static void AppendConstraint(StringBuilder sb, int startingLength, string constraint)
			{
				if (sb.Length == startingLength)
				{
					sb.Append(" : ");
				}
				else
				{
					sb.Append(", ");
				}
				sb.Append(constraint);
			}

			public static ReadOnlyCollection<OpenTypeArgument> GetOpenTypeArguments(Type type)
			{
				if (!type.IsGenericTypeDefinition)
				{
					return EmptyTypeArguments;
				}
				return ToOpenTypeArgumentsCollection(type.GetGenericArguments());
			}

			public static ReadOnlyCollection<OpenTypeArgument> GetOpenTypeArguments(MethodInfo method)
			{
				if (!method.IsGenericMethodDefinition)
				{
					return EmptyTypeArguments;
				}
				return ToOpenTypeArgumentsCollection(method.GetGenericArguments());
			}

			private static ReadOnlyCollection<OpenTypeArgument> ToOpenTypeArgumentsCollection(Type[] openTypeArguments)
			{
				return openTypeArguments.Select((Type a) => new OpenTypeArgument(a)).ToArray().ToReadOnlyCollection();
			}
		}

		protected sealed class Candidate
		{
			public readonly TMember Member;

			public readonly ReadOnlyCollection<OpenTypeArgument> OpenTypeArguments;

			public Candidate(TMember method, ReadOnlyCollection<OpenTypeArgument> openTypeArguments)
			{
				Member = method;
				OpenTypeArguments = openTypeArguments;
			}

			public static ReadOnlyCollection<Candidate> GetCandidates(TMember[] candidates, Func<TMember, ReadOnlyCollection<OpenTypeArgument>> getOpenTypeArguments)
			{
				return candidates.Select((TMember c) => new Candidate(c, getOpenTypeArguments(c))).ToArray().ToReadOnlyCollection();
			}
		}

		private sealed class ArrayEqualityComparer<T> : IEqualityComparer<T[]>
		{
			private static readonly EqualityComparer<T> ElementEqualityComparer = EqualityComparer<T>.Default;

			public static readonly ArrayEqualityComparer<T> Instance = new ArrayEqualityComparer<T>();

			private ArrayEqualityComparer()
			{
			}

			public bool Equals(T[] x, T[] y)
			{
				if (x == y)
				{
					return true;
				}
				if (x == null || y == null)
				{
					return false;
				}
				return Enumerable.SequenceEqual(x, y, ElementEqualityComparer);
			}

			public int GetHashCode(T[] array)
			{
				if (array == null || array.Length == 0)
				{
					return 0;
				}
				int hashCode = ElementEqualityComparer.GetHashCode(array.First());
				return array.Skip(1).Aggregate(hashCode, IncorporateElementHash);
			}

			public static int IncorporateElementHash(int hash, T element)
			{
				int hashCode = ElementEqualityComparer.GetHashCode(element);
				return ((hash << 5) + hash) ^ hashCode;
			}
		}

		protected static readonly ReadOnlyCollection<Type> InvokerArgumentTypes = typeof(TDelegate).GetGenericArguments().ToReadOnlyCollection();

		protected static readonly int InvokerArgumentCount = InvokerArgumentTypes.Count - 1;

		private readonly ReadOnlyCollection<MemberInfo> _candidateMembers;

		private readonly ReadOnlyCollection<Candidate> _candidates;

		private readonly LazyMap<KnownTypeArgument[], Tuple<TDelegate, Type[]>> _invokerCache;

		public bool IsCaching => _invokerCache.IsCaching;

		public ReadOnlyCollection<MemberInfo> Candidates => _candidateMembers;

		public GenericMaker(TMember[] candidates)
		{
			candidates.GuardParam("candidates").NotNull().NotEmpty()
				.NoNullElements();
			_candidateMembers = ((IList<MemberInfo>)candidates).ToReadOnlyCollection();
			_candidates = GetCandidates(candidates);
			_invokerCache = new LazyMap<KnownTypeArgument[], Tuple<TDelegate, Type[]>>(GetInvoker, ArrayEqualityComparer<KnownTypeArgument>.Instance);
		}

		public override string ToString()
		{
			return "{0}: Candidates={1}, IsCaching={2}".FormatWithCurrentCulture(GetType().GetDisplayName(), Candidates.Count, IsCaching);
		}

		public IGenericMaker<TDelegate> DisableCaching()
		{
			_invokerCache.DisableCaching();
			return this;
		}

		public IGenericMaker<TDelegate> Cache(TDelegate specialization, params Tuple<Type, Type>[] expectedTypeArguments)
		{
			Guard<Tuple<Type, Type>[]> guard = expectedTypeArguments.GuardParam("expectedTypeArguments").NotNull().ElementSatisfies(expectedTypeArguments.IndexOf((Tuple<Type, Type> e) => e != null && (object)e.Item1 == null), "The known data type must be specified for all non-null expected type arguments.", new object[0]);
			int num = expectedTypeArguments.Length;
			Type[] array = new Type[num];
			Type[] array2 = new Type[num];
			for (int num2 = 0; num2 < num; num2++)
			{
				Tuple<Type, Type> tuple = expectedTypeArguments[num2];
				if (tuple != null)
				{
					array[num2] = tuple.Item1;
					array2[num2] = tuple.Item2;
				}
			}
			KnownTypeArgument[] arguments = KnownTypeArgument.GetArguments(array);
			guard.Satisfies(!_invokerCache.CurrentlyContainsKey(arguments), "An entry for the specified known type arguments has already been created.", new object[0]);
			_invokerCache[arguments] = Tuple.Create(specialization, array2);
			return this;
		}

		public TDelegate Make(params Type[] knownTypeArguments)
		{
			knownTypeArguments.GuardParam("knownTypeArguments").NotNull();
			KnownTypeArgument[] arguments = KnownTypeArgument.GetArguments(knownTypeArguments);
			Tuple<TDelegate, Type[]> tuple = _invokerCache[arguments];
			Type[] item = tuple.Item2;
			if (item.Length > 0)
			{
				bool flag = true;
				int num = 0;
				while (flag && num < item.Length)
				{
					Type item2 = knownTypeArguments[num];
					Type type = item[num];
					Type valueOrDefault = item2.GetValueOrDefault(DataTypeDescriptors.GetDescriptorType);
					flag = (object)type == valueOrDefault;
					num++;
				}
				tuple = (flag ? Tuple.Create(tuple.Item1, Type.EmptyTypes) : GetInvoker(arguments));
				_invokerCache[arguments] = tuple;
			}
			return tuple.Item1;
		}

		protected abstract ReadOnlyCollection<Candidate> GetCandidates(TMember[] candidates);

		protected abstract bool IsGenericMemberDefinition(TMember member);

		protected abstract TMember MakeGenericMember(TMember member, Type[] typeArguments);

		protected abstract TDelegate MakeCore(ReadOnlyCollection<Candidate> candidates, KnownTypeArgument[] knownTypeArguments);

		protected static bool TryGetInvokeParameters(ParameterInfo[] methodParameters, out Expression[] arguments, out ParameterExpression[] parameters)
		{
			arguments = new Expression[InvokerArgumentCount];
			parameters = new ParameterExpression[InvokerArgumentCount];
			for (int i = 0; i < InvokerArgumentCount; i++)
			{
				Type type = InvokerArgumentTypes[i];
				ParameterInfo parameterInfo = methodParameters[i];
				Type parameterType = parameterInfo.ParameterType;
				if (type.IsAssignableFrom(parameterType))
				{
					parameters[i] = Expression.Parameter(type, parameterInfo.Name);
					arguments[i] = (parameterType.IsAssignableFrom(type) ? parameters[i].AssertType<Expression>(new string[0]) : Expression.Convert(parameters[i], parameterType));
					continue;
				}
				parameters = null;
				arguments = null;
				return false;
			}
			return true;
		}

		protected static IEnumerable<Type[]> AssignTypeArguments(ReadOnlyCollection<OpenTypeArgument> openTypeArguments, KnownTypeArgument[] knownTypeArguments)
		{
			Type[] initialKnownTypes = KnownTypeArgument.InitializeAssignedTypes(openTypeArguments.Count, knownTypeArguments);
			return InferUnassignedTypesFromConstraints(openTypeArguments, initialKnownTypes);
		}

		protected TMember GetClosedMember(Candidate candidate, KnownTypeArgument[] knownTypeArguments)
		{
			TMember member = candidate.Member;
			foreach (Type[] item in AssignTypeArguments(candidate.OpenTypeArguments, knownTypeArguments))
			{
				if (item != null)
				{
					if (!IsGenericMemberDefinition(member))
					{
						return member;
					}
					try
					{
						return MakeGenericMember(member, item);
					}
					catch (ArgumentException exception)
					{
						Log.Error("Generic Maker", exception);
					}
				}
			}
			return null;
		}

		protected TDelegate MakeInvoker(Type closedType, MethodBase member, ParameterInfo[] memberParameters)
		{
			if (TryGetInvokeParameters(memberParameters, out var arguments, out var parameters))
			{
				Type type;
				Expression expression;
				if (member is ConstructorInfo constructorInfo)
				{
					KeyValuePair<ConstructorInfo, ParameterInfo[]> value = StructParameterlessConstructorProxy.Value;
					if (object.ReferenceEquals(constructorInfo, value.Key))
					{
						type = closedType;
						expression = Expression.New(type);
					}
					else
					{
						type = constructorInfo.DeclaringType;
						expression = Expression.New(constructorInfo, arguments);
					}
				}
				else
				{
					MethodInfo methodInfo = member.AssertType<MethodInfo>(new string[0]);
					type = methodInfo.ReturnType;
					expression = Expression.Call(methodInfo, arguments);
				}
				if (type.IsValueType)
				{
					Type type2 = InvokerArgumentTypes.Last();
					if ((object)type != type2)
					{
						expression = Expression.Convert(expression, type2);
					}
				}
				Expression<TDelegate> expression2 = Expression.Lambda<TDelegate>(expression, parameters);
				return expression2.Compile();
			}
			return null;
		}

		private Tuple<TDelegate, Type[]> GetInvoker(KnownTypeArgument[] knownTypeArguments)
		{
			TDelegate item = MakeCore(_candidates, knownTypeArguments);
			return Tuple.Create(item, Type.EmptyTypes);
		}

		private static Type GetAssignedTypeFromTypeArgument(Type[] assignedTypes, Type typeArgument)
		{
			int genericParameterPosition = typeArgument.GenericParameterPosition;
			return (genericParameterPosition >= 0) ? assignedTypes[genericParameterPosition] : null;
		}

		private static Type InferDescriptorFromAssignedDataTypes(Type[] assignedTypes, OpenTypeArgument typeArgument)
		{
			Type type = typeArgument.DescriptorTypeAssignments.Select((Type type2) => type2.IsGenericParameter ? GetAssignedTypeFromTypeArgument(assignedTypes, type2) : type2).WhereNotNull().FirstOrDefault();
			return ((object)type != null && !type.IsInterface) ? DataTypeDescriptors.GetDescriptorType(type) : null;
		}

		private static IList<TypeArgumentAssignments> GetGenericArgumentConstraintTypeAssignments(ReadOnlyCollection<OpenTypeArgument> openTypeArguments, Type[] knownTypes)
		{
			List<TypeArgumentAssignments> list = new List<TypeArgumentAssignments>();
			foreach (OpenTypeArgument openTypeArgument in openTypeArguments)
			{
				int position = openTypeArgument.Position;
				if ((object)knownTypes[position] == null)
				{
					knownTypes[position] = InferDescriptorFromAssignedDataTypes(knownTypes, openTypeArgument);
					if ((object)knownTypes[position] == null)
					{
						continue;
					}
				}
				foreach (Type derivationConstraint in openTypeArgument.DerivationConstraints)
				{
					ReadOnlyCollection<TypeArgumentAssignments> assignedTypeArguments = GetAssignedTypeArguments(derivationConstraint, knownTypes[openTypeArgument.Position]);
					foreach (TypeArgumentAssignments item in assignedTypeArguments)
					{
						if (item.Arguments.Any((Type argument) => !argument.IsGenericParameter || (object)knownTypes[argument.GenericParameterPosition] == null))
						{
							list.Add(item);
						}
					}
				}
			}
			return list;
		}

		private static IEnumerable<Type[]> InferUnassignedTypesFromConstraints(ReadOnlyCollection<OpenTypeArgument> openTypeArguments, Type[] initialKnownTypes)
		{
			HashSet<Type[]> foundAssignments = new HashSet<Type[]>(ArrayEqualityComparer<Type>.Instance);
			HashSet<Type[]> startingTypes = new HashSet<Type[]>(ArrayEqualityComparer<Type>.Instance) { initialKnownTypes };
			while (startingTypes.Count > 0)
			{
				Type[] knownTypes = startingTypes.First();
				startingTypes.Remove(knownTypes);
				IList<TypeArgumentAssignments> inferredTypeAssignments = GetGenericArgumentConstraintTypeAssignments(openTypeArguments, knownTypes);
				int[] indices = Enumerable.Range(0, inferredTypeAssignments.Count).ToArray();
				do
				{
					Type[] assignedTypes = new Type[knownTypes.Length];
					Array.Copy(knownTypes, 0, assignedTypes, 0, knownTypes.Length);
					int firstNullIndex = Array.IndexOf(assignedTypes, null);
					int num = 0;
					while (firstNullIndex >= 0 && num < indices.Length)
					{
						int index = indices[num];
						TypeArgumentAssignments inferredAssignments = inferredTypeAssignments[index];
						if (AssignInferredTypes(inferredAssignments, assignedTypes))
						{
							firstNullIndex = Array.IndexOf(assignedTypes, null, firstNullIndex);
						}
						num++;
					}
					if (firstNullIndex >= 0)
					{
						startingTypes.Add(assignedTypes);
					}
					else if (foundAssignments.Add(assignedTypes))
					{
						yield return assignedTypes;
					}
				}
				while (Permute(indices));
				startingTypes.Remove(knownTypes);
			}
		}

		private static bool AssignInferredTypes(TypeArgumentAssignments inferredAssignments, Type[] assignedTypes)
		{
			bool flag = true;
			List<int> list = new List<int>();
			int count = inferredAssignments.Arguments.Count;
			int num = 0;
			while (flag && num < count)
			{
				Type type = inferredAssignments.Arguments[num];
				if (type.IsGenericParameter)
				{
					Type type2 = inferredAssignments.Assignments[num];
					int genericParameterPosition = type.GenericParameterPosition;
					Type objA = assignedTypes[genericParameterPosition];
					if (object.ReferenceEquals(objA, null))
					{
						list.Add(genericParameterPosition);
						assignedTypes[genericParameterPosition] = type2;
					}
					else
					{
						flag = object.ReferenceEquals(objA, type2);
					}
				}
				num++;
			}
			if (!flag)
			{
				foreach (int item in list)
				{
					assignedTypes[item] = null;
				}
			}
			if (flag)
			{
				return list.Count > 0;
			}
			return false;
		}

		private static bool Permute(int[] indices)
		{
			int num = indices.Length - 2;
			while (num >= 0 && indices[num] > indices[num + 1])
			{
				num--;
			}
			if (num < 0)
			{
				return false;
			}
			int num2 = indices.Length - 1;
			while (indices[num] > indices[num2])
			{
				num2--;
			}
			Swap(ref indices[num], ref indices[num2]);
			int num3 = indices.Length - 1;
			for (int i = num + 1; num3 > i; i++)
			{
				Swap(ref indices[num3], ref indices[i]);
				num3--;
			}
			return true;
		}

		private static void Swap(ref int first, ref int second)
		{
			int num = first;
			first = second;
			second = num;
		}
	}

	private abstract class GenericMethodMakerBase<TDelegate, TResult> : GenericMaker<TDelegate, MethodInfo> where TDelegate : class
	{
		public GenericMethodMakerBase(Expression<Func<TResult>>[] candidates)
			: this(GetCandidateMethods(candidates))
		{
		}

		public GenericMethodMakerBase(MethodInfo[] candidates)
			: base(candidates)
		{
		}

		protected override ReadOnlyCollection<Candidate> GetCandidates(MethodInfo[] candidates)
		{
			return Candidate.GetCandidates(candidates, OpenTypeArgument.GetOpenTypeArguments);
		}

		protected override bool IsGenericMemberDefinition(MethodInfo member)
		{
			return member.IsGenericMethodDefinition;
		}

		protected override MethodInfo MakeGenericMember(MethodInfo member, Type[] typeArguments)
		{
			return member.MakeGenericMethod(typeArguments);
		}

		protected override TDelegate MakeCore(ReadOnlyCollection<Candidate> candidates, KnownTypeArgument[] knownTypeArguments)
		{
			IEnumerable<TDelegate> source = (from method in candidates.Select((Candidate candidate) => GetClosedMember(candidate, knownTypeArguments)).WhereNotNull()
				select MakeInvoker(null, method, method.GetParameters())).WhereNotNull();
			return source.FirstOrDefault();
		}

		private static MethodInfo[] GetCandidateMethods(Expression<Func<TResult>>[] candidates)
		{
			Guard<Expression<Func<TResult>>[]> guard = candidates.GuardParam("candidates").NotNull().NotEmpty()
				.NoNullElements();
			int num = candidates.Length;
			MethodInfo[] array = new MethodInfo[num];
			for (int i = 0; i < num; i++)
			{
				Expression<Func<TResult>> expression = candidates[i];
				MethodCallExpression methodCallExpression = (expression.Body as MethodCallExpression) ?? (expression.Body as UnaryExpression).GetValueOrDefault((UnaryExpression e) => e.Operand as MethodCallExpression);
				if (methodCallExpression == null)
				{
					guard.ElementSatisfies(i, "Could not retrieve {0} from expression '{1}'.", typeof(MethodCallExpression), expression);
				}
				MethodInfo method = methodCallExpression.Method;
				if (!method.IsStatic)
				{
					guard.ElementSatisfies(i, "Expression '{0}' does not reference a static method.", expression);
				}
				array[i] = (method.IsGenericMethod ? method.GetGenericMethodDefinition() : method);
			}
			return array;
		}
	}

	private sealed class GenericMethodMaker<TResult> : GenericMethodMakerBase<Func<TResult>, TResult>
	{
		public GenericMethodMaker(Expression<Func<TResult>>[] candidates)
			: base(candidates)
		{
		}
	}

	private sealed class GenericMethodMaker<T1, TResult> : GenericMethodMakerBase<Func<T1, TResult>, TResult>
	{
		public GenericMethodMaker(Expression<Func<TResult>>[] candidates)
			: base(candidates)
		{
		}
	}

	private sealed class GenericMethodMaker<T1, T2, TResult> : GenericMethodMakerBase<Func<T1, T2, TResult>, TResult>
	{
		public GenericMethodMaker(Expression<Func<TResult>>[] candidates)
			: base(candidates)
		{
		}
	}

	private sealed class GenericMethodMaker<T1, T2, T3, TResult> : GenericMethodMakerBase<Func<T1, T2, T3, TResult>, TResult>
	{
		public GenericMethodMaker(Expression<Func<TResult>>[] candidates)
			: base(candidates)
		{
		}
	}

	private sealed class GenericMethodMaker<T1, T2, T3, T4, TResult> : GenericMethodMakerBase<Func<T1, T2, T3, T4, TResult>, TResult>
	{
		public GenericMethodMaker(Expression<Func<TResult>>[] candidates)
			: base(candidates)
		{
		}
	}

	private sealed class GenericMethodMaker<T1, T2, T3, T4, T5, TResult> : GenericMethodMakerBase<Func<T1, T2, T3, T4, T5, TResult>, TResult>
	{
		public GenericMethodMaker(Expression<Func<TResult>>[] candidates)
			: base(candidates)
		{
		}
	}

	private abstract class GenericTypeMakerBase<TDelegate> : GenericMaker<TDelegate, Type> where TDelegate : class
	{
		public GenericTypeMakerBase(Type[] candidates)
			: base(candidates)
		{
			Type resultType = GenericMaker<TDelegate, Type>.InvokerArgumentTypes.Last();
			if (resultType.IsGenericType)
			{
				resultType = resultType.GetGenericTypeDefinition();
			}
			candidates.GuardParam("candidates").ElementSatisfies(candidates.IndexOf((Type c) => !GetAssignedTypeArguments(resultType, c).Any()), "All candidate types must be assignable to {0}.", resultType).ElementSatisfies(candidates.IndexOf((Type c) => GetCandidateTypeConstructors(c).IsEmpty()), "All candidate types must have a constructor taking {0} arguments.", GenericMaker<TDelegate, Type>.InvokerArgumentCount);
		}

		protected override ReadOnlyCollection<Candidate> GetCandidates(Type[] candidates)
		{
			return Candidate.GetCandidates(candidates, OpenTypeArgument.GetOpenTypeArguments);
		}

		protected override bool IsGenericMemberDefinition(Type member)
		{
			return member.IsGenericTypeDefinition;
		}

		protected override Type MakeGenericMember(Type member, Type[] typeArguments)
		{
			return member.MakeGenericType(typeArguments);
		}

		protected override TDelegate MakeCore(ReadOnlyCollection<Candidate> candidates, KnownTypeArgument[] knownTypeArguments)
		{
			IEnumerable<TDelegate> source = candidates.Select((Candidate candidate) => GetClosedMember(candidate, knownTypeArguments)).WhereNotNull().SelectMany((Type type) => GetConstructorInvokers(type));
			return source.FirstOrDefault();
		}

		private IEnumerable<TDelegate> GetConstructorInvokers(Type closedType)
		{
			return (from pair in GetCandidateTypeConstructors(closedType)
				select MakeInvoker(closedType, pair.Key, pair.Value)).WhereNotNull();
		}

		private static IEnumerable<KeyValuePair<ConstructorInfo, ParameterInfo[]>> GetCandidateTypeConstructors(Type candidate)
		{
			int foundCount = 0;
			try
			{
				ConstructorInfo[] constructors = candidate.GetConstructors(BindingFlags.Instance | BindingFlags.Public);
				foreach (ConstructorInfo ctor in constructors)
				{
					KeyValuePair<ConstructorInfo, ParameterInfo[]> pair = new KeyValuePair<ConstructorInfo, ParameterInfo[]>(ctor, ctor.GetParameters());
					if (pair.Value.Length == GenericMaker<TDelegate, Type>.InvokerArgumentCount)
					{
						foundCount++;
						yield return pair;
					}
				}
			}
			finally
			{
			}
			if (foundCount == 0 && GenericMaker<TDelegate, Type>.InvokerArgumentCount == 0 && candidate.IsValueType)
			{
				yield return StructParameterlessConstructorProxy.Value;
			}
		}
	}

	private sealed class GenericTypeMaker<TResult> : GenericTypeMakerBase<Func<TResult>>
	{
		public GenericTypeMaker(Type[] candidates)
			: base(candidates)
		{
		}
	}

	private sealed class GenericTypeMaker<T1, TResult> : GenericTypeMakerBase<Func<T1, TResult>>
	{
		public GenericTypeMaker(Type[] candidates)
			: base(candidates)
		{
		}
	}

	private sealed class GenericTypeMaker<T1, T2, TResult> : GenericTypeMakerBase<Func<T1, T2, TResult>>
	{
		public GenericTypeMaker(Type[] candidates)
			: base(candidates)
		{
		}
	}

	private sealed class GenericTypeMaker<T1, T2, T3, TResult> : GenericTypeMakerBase<Func<T1, T2, T3, TResult>>
	{
		public GenericTypeMaker(Type[] candidates)
			: base(candidates)
		{
		}
	}

	private sealed class GenericTypeMaker<T1, T2, T3, T4, TResult> : GenericTypeMakerBase<Func<T1, T2, T3, T4, TResult>>
	{
		public GenericTypeMaker(Type[] candidates)
			: base(candidates)
		{
		}
	}

	private sealed class GenericTypeMaker<T1, T2, T3, T4, T5, TResult> : GenericTypeMakerBase<Func<T1, T2, T3, T4, T5, TResult>>
	{
		public GenericTypeMaker(Type[] candidates)
			: base(candidates)
		{
		}
	}

	private static readonly ReadOnlyCollection<TypeArgumentAssignments> EmptyTypeArgumentAssignments = new TypeArgumentAssignments[0].ToReadOnlyCollection();

	private static readonly LazyMap<Tuple<Type, Type>, ReadOnlyCollection<TypeArgumentAssignments>> _assignedTypeArgumentsCache = new LazyMap<Tuple<Type, Type>, ReadOnlyCollection<TypeArgumentAssignments>>(GetAssignedTypeArgumentsCore);

	public static IGenericMaker<Func<TResult>> CreateTypeMaker<TResult>(params Type[] candidates)
	{
		return new GenericTypeMaker<TResult>(candidates);
	}

	public static IGenericMaker<Func<T1, TResult>> CreateTypeMaker<T1, TResult>(params Type[] candidates)
	{
		return new GenericTypeMaker<T1, TResult>(candidates);
	}

	public static IGenericMaker<Func<T1, T2, TResult>> CreateTypeMaker<T1, T2, TResult>(params Type[] candidates)
	{
		return new GenericTypeMaker<T1, T2, TResult>(candidates);
	}

	public static IGenericMaker<Func<T1, T2, T3, TResult>> CreateTypeMaker<T1, T2, T3, TResult>(params Type[] candidates)
	{
		return new GenericTypeMaker<T1, T2, T3, TResult>(candidates);
	}

	public static IGenericMaker<Func<T1, T2, T3, T4, TResult>> CreateTypeMaker<T1, T2, T3, T4, TResult>(params Type[] candidates)
	{
		return new GenericTypeMaker<T1, T2, T3, T4, TResult>(candidates);
	}

	public static IGenericMaker<Func<T1, T2, T3, T4, T5, TResult>> CreateTypeMaker<T1, T2, T3, T4, T5, TResult>(params Type[] candidates)
	{
		return new GenericTypeMaker<T1, T2, T3, T4, T5, TResult>(candidates);
	}

	public static IGenericMaker<Func<TResult>> CreateMethodMaker<TResult>(params Expression<Func<TResult>>[] candidates)
	{
		return new GenericMethodMaker<TResult>(candidates);
	}

	public static IGenericMaker<Func<T1, TResult>> CreateMethodMaker<T1, TResult>(params Expression<Func<TResult>>[] candidates)
	{
		return new GenericMethodMaker<T1, TResult>(candidates);
	}

	public static IGenericMaker<Func<T1, T2, TResult>> CreateMethodMaker<T1, T2, TResult>(params Expression<Func<TResult>>[] candidates)
	{
		return new GenericMethodMaker<T1, T2, TResult>(candidates);
	}

	public static IGenericMaker<Func<T1, T2, T3, TResult>> CreateMethodMaker<T1, T2, T3, TResult>(params Expression<Func<TResult>>[] candidates)
	{
		return new GenericMethodMaker<T1, T2, T3, TResult>(candidates);
	}

	public static IGenericMaker<Func<T1, T2, T3, T4, TResult>> CreateMethodMaker<T1, T2, T3, T4, TResult>(params Expression<Func<TResult>>[] candidates)
	{
		return new GenericMethodMaker<T1, T2, T3, T4, TResult>(candidates);
	}

	public static IGenericMaker<Func<T1, T2, T3, T4, T5, TResult>> CreateMethodMaker<T1, T2, T3, T4, T5, TResult>(params Expression<Func<TResult>>[] candidates)
	{
		return new GenericMethodMaker<T1, T2, T3, T4, T5, TResult>(candidates);
	}

	public static ReadOnlyCollection<TypeArgumentAssignments> GetAssignedTypeArguments(Type baseType, Type derivedType)
	{
		baseType.GuardParam("baseType").NotNull();
		derivedType.GuardParam("derivedType").NotNull();
		Tuple<Type, Type> key = new Tuple<Type, Type>(baseType, derivedType);
		return _assignedTypeArgumentsCache[key];
	}

	private static ReadOnlyCollection<TypeArgumentAssignments> GetAssignedTypeArgumentsCore(Tuple<Type, Type> types)
	{
		Type item = types.Item1;
		Type item2 = types.Item2;
		if (!item.ContainsGenericParameters)
		{
			if (item.IsAssignableFrom(item2))
			{
				Type[] array = (item.IsArray ? new Type[1] { item.GetElementType() } : item.GetGenericArguments());
				TypeArgumentAssignments typeArgumentAssignments = new TypeArgumentAssignments(item, item, item2, array, array);
				return new TypeArgumentAssignments[1] { typeArgumentAssignments }.ToReadOnlyCollection();
			}
			return EmptyTypeArgumentAssignments;
		}
		if (item.IsGenericParameter)
		{
			if (SatisfiesGenericParameterConstraints(item, item2))
			{
				TypeArgumentAssignments typeArgumentAssignments2 = new TypeArgumentAssignments(item, item2, item2, new Type[1] { item }, new Type[1] { item2 });
				return new TypeArgumentAssignments[1] { typeArgumentAssignments2 }.ToReadOnlyCollection();
			}
			return EmptyTypeArgumentAssignments;
		}
		if (item.IsArray)
		{
			if (item2.IsArray && item.GetArrayRank() == item2.GetArrayRank())
			{
				Type elementType = item.GetElementType();
				Type elementType2 = item2.GetElementType();
				ReadOnlyCollection<TypeArgumentAssignments> assignedTypeArguments = GetAssignedTypeArguments(elementType, elementType2);
				if (assignedTypeArguments.Count > 0)
				{
					TypeArgumentAssignments typeArgumentAssignments3 = assignedTypeArguments[0];
					TypeArgumentAssignments typeArgumentAssignments4 = new TypeArgumentAssignments(item, item2, item2, new Type[1] { typeArgumentAssignments3.BaseType }, new Type[1] { typeArgumentAssignments3.DerivedType });
					return new TypeArgumentAssignments[1] { typeArgumentAssignments4 }.ToReadOnlyCollection();
				}
				return EmptyTypeArgumentAssignments;
			}
			return EmptyTypeArgumentAssignments;
		}
		List<Type> list = new List<Type>();
		if (item.IsInterface)
		{
			list.AddRange(item2.GetInterfaces());
			if (item2.IsInterface)
			{
				list.Add(item2);
			}
		}
		else
		{
			list.AddRange(EnumerableExtensions.GenerateUntilNull(item2, (Type t) => t.BaseType));
		}
		Type genericTypeDefinition = item.GetGenericTypeDefinition();
		Type[] genericArguments = item.GetGenericArguments();
		Dictionary<int, Type> dictionary = new Dictionary<int, Type>();
		for (int num = 0; num < genericArguments.Length; num++)
		{
			Type type = genericArguments[num];
			if (!type.IsGenericParameter)
			{
				dictionary.Add(num, type);
			}
		}
		List<TypeArgumentAssignments> list2 = new List<TypeArgumentAssignments>();
		foreach (Type item3 in list)
		{
			if (item3.IsGenericType && (object)genericTypeDefinition == item3.GetGenericTypeDefinition())
			{
				Type[] typeAssignments = item3.GetGenericArguments();
				if (!dictionary.Any((KeyValuePair<int, Type> p) => (object)typeAssignments[p.Key] != p.Value))
				{
					list2.Add(new TypeArgumentAssignments(item, item3, item2, genericArguments, typeAssignments));
				}
			}
		}
		return list2.ToReadOnlyCollection();
	}

	private static bool SatisfiesGenericParameterConstraints(Type genericParameter, Type derivedType)
	{
		bool flag = (object)derivedType != null;
		GenericParameterAttributes genericParameterAttributes = genericParameter.GenericParameterAttributes;
		if ((genericParameterAttributes & GenericParameterAttributes.SpecialConstraintMask) != 0)
		{
			if (flag && genericParameterAttributes.HasFlag(GenericParameterAttributes.NotNullableValueTypeConstraint))
			{
				flag = derivedType.IsValueType && (object)Nullable.GetUnderlyingType(derivedType) == null;
			}
			if (flag && genericParameterAttributes.HasFlag(GenericParameterAttributes.ReferenceTypeConstraint))
			{
				flag = !derivedType.IsValueType;
			}
			if (flag && genericParameterAttributes.HasFlag(GenericParameterAttributes.DefaultConstructorConstraint))
			{
				flag = derivedType.IsValueType || (object)derivedType.GetConstructor(Type.EmptyTypes) != null;
			}
		}
		if (flag)
		{
			Type[] genericParameterConstraints = genericParameter.GetGenericParameterConstraints();
			flag = genericParameterConstraints.All((Type constraint) => GetAssignedTypeArguments(constraint, derivedType).Any());
		}
		return flag;
	}
}
