using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameDataFileOps
{
   [StructLayout(LayoutKind.Sequential, Pack = 1)]
   public struct GameDataStartupInfo
   {
      public uint PlayerCount;
      public int PlayerSpriteSizeX;
      public int PlayerSpriteSizeY;
      public int PlayerSpriteOffsetX;
      public int PlayerSpriteOffsetY;

      public uint StartTileMapId;
      public uint StartTileMapTileIndex;
      public int StartPlayerDirection;
      public int IsAM;
      public float DaylightFactor;
   }
}
