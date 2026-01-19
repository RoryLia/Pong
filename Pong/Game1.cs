using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Pong;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    Paddle paddleLeft;
    Paddle paddleRight;
    Ball ball;

    int scoreLeft = 0;
    int scoreRight = 0;

    enum GameState { Menu, Playing }
    GameState currentState = GameState.Menu;
    int selectedOption = 0;
    KeyboardState previousKeyState;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        _graphics.PreferredBackBufferWidth = Globals.WIDTH;
        _graphics.PreferredBackBufferHeight = Globals.HEIGHT;
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        previousKeyState = Keyboard.GetState();
        base.Initialize();
    }

    protected override void LoadContent()
    {
        Globals.spriteBatch = new SpriteBatch(GraphicsDevice);

        Globals.pixel = new Texture2D(GraphicsDevice, 1, 1);
        Globals.pixel.SetData<Color>(new Color[] { Color.White });

        // Fonte não é necessária por enquanto
        Globals.debugFont = null;
    }

    protected override void Update(GameTime gameTime)
    {
        KeyboardState currentKeyState = Keyboard.GetState();

        if (currentKeyState.IsKeyDown(Keys.Escape))
            Exit();

        if (currentState == GameState.Menu)
        {
            UpdateMenu(currentKeyState);
        }
        else if (currentState == GameState.Playing)
        {
            paddleLeft.Update(gameTime, ball.rect);
            paddleRight.Update(gameTime, ball.rect);
            ball.Update(gameTime);

            // Verificar colisão da bola com os paddles
            ball.CheckPaddleCollision(paddleLeft.rect);
            ball.CheckPaddleCollision(paddleRight.rect);

            // Verificar pontuação
            int scoreEvent = ball.CheckScore();
            if (scoreEvent == 1)
                scoreLeft++;
            else if (scoreEvent == 2)
                scoreRight++;
        }

        previousKeyState = currentKeyState;
        base.Update(gameTime);
    }

    private void UpdateMenu(KeyboardState keyState)
    {
        // Navegar no menu com setas
        if (keyState.IsKeyDown(Keys.Up) && !previousKeyState.IsKeyDown(Keys.Up))
        {
            selectedOption = (selectedOption - 1 + 2) % 2;
        }
        if (keyState.IsKeyDown(Keys.Down) && !previousKeyState.IsKeyDown(Keys.Down))
        {
            selectedOption = (selectedOption + 1) % 2;
        }

        // Selecionar opção com Enter
        if (keyState.IsKeyDown(Keys.Enter) && !previousKeyState.IsKeyDown(Keys.Enter))
        {
            if (selectedOption == 0)
            {
                // vs CPU
                paddleLeft = new Paddle(false, false);
                paddleRight = new Paddle(true, true);
            }
            else
            {
                // vs Jogador
                paddleLeft = new Paddle(false, false);
                paddleRight = new Paddle(true, false);
            }
            ball = new Ball();
            currentState = GameState.Playing;
        }
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);
        Globals.spriteBatch.Begin();

        if (currentState == GameState.Menu)
        {
            DrawMenu();
        }
        else if (currentState == GameState.Playing)
        {
            paddleLeft.Draw();
            paddleRight.Draw();
            ball.Draw();

            // Desenhar placar
            DrawScore();
        }

        Globals.spriteBatch.End();

        base.Draw(gameTime);
    }

    private void DrawMenu()
    {
        int centerX = Globals.WIDTH / 2;
        int centerY = Globals.HEIGHT / 2;

        // Desenhar título "PONG"
        Rectangle titleRect = new Rectangle(centerX - 100, centerY - 120, 200, 40);
        Globals.spriteBatch.Draw(Globals.pixel, titleRect, new Color(50, 50, 50));
        DrawRectangleOutline(titleRect, Color.Cyan, 2);
        DrawText("PONG", centerX - 50, centerY - 110, Color.Cyan, 2);

        // Opção 1: vs CPU
        Rectangle option1Rect = new Rectangle(centerX - 100, centerY - 30, 200, 35);
        Color option1BgColor = selectedOption == 0 ? new Color(100, 100, 0) : new Color(30, 30, 30);
        Globals.spriteBatch.Draw(Globals.pixel, option1Rect, option1BgColor);
        DrawRectangleOutline(option1Rect, selectedOption == 0 ? Color.Yellow : Color.White, 2);
        DrawText("vs CPU", centerX - 35, centerY - 18, selectedOption == 0 ? Color.Yellow : Color.White, 1);

        // Opção 2: vs Jogador
        Rectangle option2Rect = new Rectangle(centerX - 100, centerY + 20, 200, 35);
        Color option2BgColor = selectedOption == 1 ? new Color(100, 100, 0) : new Color(30, 30, 30);
        Globals.spriteBatch.Draw(Globals.pixel, option2Rect, option2BgColor);
        DrawRectangleOutline(option2Rect, selectedOption == 1 ? Color.Yellow : Color.White, 2);
        DrawText("vs Jogador", centerX - 45, centerY + 28, selectedOption == 1 ? Color.Yellow : Color.White, 1);
    }

    private void DrawRectangleOutline(Rectangle rect, Color color, int thickness)
    {
        // Top
        Globals.spriteBatch.Draw(Globals.pixel, new Rectangle(rect.X, rect.Y, rect.Width, thickness), color);
        // Bottom
        Globals.spriteBatch.Draw(Globals.pixel, new Rectangle(rect.X, rect.Y + rect.Height - thickness, rect.Width, thickness), color);
        // Left
        Globals.spriteBatch.Draw(Globals.pixel, new Rectangle(rect.X, rect.Y, thickness, rect.Height), color);
        // Right
        Globals.spriteBatch.Draw(Globals.pixel, new Rectangle(rect.X + rect.Width - thickness, rect.Y, thickness, rect.Height), color);
    }

    private void DrawText(string text, int x, int y, Color color, int scale)
    {
        foreach (char c in text)
        {
            DrawChar(c, x, y, color, scale);
            x += 12 * scale;
        }
    }

    private void DrawChar(char c, int x, int y, Color color, int scale)
    {
        // Desenhar caracteres simples usando linhas
        int s = scale;

        switch (c)
        {
            case 'P':
                DrawLine(x, y, x, y + 10 * s, color, s); // vertical esquerda
                DrawLine(x, y, x + 8 * s, y, color, s); // topo
                DrawLine(x + 8 * s, y, x + 8 * s, y + 5 * s, color, s); // direita topo
                DrawLine(x + 8 * s, y + 5 * s, x, y + 5 * s, color, s); // meio
                break;
            case 'O':
                DrawRectOutline(x, y, 8 * s, 10 * s, color, s);
                break;
            case 'N':
                DrawLine(x, y + 10 * s, x, y, color, s); // esquerda
                DrawLine(x + 8 * s, y, x + 8 * s, y + 10 * s, color, s); // direita
                DrawLine(x, y, x + 8 * s, y + 10 * s, color, s); // diagonal
                break;
            case 'G':
                DrawRectOutline(x, y, 8 * s, 10 * s, color, s);
                DrawLine(x + 4 * s, y + 5 * s, x + 8 * s, y + 5 * s, color, s);
                break;
            case 'v':
            case 'V':
                DrawLine(x, y, x + 4 * s, y + 8 * s, color, s);
                DrawLine(x + 4 * s, y + 8 * s, x + 8 * s, y, color, s);
                break;
            case 's':
            case 'S':
                DrawLine(x + 8 * s, y, x, y, color, s);
                DrawLine(x, y, x + 4 * s, y + 5 * s, color, s);
                DrawLine(x + 4 * s, y + 5 * s, x + 8 * s, y + 10 * s, color, s);
                DrawLine(x + 8 * s, y + 10 * s, x, y + 10 * s, color, s);
                break;
            case 'C':
                DrawLine(x + 8 * s, y, x, y, color, s);
                DrawLine(x, y, x, y + 10 * s, color, s);
                DrawLine(x, y + 10 * s, x + 8 * s, y + 10 * s, color, s);
                break;
            case 'U':
                DrawLine(x, y, x, y + 8 * s, color, s);
                DrawLine(x + 8 * s, y, x + 8 * s, y + 8 * s, color, s);
                DrawLine(x, y + 8 * s, x + 8 * s, y + 8 * s, color, s);
                break;
            case 'J':
                DrawLine(x + 8 * s, y, x + 8 * s, y + 8 * s, color, s);
                DrawLine(x + 8 * s, y + 8 * s, x + 2 * s, y + 8 * s, color, s);
                DrawLine(x + 2 * s, y + 8 * s, x + 2 * s, y + 10 * s, color, s);
                break;
            case 'o':
                DrawRectOutline(x, y + 2 * s, 8 * s, 6 * s, color, s);
                break;
            case 'a':
                DrawLine(x + 8 * s, y, x + 8 * s, y + 8 * s, color, s);
                DrawLine(x + 8 * s, y + 3 * s, x + 2 * s, y + 3 * s, color, s);
                DrawLine(x + 2 * s, y + 3 * s, x + 2 * s, y + 8 * s, color, s);
                DrawLine(x + 2 * s, y + 8 * s, x + 8 * s, y + 8 * s, color, s);
                break;
            case 'd':
                DrawLine(x + 8 * s, y, x + 8 * s, y + 8 * s, color, s);
                DrawLine(x + 8 * s, y + 3 * s, x + 2 * s, y + 3 * s, color, s);
                DrawLine(x + 2 * s, y + 3 * s, x + 2 * s, y + 8 * s, color, s);
                DrawLine(x + 2 * s, y + 8 * s, x + 8 * s, y + 8 * s, color, s);
                break;
            case ' ':
                break;
            // Números
            case '0':
                DrawRectOutline(x, y, 8 * s, 10 * s, color, s);
                break;
            case '1':
                DrawLine(x + 4 * s, y, x + 4 * s, y + 10 * s, color, s);
                break;
            case '2':
                DrawLine(x, y, x + 8 * s, y, color, s);
                DrawLine(x + 8 * s, y, x + 8 * s, y + 5 * s, color, s);
                DrawLine(x, y + 5 * s, x + 8 * s, y + 5 * s, color, s);
                DrawLine(x, y + 5 * s, x, y + 10 * s, color, s);
                DrawLine(x, y + 10 * s, x + 8 * s, y + 10 * s, color, s);
                break;
            case '3':
                DrawLine(x, y, x + 8 * s, y, color, s);
                DrawLine(x + 8 * s, y, x + 8 * s, y + 10 * s, color, s);
                DrawLine(x + 8 * s, y + 10 * s, x, y + 10 * s, color, s);
                DrawLine(x, y + 5 * s, x + 8 * s, y + 5 * s, color, s);
                break;
            case '4':
                DrawLine(x, y, x, y + 5 * s, color, s);
                DrawLine(x, y + 5 * s, x + 8 * s, y + 5 * s, color, s);
                DrawLine(x + 8 * s, y, x + 8 * s, y + 10 * s, color, s);
                break;
            case '5':
                DrawLine(x + 8 * s, y, x, y, color, s);
                DrawLine(x, y, x, y + 5 * s, color, s);
                DrawLine(x, y + 5 * s, x + 8 * s, y + 5 * s, color, s);
                DrawLine(x + 8 * s, y + 5 * s, x + 8 * s, y + 10 * s, color, s);
                DrawLine(x + 8 * s, y + 10 * s, x, y + 10 * s, color, s);
                break;
            case '6':
                DrawLine(x + 8 * s, y, x, y, color, s);
                DrawLine(x, y, x, y + 10 * s, color, s);
                DrawLine(x, y + 10 * s, x + 8 * s, y + 10 * s, color, s);
                DrawLine(x + 8 * s, y + 10 * s, x + 8 * s, y + 5 * s, color, s);
                DrawLine(x + 8 * s, y + 5 * s, x, y + 5 * s, color, s);
                break;
            case '7':
                DrawLine(x, y, x + 8 * s, y, color, s);
                DrawLine(x + 8 * s, y, x + 8 * s, y + 10 * s, color, s);
                break;
            case '8':
                DrawRectOutline(x, y, 8 * s, 10 * s, color, s);
                DrawLine(x, y + 5 * s, x + 8 * s, y + 5 * s, color, s);
                break;
            case '9':
                DrawLine(x, y + 10 * s, x + 8 * s, y + 10 * s, color, s);
                DrawLine(x + 8 * s, y + 10 * s, x + 8 * s, y, color, s);
                DrawLine(x + 8 * s, y, x, y, color, s);
                DrawLine(x, y, x, y + 5 * s, color, s);
                DrawLine(x, y + 5 * s, x + 8 * s, y + 5 * s, color, s);
                break;
            default:
                DrawLine(x, y, x + 8 * s, y + 8 * s, color, s);
                DrawLine(x + 8 * s, y, x, y + 8 * s, color, s);
                break;
        }
    }

    private void DrawLine(int x1, int y1, int x2, int y2, Color color, int thickness)
    {
        float dx = x2 - x1;
        float dy = y2 - y1;
        float length = (float)System.Math.Sqrt(dx * dx + dy * dy);

        if (length == 0) return;

        float angle = (float)System.Math.Atan2(dy, dx);
        Globals.spriteBatch.Draw(Globals.pixel,
            new Rectangle(x1, y1, (int)length, thickness),
            null,
            color,
            angle,
            Vector2.Zero,
            SpriteEffects.None,
            0f);
    }

    private void DrawRectOutline(int x, int y, int width, int height, Color color, int thickness)
    {
        Globals.spriteBatch.Draw(Globals.pixel, new Rectangle(x, y, width, thickness), color);
        Globals.spriteBatch.Draw(Globals.pixel, new Rectangle(x, y + height - thickness, width, thickness), color);
        Globals.spriteBatch.Draw(Globals.pixel, new Rectangle(x, y, thickness, height), color);
        Globals.spriteBatch.Draw(Globals.pixel, new Rectangle(x + width - thickness, y, thickness, height), color);
    }

    private void DrawScore()
    {
        // Desenhar placar na parte superior
        int centerX = Globals.WIDTH / 2;
        int topY = 20;

        // Pontuação esquerda
        DrawText(scoreLeft.ToString(), centerX / 2 - 20, topY, Color.Cyan, 2);

        // Pontuação direita
        DrawText(scoreRight.ToString(), centerX + centerX / 2 - 20, topY, Color.Cyan, 2);

        // Linha do meio
        for (int i = 0; i < Globals.HEIGHT; i += 20)
        {
            Globals.spriteBatch.Draw(Globals.pixel, new Rectangle(centerX - 1, i, 2, 10), Color.Gray);
        }
    }
}
