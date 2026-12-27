using DragonQuest3Editor.Enums;
using DragonQuest3Editor.GameDataFileOps;

namespace DragonQuest3Editor.ViewModels
{
   public class TileViewModel : ViewModelBase
   {
      private uint _textureIndex;
      public uint TextureIndex
      {
         get => _textureIndex;
         set => SetProperty( ref _textureIndex, value );
      }

      private int _isPassable;
      public int IsPassable
      {
         get => _isPassable;
         set => SetProperty( ref _isPassable, value );
      }

      private TileSpeed _speed;
      public TileSpeed Speed
      {
         get => _speed;
         set => SetProperty( ref _speed, value );
      }

      public TileViewModel( GameDataTile gameDataTile )
      {
         TextureIndex = gameDataTile.TextureIndex;
         IsPassable = gameDataTile.IsPassable;
         Speed = (TileSpeed)gameDataTile.Speed;
      }

      public GameDataTile GetGameDataTile()
      {
         return new GameDataTile
         {
            TextureIndex = TextureIndex,
            IsPassable = IsPassable,
            Speed = (uint)Speed
         };
      }
   }
}