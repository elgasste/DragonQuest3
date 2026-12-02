using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameDataFileOps
{
   [StructLayout(LayoutKind.Sequential, Pack = 1)]
   public struct GameDataTile
   {
      public uint TextureIndex;
      public int IsPassable;
      public uint Speed;
   }
}
