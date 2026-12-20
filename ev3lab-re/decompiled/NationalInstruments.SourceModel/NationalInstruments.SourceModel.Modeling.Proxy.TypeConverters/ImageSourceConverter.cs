using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;

[Export(typeof(TypeConverter))]
[ExportMetadata("ConvertedType", typeof(ImageSource))]
public class ImageSourceConverter : Deserializer<ImageSource>
{
	protected override ImageSource StringToType(ITypeDescriptorContext context, CultureInfo culture, string input)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		string[] array = input.Split(new string[1] { ",,," }, StringSplitOptions.None);
		return (ImageSource)new BitmapImage(new Uri((array.Length > 1) ? array[1] : array[0], UriKind.Relative));
	}
}
