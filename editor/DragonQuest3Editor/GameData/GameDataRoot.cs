using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameData
{
   [StructLayout(LayoutKind.Sequential, Pack = 1)]
   public struct GameDataRoot
   {
      public GameDataHeader Header;
      public GameDataTileTextureSet TileTextureSet;
      public GameDataActiveSpriteTextureSet ActiveSpriteTextureSet;
      public GameDataTileMapHeaderSet TileMapHeaderSet;
   }
}
