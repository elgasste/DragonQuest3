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

      private uint _speed;
      public uint Speed
      {
         get => _speed;
         set => SetProperty( ref _speed, value );
      }

      public TileViewModel( GameDataTile gameDataTile )
      {
         TextureIndex = gameDataTile.TextureIndex;
         IsPassable = gameDataTile.IsPassable;
         Speed = gameDataTile.Speed;
      }

      public GameDataTile GetGameDataTile()
      {
         return new GameDataTile
         {
            TextureIndex = TextureIndex,
            IsPassable = IsPassable,
            Speed = Speed
         };
      }
   }
}