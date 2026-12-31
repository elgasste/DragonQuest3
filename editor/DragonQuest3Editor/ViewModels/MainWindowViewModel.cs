using DragonQuest3Editor.Commands;
using DragonQuest3Editor.EditorDataFileOps;
using DragonQuest3Editor.GameDataFileOps;
using DragonQuest3Editor.Graphics;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Input;

namespace DragonQuest3Editor.ViewModels
{
   public class MainWindowViewModel : ViewModelBase
   {
      private EditorData _editorData;
      private GameData _gameData;

      private readonly ActiveSpriteTextureSet _activeSpriteTextureSet;

      public TileTextureSet TileTextureSet { get; }

      public StartupInfoViewModel StartupInfoViewModel { get; }
      public WaterTilesViewModel WaterTilesViewModel { get; private set; }
      public ObservableCollection<TileTextureViewModel> TileTextureViewModels { get; } = [];
      public ObservableCollection<ActiveSpriteViewModel> ActiveSpriteViewModels { get; } = [];
      public ObservableCollection<TileMapViewModel> TileMapViewModels { get; } = [];

      private bool _isDirty;
      public bool IsDirty
      {
         get => _isDirty;
         private set => SetProperty( ref _isDirty, value, false );
      }

      private TileTextureViewModel? _selectedTileTexture;
      public TileTextureViewModel? SelectedTileTexture
      {
         get => _selectedTileTexture;
         set => SetProperty( ref _selectedTileTexture, value, false );
      }

      private ActiveSpriteViewModel? _selectedActiveSprite;
      public ActiveSpriteViewModel? SelectedActiveSprite
      {
         get => _selectedActiveSprite;
         set => SetProperty( ref _selectedActiveSprite, value, false );
      }

      private TileMapViewModel? _selectedTileMap;
      public TileMapViewModel? SelectedTileMap
      {
         get => _selectedTileMap;
         set => SetProperty( ref _selectedTileMap, value, false );
      }

      public MainWindowViewModel()
      {
         try
         {
            GameDataReader gameDataReader = new();
            _gameData = gameDataReader.ReadFromFile( Constants.GameDataFilePath );
         }
         catch ( Exception e )
         {
            var msg = $"Error loading game data: {e.Message}\n\nWould you like to continue with an empty game data file?";
            var result = MessageBox.Show( msg, "Error", MessageBoxButton.YesNo, MessageBoxImage.Error );

            if ( result == MessageBoxResult.No )
            {
               Application.Current.Shutdown();
            }
            else
            {
               _gameData = GameDataReader.GetDefaultGameData();
            }
         }

         try
         {
            if ( File.Exists( Constants.EditorDataFilePath ) )
            {
               EditorDataReader editorDataReader = new();
               _editorData = editorDataReader.ReadFromFile( Constants.EditorDataFilePath );
            }
            else
            {
               _editorData = EditorDataReader.GetDefaultEditorData();
            }
         }
         catch ( Exception e )
         {
            MessageBox.Show( $"Error loading editor data: {e.Message}\n\nContinuing with default editor data.", "Error", MessageBoxButton.OK, MessageBoxImage.Error );
            _editorData = EditorDataReader.GetDefaultEditorData();
         }

         TileTextureSet = new TileTextureSet( _gameData.TileTextureSet );
         _activeSpriteTextureSet = new ActiveSpriteTextureSet( _gameData.ActiveSpriteTextureSet );
         LoadTileMapViewModels();
         StartupInfoViewModel = new StartupInfoViewModel( _gameData.StartupInfo, TileMapViewModels );
         ValidateEditorDataWaterTiles();
         WaterTilesViewModel = new WaterTilesViewModel( _editorData.WaterTiles );
         LoadViewModels();

         AnyPropertyChanged += OnAnyPropertyChanged;
      }

      private void ValidateEditorDataWaterTiles()
      {
         var waterTiles = _editorData.WaterTiles;
         var maxIndex = (uint)TileTextureSet.TileBitmaps.Count - 1;

         void ValidateIndex( string propertyName, Func<uint> getter, Action<uint> setter )
         {
            var index = getter();

            if ( index > maxIndex )
            {
               MessageBox.Show( $"Editor data error: {propertyName} refers to a tile texture index ({index}) that doesn't exist. Resetting to zero.", "Error", MessageBoxButton.OK, MessageBoxImage.Error );
               setter( 0 );
            }
         }

         ValidateIndex( nameof( waterTiles.WaterTileTextureIndex ), () => waterTiles.WaterTileTextureIndex, v => waterTiles.WaterTileTextureIndex = v );
         ValidateIndex( nameof( waterTiles.LeftShoreTileTextureIndex ), () => waterTiles.LeftShoreTileTextureIndex, v => waterTiles.LeftShoreTileTextureIndex = v );
         ValidateIndex( nameof( waterTiles.TopShoreTileTextureIndex ), () => waterTiles.TopShoreTileTextureIndex, v => waterTiles.TopShoreTileTextureIndex = v );
         ValidateIndex( nameof( waterTiles.RightShoreTileTextureIndex ), () => waterTiles.RightShoreTileTextureIndex, v => waterTiles.RightShoreTileTextureIndex = v );
         ValidateIndex( nameof( waterTiles.BottomShoreTileTextureIndex ), () => waterTiles.BottomShoreTileTextureIndex, v => waterTiles.BottomShoreTileTextureIndex = v );
         ValidateIndex( nameof( waterTiles.LeftTopShoreTileTextureIndex ), () => waterTiles.LeftTopShoreTileTextureIndex, v => waterTiles.LeftTopShoreTileTextureIndex = v );
         ValidateIndex( nameof( waterTiles.TopRightShoreTileTextureIndex ), () => waterTiles.TopRightShoreTileTextureIndex, v => waterTiles.TopRightShoreTileTextureIndex = v );
         ValidateIndex( nameof( waterTiles.RightBottomShoreTileTextureIndex ), () => waterTiles.RightBottomShoreTileTextureIndex, v => waterTiles.RightBottomShoreTileTextureIndex = v );
         ValidateIndex( nameof( waterTiles.BottomLeftShoreTileTextureIndex ), () => waterTiles.BottomLeftShoreTileTextureIndex, v => waterTiles.BottomLeftShoreTileTextureIndex = v );
         ValidateIndex( nameof( waterTiles.LeftTopRightShoreTileTextureIndex ), () => waterTiles.LeftTopRightShoreTileTextureIndex, v => waterTiles.LeftTopRightShoreTileTextureIndex = v );
         ValidateIndex( nameof( waterTiles.TopRightBottomShoreTileTextureIndex ), () => waterTiles.TopRightBottomShoreTileTextureIndex, v => waterTiles.TopRightBottomShoreTileTextureIndex = v );
         ValidateIndex( nameof( waterTiles.RightBottomLeftShoreTileTextureIndex ), () => waterTiles.RightBottomLeftShoreTileTextureIndex, v => waterTiles.RightBottomLeftShoreTileTextureIndex = v );
         ValidateIndex( nameof( waterTiles.BottomLeftTopShoreTileTextureIndex ), () => waterTiles.BottomLeftTopShoreTileTextureIndex, v => waterTiles.BottomLeftTopShoreTileTextureIndex = v );
         ValidateIndex( nameof( waterTiles.LeftRightShoreTileTextureIndex ), () => waterTiles.LeftRightShoreTileTextureIndex, v => waterTiles.LeftRightShoreTileTextureIndex = v );
         ValidateIndex( nameof( waterTiles.TopBottomShoreTileTextureIndex ), () => waterTiles.TopBottomShoreTileTextureIndex, v => waterTiles.TopBottomShoreTileTextureIndex = v );
         ValidateIndex( nameof( waterTiles.AllSidesShoreTileTextureIndex ), () => waterTiles.AllSidesShoreTileTextureIndex, v => waterTiles.AllSidesShoreTileTextureIndex = v );
      }

      private void OnAnyPropertyChanged( object? sender, EventArgs e )
      {
         IsDirty = true;
      }

      private void LoadTileMapViewModels()
      {
         for ( int i = 0; i < _gameData.TileMaps.Length; i++ )
         {
            TileMapViewModels.Add( new TileMapViewModel( _gameData.TileMaps[i] ) );
         }
      }

      private void LoadViewModels()
      {
         for ( int i = 0; i < TileTextureSet.TileBitmaps.Count; i++ )
         {
            TileTextureViewModels.Add( new TileTextureViewModel( TileTextureSet, i ) );
         }

         for ( int i = 0; i < _activeSpriteTextureSet.SpriteTextures.Count; i++ )
         {
            ActiveSpriteViewModels.Add( new ActiveSpriteViewModel( _activeSpriteTextureSet, i ) );
         }

         SelectedTileTexture = TileTextureViewModels.FirstOrDefault();
         SelectedActiveSprite = ActiveSpriteViewModels.FirstOrDefault();
         SelectedTileMap = TileMapViewModels.FirstOrDefault();
      }

      public void SaveEditorData()
      {
         _editorData.WaterTiles = WaterTilesViewModel.GetEditorDataWaterTiles();

         if ( EditorDataWriter.WriteToFile( ref _editorData, Constants.EditorDataFilePath ) )
         {
            MessageBox.Show( "Editor data saved successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information );
            IsDirty = false;
         }
      }

      public void SaveGameData()
      {
         _gameData.StartupInfo = StartupInfoViewModel.GetGameDataStartupInfo();
         _gameData.TileTextureSet = TileTextureSet.GetGameDataTileTextureSet();
         _gameData.ActiveSpriteTextureSet = _activeSpriteTextureSet.GetGameDataActiveSpriteTextureSet();
         _gameData.TileMaps = [.. TileMapViewModels.Select( vm => vm.GetGameDataTileMap() )];

         if ( GameDataWriter.WriteToFile( ref _gameData, Constants.GameDataFilePath ) )
         {
            MessageBox.Show( "Game data saved successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information );
            IsDirty = false;
         }
      }

      private ICommand? _saveEditorDataCommand;
      public ICommand? SaveEditorDataCommand => _saveEditorDataCommand ??= new RelayCommand( SaveEditorData, () => true );

      private ICommand? _saveGameDataCommand;
      public ICommand? SaveGameDataCommand => _saveGameDataCommand ??= new RelayCommand( SaveGameData, () => true );
   }
}
