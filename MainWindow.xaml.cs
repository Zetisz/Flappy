using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Flappy
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly Movement _movementSys;
        private readonly SoundFx _sfx;
        private Weather _weather = null!;
        private Image burd = null!;
        private Label LblScore = null!;
        private bool isGoing;
        private bool isRaining;
        private bool afterStart;
        private bool falling;
        private List<Pipe> pipes = [];
        private int pipeNumber = 2;
        private int score;
        
        public MainWindow()
        {
            InitializeComponent();
            _movementSys = new Movement();
            _sfx = new SoundFx();
            CompositionTarget.Rendering += OnRender!;
        }

        
        // GAME LOOP
        private void OnRender(object sender, EventArgs e)
        {
            if (isGoing)
            {
                isRaining = score is > 10 and < 20; // rain
                _weather.RainMovement(isRaining);
                
                isGoing = _movementSys.BurdMovement(burd, isRaining);
                
                foreach (var pipe in pipes)
                {
                    _movementSys.PipeMovement(pipe, pipes);
                    isGoing = isGoing && IsColliding(pipe);
                }

                if (score == 26)
                {
                    _weather.CreateFog();
                }

                if (score == 29)
                {
                    _weather.ClearFog();
                }
            }
            else if (falling) // falling animation
            {
                falling = _movementSys.FallFromGrace(burd);
            }
            else if (afterStart) // Game over
            {
                PlayAgainMenu();
            }
        }

        private bool IsColliding(Pipe pipe) // collision detection
        {
            var burdRect = new Rect(Canvas.GetLeft(burd), Canvas.GetTop(burd), burd.Width - 10, burd.Height - 20);
            var pipeTopRect = new Rect(Canvas.GetLeft(pipe.Top), Canvas.GetTop(pipe.Top), pipe.Top.Width - 5, pipe.Top.Height - 15);
            var pipeBottomRect = new Rect(Canvas.GetLeft(pipe.Bottom), Canvas.GetTop(pipe.Bottom), pipe.Bottom.Width - 5, pipe.Bottom.Height);

            if (burdRect.IntersectsWith(pipeBottomRect) || burdRect.IntersectsWith(pipeTopRect))
            {
                _sfx.Play("hit");
                Thread.Sleep(400);
                _sfx.Play("fall");
                return false;
            }
            if (!pipe.HasScored && Canvas.GetLeft(pipe.Top) + pipe.Top.Width < Canvas.GetLeft(burd))
            {
                score++;
                LblScore.Content = score.ToString();
                pipe.HasScored = true;
                _sfx.Play("point");
            }

            return true;
        }

        
        // MENU
        private void BtnStart_Click(object sender, RoutedEventArgs e) // Start Game & Setup
        {
            GridMain.Children.Clear();
            pipes.Clear();
            score = 0;

            var canv = new Canvas { Background = Brushes.MistyRose };
            _weather = new Weather(canv);
            
            // background decoration
            
            var deco = new Image
            {
                Width = 600,
                Height = 200,
                Source = new BitmapImage(new Uri("pack://application:,,,/imgs/decoration.png")),
                Stretch = Stretch.Fill
            };
            canv.Children.Add(deco);

            // init pipe
            
            for (var i = 0; i < pipeNumber; i++) // init obstacles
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
                
                Canvas.SetLeft(pipe.Top,  Width * (pipeNumber - i));
                Canvas.SetLeft(pipe.Bottom,  Width *  (pipeNumber - i));
                Canvas.SetTop(pipe.Top, -190);
                Canvas.SetTop(pipe.Bottom, 490);
                pipes.Add(pipe);
            }
            
            // init burd
            
            burd = new Image
            {
                Width = 80,
                Height = 80,
                Source = new BitmapImage(new Uri("pack://application:,,,/imgs/burd-rudolph.png")),
                Stretch = Stretch.Fill
            };

            canv.Children.Add(burd);
            GridMain.Children.Add(canv);
            Canvas.SetLeft(burd, 0 + 150);
            Canvas.SetTop(burd, 200);
            _movementSys.BurdRotationInit(burd);
            
            // init score label
            
            LblScore = new Label
            {
                Content = "0",
                FontSize = 60,
                Foreground = Brushes.IndianRed,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top,
                Style = (Style)FindResource("Pixel")
            };

            Canvas.SetLeft(LblScore, 20);
            Canvas.SetTop(LblScore, 140);

            canv.Children.Add(LblScore);
            
            afterStart = true;
            falling = true;
            isGoing = true; // Game has started
            
            _sfx.Play("swoosh");
        }

        private void PlayAgainMenu()
        {
            GridMain.Children.Clear();
            falling = false;
            afterStart = false;
            _weather.ClearFog();
            _weather.ClearRain();
            _movementSys.ResetMovement();

            var lblGameOver = new Label
            {
                Content = "Game Over",
                FontSize = 60,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 40, 0, 0),
                Style = (Style)FindResource("Pixel"),
                Foreground = Brushes.RosyBrown
            };
            
            var lblGameOverShadow = new Label
            {
                Content = "Game Over",
                FontSize = 60,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(10, 42, 0, 0),
                Style = (Style)FindResource("Pixel"),
                Foreground = Brushes.IndianRed
            };

            var lblScore = new Label
            {
                Content = "Score: " + score,
                FontSize = 60,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 120, 0, 0),
                Style = (Style)FindResource("Pixel"),
                Foreground = Brushes.RosyBrown
            };

            var btnPlayAgain = new Button
            {
                Content = "Play Again",
                FontSize = 40,
                HorizontalAlignment = HorizontalAlignment.Center,
                Height = 100,
                Width = 220,
                Style = (Style)FindResource("Pixel"),
                Background = Brushes.RosyBrown,
                Foreground = Brushes.MistyRose
            };
                
            btnPlayAgain.Click += BtnStart_Click;
            GridMain.Children.Add(lblGameOverShadow);
            GridMain.Children.Add(lblGameOver);
            GridMain.Children.Add(lblScore);
            GridMain.Children.Add(btnPlayAgain);
                
            _sfx.Play("swoosh");
        }
    }
}