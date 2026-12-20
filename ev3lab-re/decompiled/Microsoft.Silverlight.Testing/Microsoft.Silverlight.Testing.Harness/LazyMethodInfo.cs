using System;
using System.Reflection;

namespace Microsoft.Silverlight.Testing.Harness;

public class LazyMethodInfo
{
	private Type _attributeType;

	private Type _searchType;

	private bool _hasSearched;

	private MethodInfo _methodInfo;

	protected Type AttributeType => _attributeType;

	protected Type SearchType => _searchType;

	protected bool HasSearched
	{
		get
		{
			return _hasSearched;
		}
		set
		{
			_hasSearched = value;
		}
	}

	protected MethodInfo MethodInfo
	{
		get
		{
			return _methodInfo;
		}
		set
		{
			_methodInfo = value;
		}
	}

	public LazyMethodInfo(Type attributeType)
	{
		_attributeType = attributeType;
	}

	public LazyMethodInfo(Type searchType, Type attributeType)
		: this(attributeType)
	{
		_searchType = searchType;
	}

	public MethodInfo GetMethodInfo()
	{
		if (!_hasSearched)
		{
			Search();
		}
		return _methodInfo;
	}

	public bool HasMethodInfo()
	{
		if (!_hasSearched)
		{
			Search();
		}
		return (object)_methodInfo != null;
	}

	protected virtual void Search()
	{
		if (!_hasSearched)
		{
			_methodInfo = ReflectionUtility.GetOneMethodWithAttribute(_searchType, _attributeType);
			_hasSearched = true;
		}
	}
}
