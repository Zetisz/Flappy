using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Flappy
{
    internal class Movement
    {
        private readonly Random rand = new();
        private readonly SoundFx sfx = new();
        private readonly RotateTransform rotation = new();

        private bool canJump = true;
        private const double FlapStrength = 500;
        private const double Gravity = 1500;
        private double flapCooldownTimer;
        private const double FlapCooldownSeconds = 0.15;

        private double velocity;
        // ~90 px/sec (matches ~1.5 px per 60 Hz frame)
        private double pipeSpeedPxPerSec = 200.0;
        private double fallSpeedPxPerSec = 550.0;

        internal bool BurdMovement(Image burd, bool isRaining, double dt)
        {
            var currentPos = Canvas.GetTop(burd);

            if (!canJump)
            {
                flapCooldownTimer += dt;
            }

            if (Keyboard.IsKeyDown(Key.Space) && canJump)
            {
                velocity = isRaining ? -FlapStrength + 120 : -FlapStrength;
                canJump = false;
                flapCooldownTimer = 0;
                sfx.Play("flap");
            }

            if (!Keyboard.IsKeyDown(Key.Space) && flapCooldownTimer >= FlapCooldownSeconds)
            {
                canJump = true;
            }

            // Apply forces
            velocity += Gravity * dt;
            currentPos += velocity * dt;

            if (currentPos < 0)
            {
                currentPos = 0;
                if (velocity < 0) velocity = 0;
            }

            Canvas.SetTop(burd, currentPos);
            UpdateBurdRotation(dt);

            return currentPos < 800;
        }

        internal void BurdRotationInit(Image burd)
        {
            burd.RenderTransformOrigin = new Point(0.5, 0.5);
            burd.RenderTransform = rotation;
            rotation.Angle = 0;
        }

        private void UpdateBurdRotation(double dt)
        {
            var targetAngle = Math.Clamp(velocity * 0.1, -30, 90);
            // Time-independent smoothing (~12/sec feels snappy like ~0.1 per 60 Hz step)
            var blend = 1.0 - Math.Exp(-12.0 * dt);
            rotation.Angle += (targetAngle - rotation.Angle) * blend;
        }

        internal void PipeMovement(Pipe pipe, List<Pipe> pipes, double dt)
        {
            var moveX = pipeSpeedPxPerSec * dt;
            var currentX = Canvas.GetLeft(pipe.Top) - moveX;

            Canvas.SetLeft(pipe.Top, currentX);
            Canvas.SetLeft(pipe.Bottom, currentX);

            // If pipe goes off the left edge of the screen
            if (currentX < -pipe.Top.Width)
            {
                // Find the pipe furthest to the RIGHT (largest X)
                var furthestRight = double.MinValue;

                foreach (var otherPipe in pipes)
                {
                    if (otherPipe != pipe)
                    {
                        double otherX = Canvas.GetLeft(otherPipe.Top);
                        if (otherX > furthestRight)
                        {
                            furthestRight = otherX;
                        }
                    }
                }

                if (furthestRight == double.MinValue)
                {
                    furthestRight = currentX;
                }

                double newX = furthestRight + 350;
                Canvas.SetLeft(pipe.Top, newX);
                Canvas.SetLeft(pipe.Bottom, newX);

                int randomY = rand.Next(-180, 180);
                Canvas.SetTop(pipe.Top, -190 + randomY);
                Canvas.SetTop(pipe.Bottom, 490 + randomY);

                pipe.HasScored = false;
            }
        }

        internal void ResetMovement()
        {
            canJump = true;
            flapCooldownTimer = 0;
            velocity = 0;
            pipeSpeedPxPerSec = 200.0;
            rotation.Angle = 0;
        }

        internal bool FallFromGrace(Image burd, double dt)
        {
            var currentPos = Canvas.GetTop(burd);

            var newPos = currentPos + fallSpeedPxPerSec * dt;
            Canvas.SetTop(burd, newPos);

            return newPos < 800;
        }
    }
}