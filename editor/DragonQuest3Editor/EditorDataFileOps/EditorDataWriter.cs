using System;
using System.IO;
using System.Text.Json;
using System.Windows;

namespace DragonQuest3Editor.EditorDataFileOps
{
   public static class EditorDataWriter
   {
      private static readonly JsonSerializerOptions _serializerOptions = new()
      {
         WriteIndented = true
      };

      public static bool WriteToFile( ref EditorData editorData, string filePath )
      {
         try
         {
            string json = JsonSerializer.Serialize( editorData, _serializerOptions );
            File.WriteAllText( filePath, json );
            return true;
         }
         catch ( Exception e )
         {
            MessageBox.Show( $"Error saving editor data: {e.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error );
            return false;
         }
      }
   }
}