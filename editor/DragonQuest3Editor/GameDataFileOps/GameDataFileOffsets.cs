using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameDataFileOps
{
   [StructLayout(LayoutKind.Sequential, Pack = 1)]
   public struct GameDataFileOffsets
   {
      public int TileTextureSet;
      public int ActiveSpriteTextureSet;
      public int StartupInfo;
      public int TileMaps;
   }
}
