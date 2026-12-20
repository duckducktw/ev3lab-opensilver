using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Xaml;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Converters;

public sealed class RangeConverter : TypeConverter
{
	private interface IConversionHelper
	{
		string Format(IRange range, CultureInfo culture);

		IRange Parse(string input, CultureInfo culture);
	}

	private sealed class ConversionHelper<TData, TFormatter> : IConversionHelper where TFormatter : struct, IDataTypeDescriptor<TData>, IOpComparison<TData>, IOpFormat<TData>
	{
		private static readonly TFormatter _ops = default;

		public string Format(IRange range, CultureInfo culture)
		{
			Range<TData> range2 = range.AssertType<Range<TData>>(new string[0]);
			TData result = default;
			TData result2 = default;
			string input = _ops.ToString(range2.Minimum, null, culture);
			string input2 = _ops.ToString(range2.Maximum, null, culture);
			string text = ((_ops.TryParse(input, null, culture, out result) && _ops.TryParse(input2, null, culture, out result2) && _ops.Compare(range2.Minimum, result) == 0 && _ops.Compare(range2.Maximum, result2) == 0) ? null : _ops.RoundTripFormat);
			return range.ToString(text, culture);
		}

		public IRange Parse(string input, CultureInfo culture)
		{
			return Range<TData>.Parse(input, culture);
		}
	}

	private const string LogCategory = "Range Converter";

	private static readonly IGenericMaker<Func<IConversionHelper>> _conversionHelperMaker = GenericMemberUtility.CreateTypeMaker<IConversionHelper>(new Type[1] { typeof(ConversionHelper<, >) });

	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		if ((object)sourceType != typeof(string))
		{
			return base.CanConvertFrom(context, sourceType);
		}
		return true;
	}

	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
	{
		if ((object)destinationType != typeof(string))
		{
			return base.CanConvertTo(context, destinationType);
		}
		return true;
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		if (value is string input)
		{
			Type rangeArgumentType = GetRangeArgumentType(context, culture, input);
			Func<IConversionHelper> func = _conversionHelperMaker.Make(rangeArgumentType);
			if (func != null)
			{
				IConversionHelper conversionHelper = func();
				return conversionHelper.Parse(input, culture);
			}
		}
		return base.ConvertFrom(context, culture, value);
	}

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
	{
		if (value is IRange range && (object)destinationType == typeof(string))
		{
			Type rangeArgumentType = GetRangeArgumentType(context);
			Func<IConversionHelper> func = _conversionHelperMaker.Make(range.DataType);
			if ((object)rangeArgumentType == null || func == null)
			{
				return range.ToString("S", culture);
			}
			IConversionHelper conversionHelper = func();
			return conversionHelper.Format(range, culture);
		}
		return base.ConvertTo(context, culture, value, destinationType);
	}

	internal static string[] GetInputParts(string input, IFormatProvider formatProvider)
	{
		string listSeparator = ConversionUtility.GetListSeparator(formatProvider);
		return input.Split(new string[1] { listSeparator }, StringSplitOptions.None);
	}

	private static Type GetDestinationType(IDestinationTypeProvider service)
	{
		try
		{
			return service.GetDestinationType();
		}
		catch (NullReferenceException exception)
		{
			Log.Error("Range Converter", exception);
			return null;
		}
	}

	private static Type GetRangeArgumentType(ITypeDescriptorContext context)
	{
		IDestinationTypeProvider valueOrDefault = context.GetValueOrDefault((ITypeDescriptorContext c) => c.GetService<IDestinationTypeProvider>());
		Type valueOrDefault2 = valueOrDefault.GetValueOrDefault(GetDestinationType);
		ReadOnlyCollection<TypeArgumentAssignments> assignedTypeArguments = GenericMemberUtility.GetAssignedTypeArguments(typeof(Range<>), valueOrDefault2 ?? typeof(IRange));
		return (assignedTypeArguments.Count > 0) ? assignedTypeArguments[0].Assignments[0] : null;
	}

	private static Type GetRangeArgumentType(ITypeDescriptorContext context, CultureInfo culture, string input)
	{
		Type type = GetRangeArgumentType(context);
		if ((object)type == null)
		{
			string[] inputParts = GetInputParts(input, culture);
			type = ((inputParts.Length == 3) ? ConversionUtility.GetNamedType(inputParts[2]) : typeof(double));
		}
		return type;
	}
}
