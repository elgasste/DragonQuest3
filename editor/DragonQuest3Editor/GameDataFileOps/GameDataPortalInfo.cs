using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameDataFileOps
{
   [StructLayout(LayoutKind.Sequential, Pack = 1)]
   public struct GameDataPortalInfo
   {
      public uint SourceTileIndex;
      public uint DestinationTileMapId;
      public uint DestinationTileIndex;
      public uint DestinationDir;
   }
}
