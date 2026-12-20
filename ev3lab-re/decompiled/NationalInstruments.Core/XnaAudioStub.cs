
namespace Microsoft.Xna.Framework.Audio
{
    public class SoundEffect
    {
        public static SoundEffect FromStream(System.IO.Stream stream) => new SoundEffect();
        public SoundEffectInstance CreateInstance() => new SoundEffectInstance();
    }

    public class SoundEffectInstance
    {
        public void Play() { }
        public void Stop() { }
        public void Dispose() { }
    }
}
