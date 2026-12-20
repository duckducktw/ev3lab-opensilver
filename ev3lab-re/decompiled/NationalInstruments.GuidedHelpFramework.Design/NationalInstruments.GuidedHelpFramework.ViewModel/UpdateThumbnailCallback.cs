using System.Windows.Media.Imaging;

namespace NationalInstruments.GuidedHelpFramework.ViewModel;

public delegate void UpdateThumbnailCallback(WriteableBitmap wb, bool failedToMakeThumbnail, int parentIndex, int index);
