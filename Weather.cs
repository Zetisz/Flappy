using System.Windows.Shapes;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Flappy;

internal class Weather
{
    private Random rand = new();
    private Canvas canv;
    private int dynaIndex;
    private string type;

    private List<Image> raindrops = [];
    private List<Rectangle> fog = [];

    internal Weather(Canvas canv)
    {
        this.canv = canv;
        type = "none";
    }

    internal bool Dynamic(int score)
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
                    RainMovement(true);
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
            {
                if (score % 10 == 0 && score > 0)
                {
                    dynaIndex = score;
                    type = rand.Next(3) switch // random weather
                    {
                        0 =>
                            "rain",
                        1 =>
                            "fog",
                        _ => "none"
                    };
                }
                else
                {
                    RainMovement(false);
                }
                
                break;
            }
        }
        return false;
    }
    
    // RAIN
    private void CreateRain()
    {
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

            Canvas.SetLeft(drop, canv.ActualHeight);
            Canvas.SetTop(drop, canv.ActualWidth);

            canv.Children.Add(drop);
            raindrops.Add(drop);
        }
    }

    private void RainMovement(bool isRaining)
    {
        if (raindrops.Count <= 0 && isRaining)
        {   
            CreateRain();
        }
        else if (raindrops.Count >= 0)
        {
            foreach (var drop in raindrops.ToList())
            {
                var x = Canvas.GetLeft(drop);
                var y = Canvas.GetTop(drop);
            
                Canvas.SetLeft(drop, x - 2);
                Canvas.SetTop(drop, y + rand.Next(2, 6));
            
                if (y > canv.ActualHeight + rand.Next(0, 100) || x < -drop.Width * 3 + rand.Next(0, 100))
                {
                    if (isRaining)
                    {
                        Canvas.SetLeft(drop, rand.Next(0, Math.Max((int)canv.ActualWidth, 1)) + 200);

                        Canvas.SetTop(drop, rand.Next(-100, 0));
                    }
                    else
                    {
                        Canvas.SetLeft(drop, 2000);
                        Canvas.SetTop(drop, -1000);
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
    
    
    // FOG

    private void CreateFog()
    {
        var stream = new Rectangle
        {
            Width = canv.ActualWidth,
            Height = canv.ActualHeight,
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