using System;
using Microsoft.Xna.Framework;

namespace Pong;

public class Ball
{
    public Rectangle rect;
    Vector2 velocity;
    float speed = 400f;
    static Random rand = new Random();

    public Ball()
    {
        rect = new Rectangle(Globals.WIDTH / 2 - 10, Globals.HEIGHT / 2 - 10, 20, 20);
        Reset();
    }

    public void Update(GameTime gameTime)
    {
        rect.X += (int)(velocity.X * (float)gameTime.ElapsedGameTime.TotalSeconds);
        rect.Y += (int)(velocity.Y * (float)gameTime.ElapsedGameTime.TotalSeconds);

        // Colisão com as paredes superior e inferior
        if (rect.Y <= 0 || rect.Y >= Globals.HEIGHT - rect.Height)
        {
            velocity.Y = -velocity.Y;
        }
    }

    public void Reset()
    {
        rect.X = Globals.WIDTH / 2 - rect.Width / 2;
        rect.Y = Globals.HEIGHT / 2 - rect.Height / 2;

        // Direção aleatória inicial
        float angle = (float)(rand.NextDouble() * Math.PI / 2 - Math.PI / 4); // -45 a 45 graus
        float direction = rand.Next(0, 2) == 0 ? -1 : 1; // Esquerda ou direita

        velocity = new Vector2((float)Math.Cos(angle) * speed * direction, (float)Math.Sin(angle) * speed);
    }

    public void CheckPaddleCollision(Rectangle paddle)
    {
        // Verificar se a bola colidiu com o paddle
        if (rect.Intersects(paddle))
        {
            // Determinar de qual lado o paddle está
            bool isLeftPaddle = paddle.X < Globals.WIDTH / 2;

            // Ajustar a posição da bola para fora do paddle
            if (isLeftPaddle)
            {
                rect.X = paddle.X + paddle.Width + 1;
                velocity.X = Math.Abs(velocity.X); // Garantir que vai para a direita
            }
            else
            {
                rect.X = paddle.X - rect.Width - 1;
                velocity.X = -Math.Abs(velocity.X); // Garantir que vai para a esquerda
            }

            // Aumentar um pouco a velocidade a cada colisão
            velocity.X *= 1.05f;
        }
    }

    public void Draw()
    {
        Globals.spriteBatch.Draw(Globals.pixel, rect, Color.White);
    }

    public int CheckScore()
    {
        // Retorna 1 se o jogador direito marca (bola saiu pela esquerda)
        // Retorna 2 se o jogador esquerdo marca (bola saiu pela direita)
        // Retorna 0 se não marcou ponto

        if (rect.X < 0)
        {
            Reset();
            return 2; // Jogador direito marca
        }
        if (rect.X > Globals.WIDTH)
        {
            Reset();
            return 1; // Jogador esquerdo marca
        }
        return 0;
    }
}