using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Flappy
{
    internal class Movement
    {
        Random rand = new();
        private SoundFx sfx = new();
        private bool canJump = true;
        private int flapStrength = 500;
        private double gravity = 1500;
        private double flapCooldown;
        private double velocity;
        private double pipeSpeed = 1.5;
        private DateTime lastFrame = DateTime.Now;
        private RotateTransform rotation = new(); 

        
        // BURD MOVEMENT
        internal bool BurdMovement(Image burd, bool isRaining) // Burd movement
        {
            var currentFrame = DateTime.Now;
            var deltaTime = (currentFrame - lastFrame).TotalSeconds;
            lastFrame = currentFrame;
            var currentPos = Canvas.GetTop(burd);
            
            deltaTime = Math.Min(deltaTime, 0.05);

            if (Keyboard.IsKeyDown(Key.Space) && canJump) // flap
            {
                velocity = isRaining ? -flapStrength + 120 : -flapStrength;
                canJump = false;
                flapCooldown = 0;
                sfx.Play("flap");
            }
            
            if (!Keyboard.IsKeyDown(Key.Space) || ++flapCooldown > 30)
            {
                canJump = true;
            }
            
            // Apply forces
            velocity += gravity * deltaTime;
            currentPos += velocity * deltaTime;

            if (currentPos < 0)
            {
                currentPos = 0;
            }

            Canvas.SetTop(burd, currentPos);
            UpdateBurdRotation();
            
            return currentPos < 800;
        }
        
        // ROTATION
        internal void BurdRotationInit(Image burd)
        {
            burd.RenderTransformOrigin = new Point(0.5, 0.5);
            burd.RenderTransform = rotation;
        }
        
        private void UpdateBurdRotation()
        {
            var targetAngle = velocity * 0.1;
            targetAngle = Math.Clamp(targetAngle, -30, 90); // limit
            rotation.Angle += (targetAngle - rotation.Angle) * 0.1;
        }

        
        // PIPE MOVEMENT
        internal void PipeMovement(Pipe pipe, List<Pipe> pipes)
        {
            Canvas.SetLeft(pipe.Top, Canvas.GetLeft(pipe.Top) - pipeSpeed);
            Canvas.SetLeft(pipe.Bottom, Canvas.GetLeft(pipe.Bottom) - pipeSpeed);

            // If pipe goes out of screen
            if (Canvas.GetLeft(pipe.Top) < -pipe.Top.Width)
            {
                // Find the pipe furthest to the right
                var furthestRight = double.MaxValue;
                
                foreach (var otherPipe in pipes)
                {
                    if (otherPipe != pipe)
                    {
                        var otherRight = Canvas.GetLeft(otherPipe.Top);

                        if (otherRight < furthestRight)
                            furthestRight = otherRight;
                    }
                }
                
                // Pos the pipe behind the other pipe
                Canvas.SetLeft(pipe.Top, furthestRight + 350);
                Canvas.SetLeft(pipe.Bottom, furthestRight + 350);

                // random vertical offset
                var randomY = rand.Next(-180, 180);

                Canvas.SetTop(pipe.Top, -190 + randomY);
                Canvas.SetTop(pipe.Bottom, 490 + randomY);
                
                pipe.HasScored = false;
            }
        }

        internal void ResetMovement() // Reset variables
        {
            canJump = true;
            velocity = 0;
            pipeSpeed = 1.5;
        }

        internal bool FallFromGrace(Image burd) // bird falling animation
        {
            var currentPos = Canvas.GetTop(burd);
            var newPos = currentPos + 5;
            Canvas.SetTop(burd, newPos);
  
            return currentPos < 800;
        }
    }
}
