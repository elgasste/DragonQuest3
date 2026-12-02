using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameDataFileOps
{
   [StructLayout(LayoutKind.Sequential, Pack = 1)]
   public struct GameDataTileMapHeader
   {
      public uint Id;
      public int Offset;
   }
}
