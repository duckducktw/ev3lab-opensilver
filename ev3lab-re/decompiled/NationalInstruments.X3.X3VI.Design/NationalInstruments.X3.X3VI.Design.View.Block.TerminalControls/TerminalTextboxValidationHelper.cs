using System.Text.RegularExpressions;
using NationalInstruments.Shell.Restricted;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

public static class TerminalTextboxValidationHelper
{
	private const string FileNameAllowedCharacters = "\r\nABCDEFGHIJKLMNOPQRSTUVWXYZ\r\nabcdefghijklmnopqrstuvwxyz\r\n0123456789 _-";

	private const string ASCIICharacters = "\r\n!\"#$%&'()*+,-./0123456789:;<=>?@\r\nABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`\r\nabcdefghijklmnopqrstuvwxyz{|}~";

	private const string FileNameRegexPattern = "[^0-9a-zA-Z _-]";

	public static bool ValidateText(TextBoxValidationTooltip textBox, BlockTerminalViewModel viewModel, string newText, string newSerializedValue, IDataType dataType)
	{
		bool result = false;
		if (viewModel != null && viewModel.HasMaxInputLength && newText.Length > viewModel.MaxInputLength)
		{
			textBox.ValidationMessage = string.Format(OnePointOneDictionary.StringValidationMaxLength, viewModel.MaxInputLength.ToString());
			textBox.ShowValidationMessage();
			result = true;
		}
		else if (dataType.Equals(BuiltinDataType.String))
		{
			if (viewModel != null && viewModel.SpecialTerminalIsBrickFileName)
			{
				if (Regex.IsMatch(newText, "[^0-9a-zA-Z _-]"))
				{
					textBox.ValidationMessage = string.Format(OnePointOneDictionary.StringValidationFileName, "\r\nABCDEFGHIJKLMNOPQRSTUVWXYZ\r\nabcdefghijklmnopqrstuvwxyz\r\n0123456789 _-");
					textBox.ShowValidationMessage();
					result = true;
				}
				else
				{
					textBox.HideValidationMessage();
				}
			}
			else
			{
				bool flag = false;
				foreach (char c in newText)
				{
					if (c < ' ' || c > '~')
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					textBox.ValidationMessage = string.Format(OnePointOneDictionary.StringValidationASCII, "\r\n!\"#$%&'()*+,-./0123456789:;<=>?@\r\nABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`\r\nabcdefghijklmnopqrstuvwxyz{|}~");
					textBox.ShowValidationMessage();
					result = true;
				}
				else
				{
					textBox.HideValidationMessage();
				}
			}
		}
		else if (dataType.Equals(BuiltinDataType.Single) || dataType.Equals(BuiltinDataType.Double) || dataType.Equals(BuiltinDataType.SByte) || dataType.Equals(BuiltinDataType.Byte) || dataType.Equals(BuiltinDataType.Int32) || dataType.Equals(BuiltinDataType.UInt32) || dataType.Equals(BuiltinDataType.Int16) || dataType.Equals(BuiltinDataType.UInt16))
		{
			if (newSerializedValue == null)
			{
				textBox.ValidationMessage = OnePointOneDictionary.StringValidationNumber;
				textBox.ShowValidationMessage();
				result = true;
			}
			else
			{
				textBox.HideValidationMessage();
			}
		}
		else
		{
			textBox.HideValidationMessage();
		}
		return result;
	}
}
