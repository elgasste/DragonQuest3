using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameData
{
   [StructLayout(LayoutKind.Sequential, Pack = 1)]
   public struct GameDataTileTextureSetHeader
   {
      public uint TextureCount;
      public uint TileSize;
   }
}
