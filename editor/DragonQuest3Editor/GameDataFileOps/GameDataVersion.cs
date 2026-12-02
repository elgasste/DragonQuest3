using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameDataFileOps
{
   [StructLayout(LayoutKind.Sequential, Pack = 1)]
   public struct GameDataVersion
   {
      public byte Major;
      public byte Minor;
      public byte Maint;
   }
}
