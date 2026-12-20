using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.SourceModel.Modeling.Parsing;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class InlineInferredTypeConverter : IInlineNodeVisitor
{
	private Stack<List<Type>> _types = new Stack<List<Type>>();

	private CultureInfo _cultureInfo;

	private IDataType _expectedDataType;

	public Type InferredType => _types.Peek().FirstOrDefault();

	public InlineInferredTypeConverter(CultureInfo cultureInfo, IDataType expectedDataType)
	{
		_cultureInfo = cultureInfo;
		_expectedDataType = expectedDataType;
		_types.Push(new List<Type>());
	}

	public void VisitTyped(InlineTypedData typed)
	{
	}

	public void VisitScalarLiteral(InlineScalarLiteral literal)
	{
		_types.Peek().Add(literal.Convert(_cultureInfo, _expectedDataType.GetInnerTypeIfExists()).GetType());
	}

	public void VisitRangeLiteral(InlineRangeLiteral range)
	{
		throw new NotImplementedException();
	}

	public void VisitListLiteral(InlineListLiteral list)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private object WidthOf(Type t)
	{
		return Type.GetTypeCode(t) switch
		{
			TypeCode.Boolean => (object)1, 
			TypeCode.Byte => 2, 
			TypeCode.Char => 3, 
			TypeCode.Int16 => 4, 
			TypeCode.Int32 => 5, 
			TypeCode.Int64 => 6, 
			TypeCode.Single => 7, 
			TypeCode.Double => 8, 
			_ => -1, 
		};
	}

	public void VisitArrayLiteral(InlineArrayLiteral array)
	{
		Type item;
		if (array.Nodes.Count == 0 && _expectedDataType != null)
		{
			item = _expectedDataType.CompiledType;
		}
		else
		{
			_types.Push(new List<Type>());
			foreach (InlineNode node in array.Nodes)
			{
				node.AcceptVisitor(this);
			}
			List<Type> source = _types.Pop();
			IEnumerable<Type> source2 = source.Distinct();
			if (source2.Count() == 1)
			{
				item = source2.First().CreateArrayDataType(array.Rank);
			}
			else
			{
				Type type = source2.Where((Type t) => (object)t == typeof(string)).FirstOrDefault();
				Type type2 = (((object)type == null) ? source2.OrderByDescending((Type t) => WidthOf(t)).FirstOrDefault() : typeof(string));
				item = (((object)type2 == null) ? typeof(object).CreateArrayDataType(array.Rank) : type2.CreateArrayDataType(array.Rank));
			}
		}
		_types.Peek().Add(item);
	}

	public void VisitMultiDimensionalArrayLiteral(InlineMultiDimensionalArrayLiteral array)
	{
		_types.Push(new List<Type>());
		foreach (InlineNode node in array.Nodes)
		{
			node.AcceptVisitor(this);
		}
		List<Type> source = _types.Pop();
		IEnumerable<Type> source2 = source.Distinct();
		Type item;
		if (source2.Count() == 1)
		{
			Type type = source2.First();
			int num = array.Rank - 1;
			while (type.IsArray && num > 0)
			{
				type = type.GetElementType();
				num--;
			}
			item = type.CreateArrayDataType(array.Rank);
		}
		else
		{
			IEnumerable<Tuple<Type, int>> source3 = source2.Select((Type t) => GetNonArrayElementType(t));
			IEnumerable<Type> source4 = source3.Select((Tuple<Type, int> n) => n.Item1).Distinct();
			source3.Select((Tuple<Type, int> n) => n.Item2).Distinct();
			Type type2 = source4.Where((Type t) => (object)t == typeof(string)).FirstOrDefault();
			Type elementType = (((object)type2 == null) ? source4.OrderByDescending((Type t) => WidthOf(t)).FirstOrDefault() : typeof(string));
			item = elementType.CreateArrayDataType(array.Rank);
		}
		_types.Peek().Add(item);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private Tuple<Type, int> GetNonArrayElementType(Type t)
	{
		Type type = t;
		int num = 0;
		while (type.IsArray)
		{
			num++;
			type = type.GetElementType();
		}
		return Tuple.Create(type, num);
	}

	public void VisitScalarDataType(InlineScalarDataType scalarDataType)
	{
		throw new NotImplementedException();
	}

	public void VisitArrayDataType(InlineArrayDataType arrayDataType)
	{
		throw new NotImplementedException();
	}
}
