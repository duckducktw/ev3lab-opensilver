using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace NationalInstruments.SourceModel.PropertyEditing;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT015:TypeNamesDoNotUseMfcConventions", Justification = "TODO")]
[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "CLR", Justification = "TODO")]
public sealed class CLRPropertyEntry : ReflectionPropertyEntryBase
{
	private readonly PropertyInfo _propertyInfo;

	public override string PropertyName => _propertyInfo.Name;

	public override string DisplayName => _propertyInfo.Name;

	public override Type PropertyType => _propertyInfo.PropertyType;

	public override bool IsReadOnly
	{
		get
		{
			if (_propertyInfo.CanWrite)
			{
				return (object)_propertyInfo.GetSetMethod(nonPublic: false) == null;
			}
			return true;
		}
	}

	protected override MemberInfo MemberInfo => _propertyInfo;

	public CLRPropertyEntry(PropertyInfo propertyInfo, IPropertyMetadataProvider metadata)
		: base(metadata)
	{
		_propertyInfo = propertyInfo;
	}
}
