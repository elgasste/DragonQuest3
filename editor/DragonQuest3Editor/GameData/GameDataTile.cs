using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameData
{
   [StructLayout(LayoutKind.Sequential, Pack = 1)]
   public struct GameDataTile
   {
      public uint TextureIndex;
      public int IsPassable;
      public uint Speed;
   }
}
