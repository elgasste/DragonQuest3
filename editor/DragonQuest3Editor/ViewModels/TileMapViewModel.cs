using DragonQuest3Editor.GameDataFileOps;
using System.Collections.ObjectModel;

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

      public ObservableCollection<TileViewModel> Tiles { get; } = [];

      public ObservableCollection<PortalViewModel> Portals { get; } = [];

      public ObservableCollection<NpcViewModel> Npcs { get; } = [];

      public TileMapViewModel( GameDataTileMap gameDataTileMap )
      {
         Id = gameDataTileMap.Info.Id;
         Name = gameDataTileMap.Info.Name ?? string.Empty;
         TilesX = gameDataTileMap.Info.TilesX;
         TilesY = gameDataTileMap.Info.TilesY;
         PortalCount = gameDataTileMap.Info.PortalCount;
         NpcCount = gameDataTileMap.Info.NpcCount;
         Flags = gameDataTileMap.Info.Flags;

         Tiles.Clear();
         for ( int i = 0; i < gameDataTileMap.Tiles.Length; i++ )
         {
            Tiles.Add( new TileViewModel( gameDataTileMap.Tiles[i] ) );
         }

         Portals.Clear();
         for ( int i = 0; i < gameDataTileMap.Portals.Length; i++ )
         {
            Portals.Add( new PortalViewModel( gameDataTileMap.Portals[i] ) );
         }

         Npcs.Clear();
         for ( int i = 0; i < gameDataTileMap.Npcs.Length; i++ )
         {
            Npcs.Add( new NpcViewModel( gameDataTileMap.Npcs[i] ) );
         }
      }

      public GameDataTileMap GetGameDataTileMap()
      {
         GameDataTileMap gameDataTileMap = new();

         gameDataTileMap.Info.Id = Id;
         gameDataTileMap.Info.Name = Name;
         gameDataTileMap.Info.TilesX = TilesX;
         gameDataTileMap.Info.TilesY = TilesY;
         gameDataTileMap.Info.PortalCount = PortalCount;
         gameDataTileMap.Info.NpcCount = NpcCount;
         gameDataTileMap.Info.Flags = Flags;

         gameDataTileMap.Tiles = new GameDataTile[Tiles.Count];
         for ( int i = 0; i < Tiles.Count; i++ )
         {
            gameDataTileMap.Tiles[i] = Tiles[i].GetGameDataTile();
         }

         gameDataTileMap.Portals = new GameDataPortalInfo[Portals.Count];
         for ( int i = 0; i < Portals.Count; i++ )
         {
            gameDataTileMap.Portals[i] = Portals[i].GetGameDataPortalInfo();
         }

         gameDataTileMap.Npcs = new GameDataNpcInfo[Npcs.Count];
         for ( int i = 0; i < Npcs.Count; i++ )
         {
            gameDataTileMap.Npcs[i] = Npcs[i].GetGameDataNpcInfo();
         }

         return gameDataTileMap;
      }
   }
}
