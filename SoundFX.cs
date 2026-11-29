using System.Windows.Media;

namespace Flappy;

internal class SoundFx
{
    private readonly MediaPlayer _mediaPlayer = new();

    internal void Play(string file)
    {
        _mediaPlayer.Open(new Uri(file));
        _mediaPlayer.Play();
    }
}