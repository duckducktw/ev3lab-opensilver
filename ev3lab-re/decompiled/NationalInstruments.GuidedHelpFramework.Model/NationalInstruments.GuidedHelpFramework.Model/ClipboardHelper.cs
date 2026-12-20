namespace NationalInstruments.GuidedHelpFramework.Model;

public static class ClipboardHelper
{
	public static ClipboardDataType StringToClipboardDataTypeEnum(string type)
	{
		return type switch
		{
			"Rtf" => ClipboardDataType.Rtf, 
			"UnicodeText" => ClipboardDataType.UnicodeText, 
			"Text" => ClipboardDataType.Text, 
			"Base64Image" => ClipboardDataType.Base64Image, 
			_ => ClipboardDataType.None, 
		};
	}
}
