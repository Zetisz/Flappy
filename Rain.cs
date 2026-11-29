using System.Windows.Shapes;
using System.Windows.Threading;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Media;

namespace Flappy;

internal class Rain
{
    private Random rand = new Random();
    private Canvas canv;

    private List<Rectangle> raindrops = [];

    internal Rain(Canvas canv)
    {
        this.canv = canv;
    }

    internal void CreateRain()
    {
        for (var i = 0; i < 100; i++)
        {
            var drop = new Rectangle
            {
                Width = rand.Next(2, 6),
                Height = rand.Next(5, 15),
                Fill = Brushes.LightBlue,
                Opacity = rand.NextDouble() * 0.5 + 0.3
            };

            Canvas.SetLeft(drop, rand.Next(0, (int)canv.ActualWidth));
            Canvas.SetTop(drop, rand.Next(0, (int)canv.ActualHeight));

            canv.Children.Add(drop);
            raindrops.Add(drop);
        }
    }
    
    internal async void RainMovement()
    {
        foreach (var drop in raindrops)
        {
            var x = Canvas.GetLeft(drop);
            var y = Canvas.GetTop(drop);

            // Move diagonally down-left
            Canvas.SetLeft(drop, x - 2);
            Canvas.SetTop(drop, y + 5);

            // Respawn at top-right
            if (y > canv.ActualHeight || x < -drop.Width)
            {
                Canvas.SetLeft(drop, rand.Next(
                    (int)(canv.ActualWidth * 0.5),
                    Math.Max((int)canv.ActualWidth, 1)));

                Canvas.SetTop(drop, rand.Next(-100, 0));
            }
        }
    }
}