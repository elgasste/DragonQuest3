using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameDataFileOps
{
   [StructLayout(LayoutKind.Sequential, Pack = 1)]
   public struct GameDataTileTextureSetHeader
   {
      public uint TextureCount;
      public uint TileSize;
   }
}
