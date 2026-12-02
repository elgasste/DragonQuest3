using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameDataFileOps
{
   [StructLayout(LayoutKind.Sequential, Pack = 1)]
   public struct GameDataTileMapInfo
   {
      public uint Id;
      public uint TilesX;
      public uint TilesY;
      public uint PortalCount;
      public uint NpcCount;
      public uint Flags;
   }
}
