using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Pong;

public class Paddle
{
    public Rectangle rect;
    float moveSpeed;
    float aiMoveSpeed = 350f; // Velocidade da IA (um pouco mais rápida)
    int padding = 10; // Espaço da parede

    bool isSecondPlayer;
    public bool isAI;

    public Paddle(bool isSecondPlayer, bool isAI)
    {
        this.isSecondPlayer = isSecondPlayer;
        this.isAI = isAI;
        moveSpeed = isAI ? aiMoveSpeed : 300f; // Velocidade diferente para IA
        rect = new Rectangle((this.isSecondPlayer ? Globals.WIDTH - 20 - padding : padding), 100, 20, 200);
    }

    public void Update(GameTime gameTime, Rectangle? ballRect = null)
    {
        if (isAI)
        {
            UpdateAI(gameTime, ballRect);
        }
        else
        {
            UpdatePlayer(gameTime);
        }
    }

    private void UpdatePlayer(GameTime gameTime)
    {
        KeyboardState kstate = Keyboard.GetState();
        if ((this.isSecondPlayer ? kstate.IsKeyDown(Keys.Up) : kstate.IsKeyDown(Keys.W)) && rect.Y > 0)
        {
            rect.Y -= (int)(moveSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds);
        }
        if ((this.isSecondPlayer ? kstate.IsKeyDown(Keys.Down) : kstate.IsKeyDown(Keys.S)) && rect.Y < Globals.HEIGHT - rect.Height)
        {
            rect.Y += (int)(moveSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds);
        }
    }

    private void UpdateAI(GameTime gameTime, Rectangle? ballRect)
    {
        if (ballRect == null)
            return;

        Rectangle ball = ballRect.Value;
        int ballCenter = ball.Y + ball.Height / 2;
        int paddleCenter = rect.Y + rect.Height / 2;

        // IA tenta manter o centro da raquete alinhado com a bola
        if (ballCenter < paddleCenter - 10 && rect.Y > 0)
        {
            rect.Y -= (int)(moveSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds);
        }
        else if (ballCenter > paddleCenter + 10 && rect.Y < Globals.HEIGHT - rect.Height)
        {
            rect.Y += (int)(moveSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds);
        }
    }

    public void Draw()
    {
        Globals.spriteBatch.Draw(Globals.pixel, rect, Color.White);
    }
}