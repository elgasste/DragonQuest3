using DragonQuest3Editor.Commands;
using DragonQuest3Editor.GameDataFileOps;
using DragonQuest3Editor.Graphics;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace DragonQuest3Editor.ViewModels
{
   public class MainWindowViewModel : ViewModelBase
   {
      private GameData _gameData;

      private readonly ActiveSpriteTextureSet _activeSpriteTextureSet;

      public TileTextureSet TileTextureSet { get; }

      public StartupInfoViewModel StartupInfoViewModel { get; }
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

         TileTextureSet = new TileTextureSet( _gameData.TileTextureSet );
         _activeSpriteTextureSet = new ActiveSpriteTextureSet( _gameData.ActiveSpriteTextureSet );
         LoadTileMapViewModels();
         StartupInfoViewModel = new StartupInfoViewModel( _gameData.StartupInfo, TileMapViewModels );
         LoadViewModels();

         AnyPropertyChanged += OnAnyPropertyChanged;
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
         // TODO: write out the contents of WaterTilesViewModel to JSON, and also mark the
         // editor data as dirty when it changes.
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
