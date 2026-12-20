using System;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace NationalInstruments.X3.Base.View;

public class AlternatingImageConverter : IndexBasedValueConverter<ItemsControl, Image, string>
{
	public string Alternating { get; set; }

	protected override void SetValue(Image image, int index, int collectionSize)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		image.Source = (ImageSource)new BitmapImage(new Uri((index % 2 == 0) ? Default : Alternating, UriKind.Relative));
	}
}
