using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Flappy
{
    public partial class MainWindow : Window
    {
        private readonly Movement movementSys;
        private readonly SoundFx sfx;
        private Weather weather = null!;
        private Image burd = null!;
        private Label lblScore = null!;
        private bool isGoing;
        private bool isRaining;
        private bool afterStart;
        private bool falling;
        private List<Pipe> pipes = [];
        private const int PipeNumber = 2;
        private int _score;

        // Fixed timestep accumulator (60 Hz logic step) AI
        private const double FixedStepSeconds = 1.0 / 60.0;
        private const double MaxFrameSeconds = 0.05;
        private TimeSpan? _lastRenderTime;
        private double _accumulator;

        public MainWindow()
        {
            InitializeComponent();
            movementSys = new Movement();
            sfx = new SoundFx();
            CompositionTarget.Rendering += OnRender!;
        }

        private void OnRender(object sender, EventArgs e)
        {
            if (e is not RenderingEventArgs args) return;

            if (_lastRenderTime is null)
            {
                _lastRenderTime = args.RenderingTime;
                return;
            }

            double frameTime = (args.RenderingTime - _lastRenderTime.Value).TotalSeconds;
            _lastRenderTime = args.RenderingTime;

            if (frameTime <= 0) return;
            if (frameTime > MaxFrameSeconds) frameTime = MaxFrameSeconds;

            _accumulator += frameTime;

            while (_accumulator >= FixedStepSeconds)
            {
                FixedUpdate();
                _accumulator -= FixedStepSeconds;
            }
        }
        
        private void FixedUpdate()
        {
            if (isGoing)
            {
                isRaining = weather.Dynamic(_score, FixedStepSeconds);
                isGoing = movementSys.BurdMovement(burd, isRaining, FixedStepSeconds);

                foreach (var pipe in pipes)
                {
                    movementSys.PipeMovement(pipe, pipes, FixedStepSeconds);
                    isGoing = isGoing && IsColliding(pipe);
                }
            }
            else if (falling)
            {
                falling = movementSys.FallFromGrace(burd, FixedStepSeconds);
            }
            else if (afterStart)
            {
                PlayAgainMenu();
            }
        }

        private void BtnStart_Click(object sender, RoutedEventArgs e)
        {
            GridMain.Children.Clear();
            pipes.Clear();
            _score = 0;
            _accumulator = 0;
            _lastRenderTime = null;

            var pixelStyle = (Style)FindResource("Pixel");
            var scene = WorldBuilder.Create(Width, PipeNumber, pixelStyle);

            pipes = scene.Pipes;
            burd = scene.Burd;
            lblScore = scene.ScoreLabel;
            weather = new Weather(scene.Canvas);

            GridMain.Children.Add(scene.Canvas);
            movementSys.BurdRotationInit(burd);

            afterStart = true;
            falling = true;
            isGoing = true;

            sfx.Play("swoosh");
        }
        
        private bool IsColliding(Pipe pipe) // collision detection
        {
            var burdRect = new Rect(Canvas.GetLeft(burd), Canvas.GetTop(burd), burd.Width - 10, burd.Height - 20);
            var pipeTopRect = new Rect(Canvas.GetLeft(pipe.Top), Canvas.GetTop(pipe.Top), pipe.Top.Width - 5, pipe.Top.Height - 15);
            var pipeBottomRect = new Rect(Canvas.GetLeft(pipe.Bottom), Canvas.GetTop(pipe.Bottom), pipe.Bottom.Width - 20, pipe.Bottom.Height);

            if (burdRect.IntersectsWith(pipeBottomRect) || burdRect.IntersectsWith(pipeTopRect))
            {
                sfx.Play("hit");
                Thread.Sleep(400);
                sfx.Play("fall");
                return false;
            }
            if (!pipe.HasScored && Canvas.GetLeft(pipe.Top) + pipe.Top.Width < Canvas.GetLeft(burd))
            {
                _score++;
                lblScore.Content = _score.ToString();
                pipe.HasScored = true;
                sfx.Play("point");
            }

            return true;
        }
        
        private void PlayAgainMenu()
        {
            GridMain.Children.Clear();
            falling = false;
            afterStart = false;
            weather.ClearFog();
            weather.ClearRain();
            movementSys.ResetMovement();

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
                Content = "Score: " + _score,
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
                
            sfx.Play("swoosh");
        }
    }
}