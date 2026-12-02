using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameDataFileOps
{
   [StructLayout(LayoutKind.Sequential, Pack = 1)]
   public struct GameDataActiveSpriteTextureSetHeader
   {
      public uint TextureCount;
      public uint FrameSize;
      public uint FrameCount;
   }
}
