using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Flappy;

internal class Weather
{
    private readonly Random rand = new();
    private readonly Canvas canv;
    private int dynaIndex;
    private string type;

    private readonly List<Image> raindrops = [];
    private readonly List<Rectangle> fog = [];

    // Speeds in pixels per second
    private const double RainMinDownSpeedPxPerSec = 220.0;
    private const double RainMaxDownSpeedPxPerSec = 380.0;

    internal Weather(Canvas canv)
    {
        this.canv = canv;
        type = "none";
    }

    internal bool Dynamic(int score, double dt)
    {
        switch (type)
        {
            case "rain":
                if (dynaIndex == score - 7)
                {
                    type = "none";
                }
                else
                {
                    RainMovement(true, dt);
                    return true;
                }
                break;

            case "fog":
                if (dynaIndex == score)
                {
                    if (fog.Count <= 80)
                        CreateFog();
                }
                else if (dynaIndex == score - 4)
                {
                    ClearFog();
                    type = "none";
                }
                break;

            default:
                if (score % 10 == 0 && score > 0)
                {
                    dynaIndex = score;
                    type = rand.Next(2) switch
                    {
                        0 => "rain",
                        1 => "fog",
                        _ => "none"
                    };
                }
                else
                {
                    RainMovement(false, dt);
                }
                break;
        }

        return false;
    }

    private void CreateRain()
    {
        int widthBound = Math.Max((int)canv.ActualWidth, 600);

        for (var i = 0; i < 30; i++)
        {
            var drop = new Image
            {
                Width = rand.Next(40, 60),
                Height = rand.Next(20, 40),
                Opacity = rand.NextDouble() * 0.5 + 0.3,
                Source = new BitmapImage(new Uri("pack://application:,,,/imgs/candy.png")),
                Stretch = Stretch.Fill
            };

            Canvas.SetLeft(drop, rand.Next(0, widthBound));
            Canvas.SetTop(drop, rand.Next(-200, 0));

            canv.Children.Add(drop);
            raindrops.Add(drop);
        }
    }

    private void RainMovement(bool isRaining, double dt)
    {
        if (raindrops.Count <= 0 && isRaining)
        {
            CreateRain();
        }
        else if (raindrops.Count > 0)
        {
            double heightBound = canv.ActualHeight;
            int widthBound = (int)canv.ActualWidth;

            foreach (var drop in raindrops.ToList())
            {
                var x = Canvas.GetLeft(drop);
                var y = Canvas.GetTop(drop);

                double downSpeed = rand.NextDouble() * (RainMaxDownSpeedPxPerSec - RainMinDownSpeedPxPerSec) + RainMinDownSpeedPxPerSec;

                x -= 220.0 * dt; // moves LEFT
                y += downSpeed * dt;

                Canvas.SetLeft(drop, x);
                Canvas.SetTop(drop, y);

                if (y > heightBound + 40 || x < -drop.Width * 2)
                {
                    if (isRaining)
                    {
                        Canvas.SetLeft(drop, rand.Next(0, Math.Max(widthBound + 150, 1)));
                        Canvas.SetTop(drop, rand.Next(-120, -20));
                    }
                    else
                    {
                        canv.Children.Remove(drop);
                        raindrops.Remove(drop);
                    }
                }
            }
        }
    }

    internal void ClearRain()
    {
        if (raindrops.Count > 0)
        {
            foreach (var drop in raindrops)
            {
                canv.Children.Remove(drop);
            }
            raindrops.Clear();
        }
    }

    private void CreateFog()
    {
        var stream = new Rectangle
        {
            Width = canv.ActualWidth > 0 ? canv.ActualWidth : 800,
            Height = canv.ActualHeight > 0 ? canv.ActualHeight : 800,
            Fill = Brushes.Gray,
            Opacity = 0.1
        };

        Canvas.SetLeft(stream, 0);
        Canvas.SetTop(stream, 0);

        canv.Children.Add(stream);
        fog.Add(stream);
    }

    internal void ClearFog()
    {
        foreach (var stream in fog)
        {
            canv.Children.Remove(stream);
        }

        fog.Clear();
    }
}