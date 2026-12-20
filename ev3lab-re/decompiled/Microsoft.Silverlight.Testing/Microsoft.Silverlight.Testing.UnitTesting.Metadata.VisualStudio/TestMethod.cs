using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Silverlight.Testing.Harness;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Microsoft.Silverlight.Testing.UnitTesting.Metadata.VisualStudio;

public class TestMethod : ITestMethod
{
	private const string ContextPropertyName = "TestContext";

	private const int DefaultPriority = 3;

	private static readonly object[] None = new object[0];

	private MethodInfo _methodInfo;

	public MethodInfo Method => _methodInfo;

	public bool Ignore => ReflectionUtility.HasAttribute(this, ProviderAttributes.IgnoreAttribute);

	public string Description
	{
		get
		{
			if (!(ReflectionUtility.GetAttribute(this, ProviderAttributes.DescriptionAttribute, inherit: true) is DescriptionAttribute descriptionAttribute))
			{
				return null;
			}
			return descriptionAttribute.Description;
		}
	}

	public virtual string Name => _methodInfo.Name;

	public string Category => null;

	public string Owner
	{
		get
		{
			if (ReflectionUtility.GetAttribute(this, ProviderAttributes.OwnerAttribute) is OwnerAttribute ownerAttribute)
			{
				return ownerAttribute.Owner;
			}
			return null;
		}
	}

	public IExpectedException ExpectedException
	{
		get
		{
			if (!(ReflectionUtility.GetAttribute(this, ProviderAttributes.ExpectedExceptionAttribute) is ExpectedExceptionAttribute expectedExceptionAttribute))
			{
				return null;
			}
			return new ExpectedException(expectedExceptionAttribute);
		}
	}

	public int? Timeout
	{
		get
		{
			if (!(ReflectionUtility.GetAttribute(this, ProviderAttributes.TimeoutAttribute, inherit: true) is TimeoutAttribute timeoutAttribute))
			{
				return null;
			}
			return timeoutAttribute.Timeout;
		}
	}

	public ICollection<ITestProperty> Properties
	{
		get
		{
			List<ITestProperty> list = new List<ITestProperty>();
			ICollection<Attribute> attributes = ReflectionUtility.GetAttributes(this, ProviderAttributes.TestProperty, inherit: true);
			if (attributes != null)
			{
				foreach (Attribute item in attributes)
				{
					if (item is TestPropertyAttribute testPropertyAttribute)
					{
						list.Add(new TestProperty(testPropertyAttribute.Name, testPropertyAttribute.Value));
					}
				}
			}
			return list;
		}
	}

	public ICollection<IWorkItemMetadata> WorkItems => null;

	public IPriority Priority => new Priority((!(ReflectionUtility.GetAttribute(this, ProviderAttributes.Priority, inherit: true) is PriorityAttribute priorityAttribute)) ? 3 : priorityAttribute.Priority);

	public event EventHandler<StringEventArgs> WriteLine;

	private TestMethod()
	{
	}

	public TestMethod(MethodInfo methodInfo)
		: this()
	{
		_methodInfo = methodInfo;
	}

	internal void OnWriteLine(string s)
	{
		WriteLine?.Invoke(this, new StringEventArgs(s));
	}

	public void DecorateInstance(object instance)
	{
		if (instance != null)
		{
			Type type = instance.GetType();
			PropertyInfo property = type.GetProperty("TestContext", BindingFlags.Instance | BindingFlags.Public);
			if ((object)property != null && property.CanWrite)
			{
				UnitTestContext value = new UnitTestContext(this);
				property.SetValue(instance, value, null);
			}
		}
	}

	public virtual IEnumerable<Attribute> GetDynamicAttributes()
	{
		return new Attribute[0];
	}

	public virtual void Invoke(object instance)
	{
		_methodInfo.Invoke(instance, None);
	}

	public override string ToString()
	{
		return Name;
	}
}
