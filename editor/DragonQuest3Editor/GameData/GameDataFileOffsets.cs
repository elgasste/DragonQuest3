using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameData
{
   [StructLayout(LayoutKind.Sequential, Pack = 1)]
   public struct GameDataFileOffsets
   {
      public int TileTextureSet;
      public int ActiveSpriteTextureSet;
      public int TileMaps;
   }
}
