using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Flappy
{
    internal sealed record Scene( // AI
        Canvas Canvas,
        Image Burd,
        Label ScoreLabel,
        List<Pipe> Pipes
    );

    internal static class WorldBuilder
    {
        internal static Scene Create(double windowWidth, int pipeNumber, Style pixelStyle)
        {
            var canv = new Canvas { Background = Brushes.MistyRose };
            var pipes = new List<Pipe>();

            // Background decoration
            var deco = new Image
            {
                Width = 600,
                Height = 200,
                Source = new BitmapImage(new Uri("pack://application:,,,/imgs/decoration.png")),
                Stretch = Stretch.Fill
            };
            canv.Children.Add(deco);

            // Pipes
            for (var i = 0; i < pipeNumber; i++)
            {
                var part1 = new Image
                {
                    Width = 100,
                    Height = 500,
                    Source = new BitmapImage(new Uri("pack://application:,,,/imgs/pipe-top-candy.png")),
                    Stretch = Stretch.Fill
                };

                var part2 = new Image
                {
                    Width = 100,
                    Height = 500,
                    Source = new BitmapImage(new Uri("pack://application:,,,/imgs/pipe-bottom-candy.png")),
                    Stretch = Stretch.Fill
                };

                var pipe = new Pipe(part1, part2);

                canv.Children.Add(pipe.Top);
                canv.Children.Add(pipe.Bottom);

                Canvas.SetLeft(pipe.Top, windowWidth * (pipeNumber - i));
                Canvas.SetLeft(pipe.Bottom, windowWidth * (pipeNumber - i));
                Canvas.SetTop(pipe.Top, -190);
                Canvas.SetTop(pipe.Bottom, 490);
                pipes.Add(pipe);
            }

            // Burd
            var burd = new Image
            {
                Width = 80,
                Height = 80,
                Source = new BitmapImage(new Uri("pack://application:,,,/imgs/burd-rudolph.png")),
                Stretch = Stretch.Fill
            };
            canv.Children.Add(burd);
            Canvas.SetLeft(burd, 150);
            Canvas.SetTop(burd, 200);

            // Score label
            var lblScore = new Label
            {
                Content = "0",
                FontSize = 60,
                Foreground = Brushes.IndianRed,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top,
                Style = pixelStyle
            };
            Canvas.SetLeft(lblScore, 20);
            Canvas.SetTop(lblScore, 140);
            canv.Children.Add(lblScore);

            return new Scene(canv, burd, lblScore, pipes);
        }
    }
}