using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Data;

namespace NationalInstruments.Controls.Rendering;

public interface IRenderTarget
{
	Control Owner { get; }

	void DrawLine(RenderTargetOptions options, Point relativeStart, Point relativeEnd);

	void DrawLines(RenderTargetOptions options, Buffer<double> xRelativeValues, Buffer<double> yRelativeValues);

	void DrawConstantLine(RenderTargetOptions options, Orientation orientation, double relativeValue);

	void DrawConstantLine(RenderTargetOptions options, Orientation orientation, Point relativeStart, double relativeLength, double startScreenOffset, double endScreenOffset);

	void DrawShape(RenderTargetOptions options, Point relativePosition, PointShape shape, Size screenSize);

	void DrawShapes(RenderTargetOptions options, Buffer<double> xRelativeValues, Buffer<double> yRelativeValues, PointShape shape, Size screenSize);

	void DrawArea(RenderTargetOptions options, Buffer<double> xRelativeValues, Buffer<double> yRelativeValues);

	Point RelativeToScreen(Point relativePosition);

	Point ScreenToRelative(Point screenPosition);
}
