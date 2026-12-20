using System;

// OpenSilver XAML compiler emits a compile-time reference to the factory class of a
// cross-assembly ResourceDictionary Source URI. Here Controls references LabVIEW (reverse
// direction of the project graph) so we provide a no-op loader; the Source URI still
// resolves at runtime to the real factory in the NationalInstruments.Controls.LabVIEW assembly.
public sealed class ǀǀNationalinstrumentsǀǀControlsǀǀLabviewǀǀComponentǀǀThemesǀǀConvertersǀǀXamlǀǀFactory
    : global::OpenSilver.Internal.Xaml.IXamlComponentLoader
{
    public void LoadComponent(object component)
    {
    }
}
