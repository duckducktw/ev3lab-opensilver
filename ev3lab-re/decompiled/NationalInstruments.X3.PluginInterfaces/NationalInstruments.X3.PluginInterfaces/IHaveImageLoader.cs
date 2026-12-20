using System.Windows.Media.Imaging;

namespace NationalInstruments.X3.PluginInterfaces;

public interface IHaveImageLoader
{
	byte[] ResizeImage(BitmapImage image);

	void LoadImage(BitmapImage image);
}
