using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Descriptors;

public sealed class TypeArgumentAssignments
{
	private readonly Type _baseType;

	private readonly Type _closedBaseType;

	private readonly Type _derivedType;

	private readonly ReadOnlyCollection<Type> _arguments;

	private readonly ReadOnlyCollection<Type> _assignments;

	private string _toString;

	public Type BaseType => _baseType;

	public Type ClosedBaseType => _closedBaseType;

	public Type DerivedType => _derivedType;

	public ReadOnlyCollection<Type> Arguments => _arguments;

	public ReadOnlyCollection<Type> Assignments => _assignments;

	internal TypeArgumentAssignments(Type baseType, Type closedBaseType, Type derivedType, IList<Type> arguments, IList<Type> assignments)
	{
		_baseType = baseType;
		_closedBaseType = closedBaseType;
		_derivedType = derivedType;
		_arguments = arguments.ToReadOnlyCollection();
		_assignments = assignments.ToReadOnlyCollection();
	}

	public override string ToString()
	{
		if (_toString == null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			CommonExtensions.AppendTypeName(stringBuilder, DerivedType, null);
			stringBuilder.Append(" : ");
			CommonExtensions.AppendTypeName(stringBuilder, BaseType, Assignments);
			_toString = stringBuilder.ToString();
		}
		return _toString;
	}
}
