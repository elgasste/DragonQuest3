using DragonQuest3Editor.GameDataFileOps;

namespace DragonQuest3Editor.ViewModels
{
   public class NpcViewModel : ViewModelBase
   {
      private uint _tileIndex;
      public uint TileIndex
      {
         get => _tileIndex;
         set => SetProperty( ref _tileIndex, value );
      }

      private int _width;
      public int Width
      {
         get => _width;
         set => SetProperty( ref _width, value );
      }

      private int _height;
      public int Height
      {
         get => _height;
         set => SetProperty( ref _height, value );
      }

      private int _spriteOffsetX;
      public int SpriteOffsetX
      {
         get => _spriteOffsetX;
         set => SetProperty( ref _spriteOffsetX, value );
      }

      private int _spriteOffsetY;
      public int SpriteOffsetY
      {
         get => _spriteOffsetY;
         set => SetProperty( ref _spriteOffsetY, value );
      }

      private int _direction;
      public int Direction
      {
         get => _direction;
         set => SetProperty( ref _direction, value );
      }

      private uint _spriteTextureIndex;
      public uint SpriteTextureIndex
      {
         get => _spriteTextureIndex;
         set => SetProperty( ref _spriteTextureIndex, value );
      }

      private int _wanders;
      public int Wanders
      {
         get => _wanders;
         set => SetProperty( ref _wanders, value );
      }

      public NpcViewModel( GameDataNpcInfo gameDataNpcInfo )
      {
         TileIndex = gameDataNpcInfo.TileIndex;
         Width = gameDataNpcInfo.Width;
         Height = gameDataNpcInfo.Height;
         SpriteOffsetX = gameDataNpcInfo.SpriteOffsetX;
         SpriteOffsetY = gameDataNpcInfo.SpriteOffsetY;
         Direction = gameDataNpcInfo.Direction;
         SpriteTextureIndex = gameDataNpcInfo.SpriteTextureIndex;
         Wanders = gameDataNpcInfo.Wanders;
      }

      public GameDataNpcInfo GetGameDataNpcInfo()
      {
         return new GameDataNpcInfo
         {
            TileIndex = TileIndex,
            Width = Width,
            Height = Height,
            SpriteOffsetX = SpriteOffsetX,
            SpriteOffsetY = SpriteOffsetY,
            Direction = Direction,
            SpriteTextureIndex = SpriteTextureIndex,
            Wanders = Wanders
         };
      }
   }
}
