using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.SourceModel.Modeling.Parsing;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class InlineDataConverter : IInlineNodeVisitor
{
	private CultureInfo _cultureInfo;

	private Stack<Type> _types = new Stack<Type>();

	private IDataType _expectedDataType;

	private Stack<List<object>> _instances = new Stack<List<object>>();

	public object Data
	{
		get
		{
			if (_instances.Peek().Count > 0)
			{
				return _instances.Peek().FirstOrDefault();
			}
			return _types.Peek();
		}
	}

	public InlineDataConverter(Type type, CultureInfo cultureInfo, IDataType expectedDataType)
	{
		_cultureInfo = cultureInfo;
		_expectedDataType = expectedDataType;
		_types.Push(type);
		_instances.Push(new List<object>());
	}

	public void VisitTyped(InlineTypedData typed)
	{
		typed.Node.AcceptVisitor(this);
	}

	public void VisitScalarLiteral(InlineScalarLiteral literal)
	{
		Type type = _types.Peek();
		Type conversionType = (type.IsArray ? type.GetElementType() : type);
		object obj;
		if ((object)type == typeof(object))
		{
			obj = literal.Convert(_cultureInfo, _expectedDataType.GetInnerTypeIfExists());
		}
		else
		{
			obj = (((object)type != typeof(string)) ? Convert.ChangeType(literal.Convert(_cultureInfo, _expectedDataType.GetInnerTypeIfExists()), conversionType, CultureInfo.InvariantCulture) : literal.Convert(_cultureInfo, _expectedDataType.GetInnerTypeIfExists()).ToString());
		}
		if (type.IsArray)
		{
			Type elementType = type.GetElementType();
			Array array = Array.CreateInstance(elementType, 1);
			array.SetValue(obj, 0);
			_instances.Peek().Add(array);
		}
		else
		{
			_instances.Peek().Add(obj);
		}
	}

	public void VisitRangeLiteral(InlineRangeLiteral range)
	{
		throw new NotImplementedException();
	}

	public void VisitListLiteral(InlineListLiteral list)
	{
		throw new NotImplementedException();
	}

	public void VisitArrayLiteral(InlineArrayLiteral array)
	{
		Type type = _types.Peek();
		if (!type.IsArray)
		{
			return;
		}
		Type elementType = type.GetElementType();
		Array array2 = Array.CreateInstance(elementType, array.Nodes.Count);
		_types.Push(elementType);
		_instances.Push(new List<object>());
		foreach (InlineNode node in array.Nodes)
		{
			node.AcceptVisitor(this);
		}
		int num = 0;
		foreach (object item in _instances.Peek())
		{
			array2.SetValue(item, num);
			num++;
		}
		_instances.Pop();
		_instances.Peek().Add(array2);
		_types.Pop();
	}

	public void VisitMultiDimensionalArrayLiteral(InlineMultiDimensionalArrayLiteral array)
	{
		Type type = _types.Peek();
		if (!type.IsArray)
		{
			return;
		}
		Type elementType = type.GetElementType();
		int[] array2 = (from n in array.Dimensions.OfType<InlineScalarLiteral>()
			select (int)n.Convert(_cultureInfo, _expectedDataType.GetInnerTypeIfExists())).ToArray();
		Array array3;
		try
		{
			array3 = Array.CreateInstance(elementType, array2);
		}
		catch (ArgumentException innerException)
		{
			throw new ArgumentException("Multi-dimensional array had invalid dimensions.", innerException);
		}
		if (!type.Equals(array3.GetType()))
		{
			throw new ArgumentException("The multi-dimensional array we created was not the type we expected.");
		}
		Type type2 = elementType.MakeArrayType();
		for (int num = 1; num < array.Rank - 1; num++)
		{
			type2 = type2.MakeArrayType();
		}
		_types.Push(type2);
		_instances.Push(new List<object>());
		foreach (InlineNode node in array.Nodes)
		{
			node.AcceptVisitor(this);
		}
		List<object> list = _instances.Pop();
		int[] array4 = new int[array.Rank];
		int num2 = array2.Length;
		int num3 = num2 - 1;
		int num4 = array3.Length;
		while (num4 > 0)
		{
			int num5 = 0;
			object obj = list[array4[num5]];
			Array array5 = obj as Array;
			while (num5 < num2 - 1 && array5 != null)
			{
				num5++;
				obj = array5.GetValue(array4[num5]);
				array5 = obj as Array;
			}
			array3.SetValue(obj, array4);
			num4--;
			num3 = num2 - 1;
			array4[num3]++;
			while (array4[num3] == array2[num3])
			{
				array4[num3] = 0;
				num3--;
				if (num3 < 0)
				{
					break;
				}
				array4[num3]++;
			}
			if (num3 < 0)
			{
				break;
			}
		}
		_instances.Peek().Add(array3);
		_types.Pop();
	}

	public void VisitScalarDataType(InlineScalarDataType scalarDataType)
	{
		_instances.Peek().Add(_types.Peek());
	}

	public void VisitArrayDataType(InlineArrayDataType arrayDataType)
	{
		_instances.Peek().Add(_types.Peek());
	}
}
