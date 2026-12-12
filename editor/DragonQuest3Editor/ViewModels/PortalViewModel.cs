using DragonQuest3Editor.GameDataFileOps;

namespace DragonQuest3Editor.ViewModels
{
   public class PortalViewModel : ViewModelBase
   {
      private uint _sourceTileIndex;
      public uint SourceTileIndex
      {
         get => _sourceTileIndex;
         set => SetProperty( ref _sourceTileIndex, value );
      }

      private uint _destinationTileMapId;
      public uint DestinationTileMapId
      {
         get => _destinationTileMapId;
         set => SetProperty( ref _destinationTileMapId, value );
      }

      private uint _destinationTileIndex;
      public uint DestinationTileIndex
      {
         get => _destinationTileIndex;
         set => SetProperty( ref _destinationTileIndex, value );
      }

      private uint _destinationDir;
      public uint DestinationDir
      {
         get => _destinationDir;
         set => SetProperty( ref _destinationDir, value );
      }

      public PortalViewModel( GameDataPortalInfo gameDataPortalInfo )
      {
         SourceTileIndex = gameDataPortalInfo.SourceTileIndex;
         DestinationTileMapId = gameDataPortalInfo.DestinationTileMapId;
         DestinationTileIndex = gameDataPortalInfo.DestinationTileIndex;
         DestinationDir = gameDataPortalInfo.DestinationDir;
      }

      public GameDataPortalInfo GetGameDataPortalInfo()
      {
         return new GameDataPortalInfo
         {
            SourceTileIndex = SourceTileIndex,
            DestinationTileMapId = DestinationTileMapId,
            DestinationTileIndex = DestinationTileIndex,
            DestinationDir = DestinationDir
         };
      }
   }
}
