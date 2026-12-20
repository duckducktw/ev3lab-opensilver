namespace System.Windows.Data;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public sealed class ValueConversionAttribute : Attribute
{
	private Type _sourceType;

	private Type _targetType;

	private Type _parameterType;

	public Type ParameterType
	{
		get
		{
			return _parameterType;
		}
		set
		{
			_parameterType = value;
		}
	}

	public Type SourceType => _sourceType;

	public Type TargetType => _targetType;

	public ValueConversionAttribute(Type sourceType, Type targetType)
	{
		if ((object)sourceType == null)
		{
			throw new ArgumentNullException("sourceType");
		}
		if ((object)targetType == null)
		{
			throw new ArgumentNullException("targetType");
		}
		_sourceType = sourceType;
		_targetType = targetType;
	}

	public override int GetHashCode()
	{
		return _sourceType.GetHashCode() + _targetType.GetHashCode();
	}
}
