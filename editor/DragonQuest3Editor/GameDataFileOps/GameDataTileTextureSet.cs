using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameDataFileOps
{
   [StructLayout(LayoutKind.Sequential, Pack = 1)]
   public struct GameDataTileTextureSet
   {
      public GameDataTileTextureSetHeader Header;
      public uint[] Pixels;
   }
}
