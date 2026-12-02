using System.Runtime.InteropServices;

namespace DragonQuest3Editor.GameData
{
   [StructLayout(LayoutKind.Sequential, Pack = 1)]
   public struct GameDataVersion
   {
      public byte Major;
      public byte Minor;
      public byte Maint;
   }
}
