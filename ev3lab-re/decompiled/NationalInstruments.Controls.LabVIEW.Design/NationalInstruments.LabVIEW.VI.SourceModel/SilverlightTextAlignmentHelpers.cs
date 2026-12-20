using System;
using System.Windows;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public static class SilverlightTextAlignmentHelpers
{
	public static SilverlightTextAlignment ToSilverlightTextAlignment(this TextAlignment alignment)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected I4, but got Unknown
		return ((int)alignment) switch
		{
			0 => SilverlightTextAlignment.Center, 
			1 => SilverlightTextAlignment.Left, 
			2 => SilverlightTextAlignment.Right, 
			_ => throw new NotSupportedException(), 
		};
	}

	public static TextAlignment ToTextAlignment(this SilverlightTextAlignment alignment)
	{
		return alignment switch
		{
			SilverlightTextAlignment.Center => (TextAlignment)0, 
			SilverlightTextAlignment.Left => (TextAlignment)1, 
			SilverlightTextAlignment.Right => (TextAlignment)2, 
			_ => throw new NotSupportedException(), 
		};
	}
}
