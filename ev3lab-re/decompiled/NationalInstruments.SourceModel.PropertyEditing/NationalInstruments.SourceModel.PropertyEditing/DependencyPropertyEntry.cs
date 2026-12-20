using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace NationalInstruments.SourceModel.PropertyEditing;

public class DependencyPropertyEntry : ReflectionPropertyEntryBase
{
	private readonly FieldInfo _fieldInfo;

	private readonly string _baseName;

	private readonly bool _isReadOnly;

	private readonly Type _propertyType;

	public override string DisplayName => _baseName;

	public override string PropertyName => AttachedType.Name + "." + _baseName;

	public string BasicPropertyName => _baseName;

	public override Type PropertyType => _propertyType;

	public override bool IsReadOnly => _isReadOnly;

	public Type AttachedType => MemberInfo.DeclaringType;

	protected override MemberInfo MemberInfo => _fieldInfo;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "f", Justification = "TODO")]
	public DependencyPropertyEntry(FieldInfo f, IPropertyMetadataProvider metadata)
		: base(metadata)
	{
		if (!DependencyPropertyHelper.IsAttachedPropertyMemo[f])
		{
			throw new ArgumentException("Not an attached property");
		}
		_fieldInfo = f;
		BindingFlags bindingAttr = BindingFlags.Static | BindingFlags.Public;
		int length = f.Name.LastIndexOf("Property", StringComparison.Ordinal);
		_baseName = f.Name.Substring(0, length);
		string name = "Set" + _baseName;
		MethodInfo method = f.DeclaringType.GetMethod(name, bindingAttr);
		_isReadOnly = (object)method == null;
		string name2 = "Get" + _baseName;
		MethodInfo method2 = f.DeclaringType.GetMethod(name2, bindingAttr);
		_propertyType = method2.ReturnType;
	}
}
