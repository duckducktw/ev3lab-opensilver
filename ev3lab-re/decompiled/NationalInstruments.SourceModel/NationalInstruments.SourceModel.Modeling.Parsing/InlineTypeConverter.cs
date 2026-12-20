using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Reflection;
using NationalInstruments.Core;

namespace NationalInstruments.SourceModel.Modeling.Parsing;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class InlineTypeConverter : IInlineNodeVisitor
{
	private Stack<Assembly> _assemblies = new Stack<Assembly>();

	private Stack<Type> _types = new Stack<Type>();

	private bool _hasData;

	public Type SpecifiedType
	{
		get
		{
			if (_types.Count != 0)
			{
				return _types.Peek();
			}
			return null;
		}
	}

	public bool HasData => _hasData;

	public InlineTypeConverter()
	{
		_assemblies.Push(null);
	}

	public void VisitTyped(InlineTypedData typed)
	{
		_hasData = true;
		typed.DataType.AcceptVisitor(this);
	}

	public void VisitScalarLiteral(InlineScalarLiteral literal)
	{
		_hasData = true;
	}

	public void VisitRangeLiteral(InlineRangeLiteral range)
	{
		_hasData = true;
	}

	public void VisitListLiteral(InlineListLiteral list)
	{
		_hasData = true;
	}

	public void VisitArrayLiteral(InlineArrayLiteral array)
	{
		_hasData = true;
	}

	public void VisitMultiDimensionalArrayLiteral(InlineMultiDimensionalArrayLiteral array)
	{
		_hasData = true;
	}

	public void VisitScalarDataType(InlineScalarDataType scalarDataType)
	{
		string text = string.Join(".", scalarDataType.Name.Identifiers.ToArray());
		Type type;
		switch (text)
		{
		case "Void":
			type = typeof(void);
			break;
		case "Byte":
		case "UInt8":
			type = typeof(byte);
			break;
		case "Boolean":
			type = typeof(bool);
			break;
		case "SByte":
		case "Int8":
			type = typeof(sbyte);
			break;
		case "Int16":
			type = typeof(short);
			break;
		case "UInt16":
			type = typeof(ushort);
			break;
		case "Int32":
			type = typeof(int);
			break;
		case "UInt32":
			type = typeof(uint);
			break;
		case "Int64":
			type = typeof(long);
			break;
		case "UInt64":
			type = typeof(ulong);
			break;
		case "Single":
			type = typeof(float);
			break;
		case "Double":
			type = typeof(double);
			break;
		case "String":
			type = typeof(string);
			break;
		case "Object":
			type = typeof(object);
			break;
		default:
			type = (((object)_assemblies.Peek() == null) ? GetTypeFromAssembly(text) : _assemblies.Peek().GetType(text, throwOnError: false));
			if ((object)type == null)
			{
				throw new InlineConverterException(string.Format(CultureInfo.InvariantCulture, "\"{0}\" is not a known type", new object[1] { text }));
			}
			break;
		}
		_types.Push(type);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private Type GetTypeFromAssembly(string fullName)
	{
		fullName = fullName.Replace("Labview", "LabVIEW");
		foreach (Assembly availableAssembly in ReflectionHelpers.AvailableAssemblies)
		{
			Type type = availableAssembly.GetType(fullName, throwOnError: false);
			if ((object)type != null)
			{
				return type;
			}
		}
		return Type.GetType(fullName, throwOnError: false);
	}

	public void VisitArrayDataType(InlineArrayDataType arrayDataType)
	{
		arrayDataType.ScalarDataType.AcceptVisitor(this);
		Type type = _types.Pop();
		if ((object)type != null)
		{
			Type item = type.CreateArrayDataType(arrayDataType.Rank);
			_types.Push(item);
		}
		else
		{
			_types.Push(null);
		}
	}
}
