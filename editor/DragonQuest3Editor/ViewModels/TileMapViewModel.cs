namespace DragonQuest3Editor.ViewModels
{
   public class TileMapViewModel : ViewModelBase
   {
      private uint _id;
      public uint Id
      {
         get => _id;
         set => SetProperty( ref _id, value );
      }

      private string _name = string.Empty;
      public string Name
      {
         get => _name;
         set => SetProperty( ref _name, value );
      }

      private uint _tilesX;
      public uint TilesX
      {
         get => _tilesX;
         set => SetProperty( ref _tilesX, value );
      }

      private uint _tilesY;
      public uint TilesY
      {
         get => _tilesY;
         set => SetProperty( ref _tilesY, value );
      }

      private uint _portalCount;
      public uint PortalCount
      {
         get => _portalCount;
         set => SetProperty( ref _portalCount, value );
      }

      private uint _npcCount;
      public uint NpcCount
      {
         get => _npcCount;
         set => SetProperty( ref _npcCount, value );
      }

      private uint _flags;
      public uint Flags
      {
         get => _flags;
         set => SetProperty( ref _flags, value );
      }
   }
}
