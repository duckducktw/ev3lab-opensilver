using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal class MirrorRangeDivisionsMode : RangeDivisionsMode, IProxy<RangeDivisionsMode>
{
	private static readonly IGenericMaker<Func<IDataMapper, IEnumerable, int, RangeDivisionsMode, IList>> _getMirroredDivisionsMaker;

	private RangeDivisionsMode _underlyingMode;

	public override bool RequiresDivisionsEstimate => _underlyingMode.RequiresDivisionsEstimate;

	public bool CanUpdate => true;

	public RangeDivisionsMode Value => _underlyingMode;

	public MirrorRangeDivisionsMode(RangeDivisionsMode rangeDivisionsMode)
	{
		_underlyingMode = rangeDivisionsMode;
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "TODO")]
	static MirrorRangeDivisionsMode()
	{
		_getMirroredDivisionsMaker = GenericMemberUtility.CreateMethodMaker<IDataMapper, IEnumerable, int, RangeDivisionsMode, IList>(new Expression<Func<IList>>[1]
		{
			() => GetMirroredDivisions<double>(null, null, 0, null)
		});
		DataTypeDescriptors.InstantiateType = (Type type) => Activator.CreateInstance(type);
	}

	public override IList<TMirror> GetDivisions<TMirror>(IRangeDataMapper<TMirror> mapper, int divisionsEstimate)
	{
		Type type = GenericMemberUtility.GetAssignedTypeArguments(typeof(Mirror<>), typeof(TMirror)).Single().Assignments[0];
		Func<IDataMapper, IEnumerable, int, RangeDivisionsMode, IList> func = _getMirroredDivisionsMaker.Make(type);
		IList list = func(mapper, null, divisionsEstimate, _underlyingMode);
		return (IList<TMirror>)list;
	}

	public override IList<TMirror> GetSubdivisions<TMirror>(IRangeDataMapper<TMirror> mapper, IList<TMirror> dependentRangeDivisions)
	{
		Type type = GenericMemberUtility.GetAssignedTypeArguments(typeof(Mirror<>), typeof(TMirror)).Single().Assignments[0];
		Func<IDataMapper, IEnumerable, int, RangeDivisionsMode, IList> func = _getMirroredDivisionsMaker.Make(type);
		IList list = func(mapper, dependentRangeDivisions, 0, _underlyingMode);
		return (IList<TMirror>)list;
	}

	public void Update(RangeDivisionsMode value)
	{
		value.GuardParam("value").NotNull();
		_underlyingMode = value;
	}

	private static IList GetMirroredDivisions<TData>(IDataMapper dataMapperProxy, IEnumerable dependentRangeDivisions, int divisionsEstimate, RangeDivisionsMode mode)
	{
		IRangeDataMapper<TData> value = dataMapperProxy.AssertType<IProxy<IRangeDataMapper<TData>>>(new string[0]).Value;
		IList<Mirror<TData>> list = (IList<Mirror<TData>>)dependentRangeDivisions;
		IList<TData> originalDivisions;
		if (list == null)
		{
			int num = divisionsEstimate / 2;
			if (divisionsEstimate % 2 == 1)
			{
				num++;
			}
			originalDivisions = mode.GetDivisions(value, num);
		}
		else
		{
			int num2 = list.Count / 2 + 1;
			IList<TData> list2 = new TData[num2];
			for (int i = 0; i < num2; i++)
			{
				list2[i] = list[num2 - 1 + i].Value;
			}
			originalDivisions = mode.GetSubdivisions(value, list2);
		}
		bool isDependentGenerator = list != null;
		return BuildMirroredDivisions(originalDivisions, isDependentGenerator);
	}

	private static Mirror<TData>[] BuildMirroredDivisions<TData>(IList<TData> originalDivisions, bool isDependentGenerator)
	{
		int num = (isDependentGenerator ? (originalDivisions.Count * 2) : (originalDivisions.Count * 2 - 1));
		int num2 = (isDependentGenerator ? originalDivisions.Count : (originalDivisions.Count - 1));
		int num3 = (isDependentGenerator ? (num2 - 1) : num2);
		Mirror<TData>[] array = new Mirror<TData>[num];
		int num4 = 0;
		for (num4 = 0; num4 < num2; num4++)
		{
			TData value = originalDivisions[num3 - num4];
			Mirror<TData> mirror = new Mirror<TData>(value, isMirrored: true);
			array[num4] = mirror;
		}
		int num5 = 0;
		for (; num4 < num; num4++)
		{
			TData value2 = originalDivisions[num5];
			Mirror<TData> mirror2 = new Mirror<TData>(value2, isMirrored: false);
			array[num4] = mirror2;
			num5++;
		}
		return array;
	}
}
