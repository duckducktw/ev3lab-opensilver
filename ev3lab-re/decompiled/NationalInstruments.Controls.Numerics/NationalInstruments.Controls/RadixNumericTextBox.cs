using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public class RadixNumericTextBox<TData> : NumericTextBase<TData, TData>
{
	private static readonly IOpFormatInBase<TData> _opsFormatInBase;

	private static readonly IOpSigned<TData> _opsSigned;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty RadixVisibilityProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty RadixBaseProperty;

	protected override bool HandleExponentialInput => RadixBase == RadixBase.Decimal;

	[Category("Appearance")]
	public Visibility RadixVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(RadixVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(RadixVisibilityProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public RadixBase RadixBase
	{
		get
		{
			return (RadixBase)((DependencyObject)this).GetValue(RadixBaseProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RadixBaseProperty, (object)value);
		}
	}

	protected override string FormatValue(TData value)
	{
		int radixBase = (int)RadixBase;
		return _opsFormatInBase.ToString(value, radixBase, null);
	}

	protected override TData ParseFormattedValue(string input)
	{
		bool flag;
		if (RadixBase == RadixBase.Decimal)
		{
			flag = false;
		}
		else
		{
			string negativeSign = CultureInfo.CurrentCulture.NumberFormat.NegativeSign;
			flag = input.OrdinalStartsWith(negativeSign);
			if (flag)
			{
				input = input.Substring(negativeSign.Length);
			}
		}
		int radixBase = (int)RadixBase;
		TData val = _opsFormatInBase.Parse(input, radixBase, null);
		if (flag && _opsSigned != null)
		{
			val = _opsSigned.Negate(val);
		}
		return val;
	}

	protected override bool ShouldCharacterCauseRoundingAwayFromZero(char firstFractionalCharacter)
	{
		string roundingCharacters = GetRoundingCharacters(RadixBase);
		return roundingCharacters.IndexOf(firstFractionalCharacter) >= 0;
	}

	private static IOpFormatInBase<TData> GetFormatDescriptor()
	{
		IDataTypeDescriptor<TData> descriptor = Default<TData>.Descriptor;
		IOpFormatInBase<TData> opFormatInBase = descriptor as IOpFormatInBase<TData>;
		opFormatInBase.GuardValue("TData").Satisfies(opFormatInBase != null, "Data type {0} does not support required base formatting operations for {1}.", typeof(TData), typeof(RadixNumericTextBox<TData>).Name);
		return opFormatInBase;
	}

	private static string GetRoundingCharacters(RadixBase radix)
	{
		return radix switch
		{
			RadixBase.Binary => "1", 
			RadixBase.Octal => "4567", 
			RadixBase.Hexadecimal => "89abcdefABCDEF", 
			_ => "56789", 
		};
	}

	private void OnRadixBaseChanged()
	{
		InvalidateFormattedValue();
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static RadixNumericTextBox()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected Obj, but got Unknown
		_opsFormatInBase = GetFormatDescriptor();
		_opsSigned = _opsFormatInBase as IOpSigned<TData>;
		RadixVisibilityProperty = DependencyProperty.Register("RadixVisibility", typeof(Visibility), typeof(RadixNumericTextBox<TData>), new PropertyMetadata((object)(Visibility)0));
		RadixBaseProperty = DependencyProperty.Register("RadixBase", typeof(RadixBase), typeof(RadixNumericTextBox<TData>), new PropertyMetadata((object)RadixBase.Decimal, (PropertyChangedCallback)RadixBaseChangedShim));
	}

	private static void RadixBaseChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RadixNumericTextBox<TData> radixNumericTextBox = (RadixNumericTextBox<TData>)(object)d;
		radixNumericTextBox.OnRadixBaseChanged();
	}
}
