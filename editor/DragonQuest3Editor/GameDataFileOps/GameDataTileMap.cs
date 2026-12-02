using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameDataFileOps
{
   [StructLayout(LayoutKind.Sequential, Pack = 1)]
   public struct GameDataTileMap
   {
      public GameDataTileMapHeader Header;
      public GameDataTileMapInfo Info;
      public GameDataTile[] Tiles;
      public GameDataPortalInfo[] Portals;
      public GameDataNpcInfo[] Npcs;
   }
}
