using System.Windows.Media;

namespace Flappy;

internal class SoundFX
{
    private MediaPlayer mediaPlayer = new MediaPlayer();

    internal void Play(string file)
    {
        mediaPlayer.Open(new Uri(file));
        mediaPlayer.Play();
    }
}