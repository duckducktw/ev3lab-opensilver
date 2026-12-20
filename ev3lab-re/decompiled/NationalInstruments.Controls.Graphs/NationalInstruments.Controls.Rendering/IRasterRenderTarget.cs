using System.Windows.Media;

namespace NationalInstruments.Controls.Rendering;

public interface IRasterRenderTarget : IRenderTarget
{
	int PixelWidth { get; }

	int PixelHeight { get; }

	void DrawRectangle(RenderTargetOptions options, int left, int top, int width, int height);

	void DrawRectangle(Color color, int left, int top, int width, int height);
}
