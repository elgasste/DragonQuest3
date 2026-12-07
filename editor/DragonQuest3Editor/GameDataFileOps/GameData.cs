using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameDataFileOps
{
   [StructLayout(LayoutKind.Sequential, Pack = 1)]
   public struct GameData
   {
      public GameDataHeader Header;
      public GameDataTileTextureSet TileTextureSet;
      public GameDataActiveSpriteTextureSet ActiveSpriteTextureSet;
      public GameDataStartupInfo StartupInfo;
      public GameDataTileMap[] TileMaps;
   }
}
