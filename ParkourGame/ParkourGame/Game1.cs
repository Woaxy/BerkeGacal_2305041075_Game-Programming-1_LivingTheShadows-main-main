using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace ParkourGame;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Character _character;
    private List<Platform> _platforms;
    private int _currentLevel;
    private Texture2D _characterTexture;
    private Texture2D _dag2Texture;
    private Texture2D _kutuTexture;
    private Texture2D _kaya3Texture;
    private Texture2D _kaya4Texture;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        _platforms = new List<Platform>();
        _currentLevel = 1;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // Character Texture'ı Yükle
        _characterTexture = Content.Load<Texture2D>("character");
        
        // Platform Texture'larını Yükle
        _dag2Texture = Content.Load<Texture2D>("dag2");
        _kutuTexture = Content.Load<Texture2D>("kutu");
        _kaya3Texture = Content.Load<Texture2D>("kaya3");
        _kaya4Texture = Content.Load<Texture2D>("kaya4");
        
        int screenWidth = GraphicsDevice.Viewport.Width;
        int screenHeight = GraphicsDevice.Viewport.Height;
        
        // Karakteri sol dağın üstünde başlat
        Vector2 characterStartPos = new Vector2(20, screenHeight - _dag2Texture.Height - _characterTexture.Height);
        _character = new Character(_characterTexture, screenWidth, screenHeight, characterStartPos);
        _character.SetStartPosition(characterStartPos);

        LoadLevel(_currentLevel);
    }

    private void LoadLevel(int level)
    {
        int screenWidth = GraphicsDevice.Viewport.Width;
        int screenHeight = GraphicsDevice.Viewport.Height;

        // Platformları temizle
        _platforms.Clear();

        // Sol başlangıç platformu (dag2) - her seviyede aynı
        _platforms.Add(new Mountain(_dag2Texture, new Vector2(-50, screenHeight - _dag2Texture.Height)));

        // Sağ hedef platformu (dag2) - her seviyede aynı
        _platforms.Add(new Mountain(_dag2Texture, new Vector2(screenWidth - _dag2Texture.Width + 100, screenHeight - _dag2Texture.Height)));

        // Kutu konumları - seviyeye göre değişir
        if (level == 1)
        {
            _platforms.Add(new Box(_kutuTexture, new Vector2(160, screenHeight - 280)));
            _platforms.Add(new Box(_kutuTexture, new Vector2(290, screenHeight - 240)));
            _platforms.Add(new Box(_kutuTexture, new Vector2(390, screenHeight - 350)));
            _platforms.Add(new Box(_kutuTexture, new Vector2(590, screenHeight - 280)));
        }
        else if (level == 2)
        {
            _platforms.Add(new Box(_kutuTexture, new Vector2(150, screenHeight - 320)));
            _platforms.Add(new Box(_kutuTexture, new Vector2(280, screenHeight - 260)));
            _platforms.Add(new Box(_kutuTexture, new Vector2(420, screenHeight - 310)));
            _platforms.Add(new Box(_kutuTexture, new Vector2(550, screenHeight - 240)));
        }
        else if (level == 3)
        {
            _platforms.Add(new Box(_kutuTexture, new Vector2(180, screenHeight - 250)));
            _platforms.Add(new Box(_kutuTexture, new Vector2(320, screenHeight - 300)));
            _platforms.Add(new Box(_kutuTexture, new Vector2(380, screenHeight - 280)));
            _platforms.Add(new Box(_kutuTexture, new Vector2(560, screenHeight - 320)));
        }
        else if (level == 4)
        {
            _platforms.Add(new Box(_kutuTexture, new Vector2(140, screenHeight - 290)));
            _platforms.Add(new Box(_kutuTexture, new Vector2(260, screenHeight - 220)));
            _platforms.Add(new Box(_kutuTexture, new Vector2(410, screenHeight - 330)));
            _platforms.Add(new Box(_kutuTexture, new Vector2(580, screenHeight - 270)));
        }
        else
        {
            // Varsayılan olarak level 1'i tekrarla
            _platforms.Add(new Box(_kutuTexture, new Vector2(160, screenHeight - 280)));
            _platforms.Add(new Box(_kutuTexture, new Vector2(290, screenHeight - 240)));
            _platforms.Add(new Box(_kutuTexture, new Vector2(390, screenHeight - 350)));
            _platforms.Add(new Box(_kutuTexture, new Vector2(590, screenHeight - 280)));
        }
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // 1. Önce karakteri hareket ettir (Gravity uygulanır, pozisyon değişir)
        _character.Update(gameTime);

        // 2. Sonra çarpışmaları kontrol et (Pozisyon hatalıysa düzeltilir ve Y hızı sıfırlanır)
        _character.UpdateCollisions(_platforms);

        int screenWidth = GraphicsDevice.Viewport.Width;
        int screenHeight = GraphicsDevice.Viewport.Height;

        // Karakterin sağdan ekranı çıkması durumunu kontrol et - yeni seviyeye geç
        if (_character.Position.X > screenWidth)
        {
            _currentLevel++;
            LoadLevel(_currentLevel);
            _character.Reset();
        }

        // Karakter ekranın altına düştüyse reset et
        if (_character.Position.Y > screenHeight - 100)
        {
            _character.Reset();
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Gray);

        _spriteBatch.Begin();
        
        // Platformları çiz
        foreach (var platform in _platforms)
        {
            platform.Draw(_spriteBatch);
        }
        
        // Character'ı çiz
        _character.Draw(_spriteBatch);
        
        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
