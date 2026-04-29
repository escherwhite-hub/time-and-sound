using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace time_and_sound
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        MouseState mouseState;

        Rectangle window;

        Texture2D bombTexture, pliersTexture;

        Rectangle bombRect, pliersRect;

        Rectangle resetRect;

        SpriteFont bombText;

        SoundEffect explosion;

        SoundEffectInstance explodeInstance;


        float seconds;

        bool exploded;
        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = false;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            window = new Rectangle(0,0,800,500);
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.ApplyChanges();

            bombRect = new Rectangle(50, 50, 700, 400);
            resetRect = new Rectangle(253,133, 10, 15);
            pliersRect = new Rectangle(0, 0, 100, 100);

            exploded = false;

            seconds = 0f;

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            bombTexture = Content.Load<Texture2D>("bomb");
            bombText = Content.Load<SpriteFont>("bombFont");
            explosion = Content.Load<SoundEffect>("explosion");
            pliersTexture = Content.Load<Texture2D>("pliers");
            explodeInstance = explosion.CreateInstance();

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            mouseState = Mouse.GetState();
            this.Window.Title = mouseState.Position.ToString();

            if (mouseState.LeftButton == ButtonState.Pressed && resetRect.Contains(mouseState.Position))
            {
                seconds = 0f;
            }

            // TODO: Add your update logic here

            if (!exploded)
            {
                seconds += (float)gameTime.ElapsedGameTime.TotalSeconds;
            }
            
            if (seconds > 10)
            {
                exploded = true;
                seconds = 0f;
                explodeInstance.Play();
            }
          
            if (exploded && explodeInstance.State == SoundState.Stopped)
                Exit();

            pliersRect.X = mouseState.Position.X;
            pliersRect.Y = mouseState.Position.Y;

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin();

            _spriteBatch.Draw(bombTexture, bombRect, Color.White);
            _spriteBatch.DrawString(bombText, seconds.ToString("00.0") , new Vector2(270,200), Color.Black);
            _spriteBatch.Draw(pliersTexture, pliersRect, Color.White);

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
