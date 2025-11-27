
using Stride.CommunityToolkit.Bepu;
using Stride.CommunityToolkit.Engine;
using Stride.CommunityToolkit.Rendering.ProceduralModels;
using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Games;
using Stride.Graphics;
using Stride.Rendering;
using Stride.Rendering.Sprites;


const string bgFilePath= @"Assets\PNG\environment\layers\back.png";





using var game = new Game();

game.Run(start: Start, update: Update);

void Start(Scene scene)
{

    game.Window.AllowUserResizing = true;
    game.Window.Title = "SunnyLandGame";

    game.SetupBase2D(clearColor: new Color(0.2f, 0.2f, 0.2f, 1f));
    game.Add2DCameraController(); 
    game.AddProfiler();           


    var bgTexture = Texture.New(game.GraphicsDevice, Image.Load(File.ReadAllBytes(bgFilePath)));
    var sprite = new Sprite(bgTexture);

    var bgEntity = new Entity("Background");
    SpriteComponent spriteComponent = new SpriteComponent();
    SpriteFromSheet spriteFromSheet = new SpriteFromSheet() 
    { 
        Sheet=new SpriteSheet { }
    };
    spriteComponent.SpriteProvider = spriteFromSheet;
    spriteFromSheet.Sheet.Sprites.Add(sprite);
    bgEntity.Add(spriteComponent);

    scene.Entities.Add(bgEntity);

}

void Update(Scene scene, GameTime gameTime)
{


}
