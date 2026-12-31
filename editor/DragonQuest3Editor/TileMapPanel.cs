using DragonQuest3Editor.Enums;
using DragonQuest3Editor.Graphics;
using DragonQuest3Editor.ViewModels;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;

namespace DragonQuest3Editor
{
   public class TileMapPanel : FrameworkElement
   {
      private const int _tileSize = (int)Constants.TileSize;

      private static readonly TimeSpan _zoomAnimationDuration = TimeSpan.FromMilliseconds( 500 );
      private static readonly EasingFunctionBase _zoomAnimationEase = new CircleEase
      {
         EasingMode = EasingMode.EaseOut
      };

      private readonly SolidColorBrush _background = new SolidColorBrush( Color.FromRgb( 64, 64, 64 ) );
      private readonly SolidColorBrush _highlight = new SolidColorBrush( Color.FromArgb( 128, 255, 0, 0 ) );

      private bool _isLeftButtonDown;
      private bool _isRightButtonDown;
      private Point _dragAnchorPoint;
      private Vector _dragStartOffset;

      private WriteableBitmap? _overlayBitmap;

      private bool _isAnimatingZooming;

      private int _cellX;
      private int _cellY;

      private TileMapInputMode _inputMode;

      private static readonly DependencyProperty ZoomProperty = DependencyProperty.Register(
         nameof( Zoom ),
         typeof( double ),
         typeof( TileMapPanel ),
         new FrameworkPropertyMetadata( 1.0, FrameworkPropertyMetadataOptions.AffectsRender ) );

      private double Zoom
      {
         get => (double)GetValue( ZoomProperty );
         set => SetValue( ZoomProperty, value );
      }

      private static readonly DependencyProperty TileHighlightProperty = DependencyProperty.Register(
         nameof( TileHighlight ),
         typeof( Rect ),
         typeof( TileMapPanel ),
         new FrameworkPropertyMetadata( Rect.Empty, FrameworkPropertyMetadataOptions.AffectsRender ) );

      public Rect TileHighlight
      {
         get => (Rect)GetValue( TileHighlightProperty );
         set => SetValue( TileHighlightProperty, value );
      }

      private static readonly DependencyProperty OffsetProperty = DependencyProperty.Register(
         nameof( Offset ),
         typeof( Vector ),
         typeof( TileMapPanel ),
         new FrameworkPropertyMetadata( new Vector( 0, 0 ), FrameworkPropertyMetadataOptions.AffectsRender ) );

      public Vector Offset
      {
         get => (Vector)GetValue( OffsetProperty );
         set => SetValue( OffsetProperty, value );
      }

      public static readonly DependencyProperty TileMapProperty = DependencyProperty.Register(
         nameof( TileMap ),
         typeof( Collection<TileViewModel> ),
         typeof( TileMapPanel ),
         new PropertyMetadata( OnTileMapChanged ) );

      private static void OnTileMapChanged( DependencyObject obj, DependencyPropertyChangedEventArgs e )
      {
         if ( obj is not TileMapPanel sender || e.NewValue is not Collection<TileViewModel> tileMap )
         {
            return;
         }

         sender.PrepareOverlayBitmap();
      }

      public Collection<TileViewModel> TileMap
      {
         get => (Collection<TileViewModel>)GetValue( TileMapProperty );
         set => SetValue( TileMapProperty, value );
      }

      public static readonly DependencyProperty TilesPerRowProperty = DependencyProperty.Register(
         nameof( TilesPerRow ),
         typeof( uint ),
         typeof( TileMapPanel ),
         new PropertyMetadata( (uint)0, OnTilesPerRowChanged ) );

      private static void OnTilesPerRowChanged( DependencyObject obj, DependencyPropertyChangedEventArgs e )
      {
         if ( obj is not TileMapPanel sender || sender.TileMap is null )
         {
            return;
         }

         sender.PrepareOverlayBitmap();
      }

      public uint TilesPerRow
      {
         get => (uint)GetValue( TilesPerRowProperty );
         set => SetValue( TilesPerRowProperty, value );
      }

      public static readonly DependencyProperty SelectedTextureIndexProperty = DependencyProperty.Register(
         nameof( SelectedTextureIndex ),
         typeof( int ),
         typeof( TileMapPanel ) );

      public int SelectedTextureIndex
      {
         get => (int)GetValue( SelectedTextureIndexProperty );
         set => SetValue( SelectedTextureIndexProperty, value );
      }

      public static readonly DependencyProperty TileTextureProviderProperty = DependencyProperty.Register(
         nameof( TileTextureProvider ),
         typeof( ITileTextureProvider ),
         typeof( TileMapPanel ),
         new PropertyMetadata( OnTileTextureProviderChanged ) );

      private static void OnTileTextureProviderChanged( DependencyObject obj, DependencyPropertyChangedEventArgs e )
      {
         if ( obj is not TileMapPanel sender || sender.TileMap is null )
         {
            return;
         }

         sender.PrepareOverlayBitmap();
      }

      public ITileTextureProvider? TileTextureProvider
      {
         get => (ITileTextureProvider?)GetValue( TileTextureProviderProperty );
         set => SetValue( TileTextureProviderProperty, value );
      }

      public TileMapPanel()
      {
         ClipToBounds = true;
         Focusable = true;
      }

      /// <summary>
      /// Gets the "current" size of the tiles in the UI. This accounts for the various UI states,
      /// such as pan and zoom.
      /// </summary>
      /// <returns>A size instances that describes the pixel size of the tiles in the UI.</returns>
      private Size GetCurrentTileSize()
      {
         return new Size( _tileSize * Zoom, _tileSize * Zoom );
      }

      private void PrepareOverlayBitmap()
      {
         if ( TileTextureProvider is null || TilesPerRow == 0 )
         {
            return;
         }

         int tilesPerRow = (int)TilesPerRow;
         int rowCount = (int)Math.Ceiling( TileMap.Count / (double)tilesPerRow );

         int width = tilesPerRow * _tileSize;
         int height = rowCount * _tileSize;

         _overlayBitmap = new WriteableBitmap( width, height, 96, 96, PixelFormats.Bgra32, null );

         for ( int i = 0; i < TileMap.Count; i++ )
         {
            int cellX = i % tilesPerRow;
            int cellY = i / tilesPerRow;

            int destX = cellX * _tileSize;
            int destY = cellY * _tileSize;

            int textureIndex = (int)TileMap[i].TextureIndex;
            var tile = TileTextureProvider.GetTileBitmapAtIndex( textureIndex );

            int stride = _tileSize * 4;
            var tilePixels = new byte[stride * _tileSize];
            tile.CopyPixels( tilePixels, stride, 0 );

            _overlayBitmap.WritePixels( new Int32Rect( destX, destY, _tileSize, _tileSize ), tilePixels, stride, 0 );
         }

         InvalidateVisual();
      }

      private void SetZoomLevel( double zoomFactorDelta, Point mousePos )
      {
         if ( _isAnimatingZooming )
         {
            return;
         }

         _isAnimatingZooming = true;

         double oldZoom = Zoom;
         double newZoom = Math.Clamp( oldZoom + zoomFactorDelta, 0.2, 5 );

         // Keep the point under the mouse fixed on screen as we zoom:
         // local = screen/zoom - offset, so solve for the offset that keeps
         // local constant between the old and new zoom levels.
         Vector newOffset = Offset + (Vector)mousePos * ( 1.0 / newZoom - 1.0 / oldZoom );

         var zoomLevelAnimation = new DoubleAnimation( newZoom, _zoomAnimationDuration )
         {
            EasingFunction = _zoomAnimationEase
         };

         var offsetAnimation = new VectorAnimation( newOffset, _zoomAnimationDuration )
         {
            EasingFunction = _zoomAnimationEase
         };

         zoomLevelAnimation.Completed += OnAnimationComplete;
         BeginAnimation( ZoomProperty, zoomLevelAnimation );
         BeginAnimation( OffsetProperty, offsetAnimation );

         void OnAnimationComplete( object? sender, EventArgs e )
         {
            _isAnimatingZooming = false;

            // Detach the animations so the properties revert to being driven by
            // plain SetValue calls (e.g. from panning) instead of being
            // permanently held by the completed animation clocks.
            BeginAnimation( ZoomProperty, null );
            BeginAnimation( OffsetProperty, null );
            Zoom = newZoom;
            Offset = newOffset;
         }
      }

      private void ChangeTile()
      {
         if ( _overlayBitmap is null || TileTextureProvider is null || TilesPerRow == 0 )
         {
            return;
         }

         int offset = _cellY * (int)TilesPerRow + _cellX;

         if ( offset < 0 || offset >= TileMap.Count )
         {
            return;
         }

         var tileViewModel = TileMap[offset];

         if ( tileViewModel.TextureIndex == SelectedTextureIndex )
         {
            // No need to redraw the tile if it's the same
            return;
         }

         tileViewModel.TextureIndex = (uint)SelectedTextureIndex;
         var tile = TileTextureProvider.GetTileBitmapAtIndex( SelectedTextureIndex );
         int destX = _cellX * 16;
         int destY = _cellY * 16;

         int stride = _tileSize * 4;
         var tilePixels = new byte[stride * _tileSize];
         tile.CopyPixels( tilePixels, stride, 0 );
         _overlayBitmap.WritePixels( new Int32Rect( destX, destY, _tileSize, _tileSize ), tilePixels, stride, 0 );
         InvalidateVisual();
      }

      protected override void OnPreviewKeyDown( KeyEventArgs e )
      {
      }

      protected override void OnPreviewKeyUp( KeyEventArgs e )
      {
         base.OnPreviewKeyUp( e );
      }

      protected override void OnMouseWheel( MouseWheelEventArgs e )
      {
         base.OnMouseWheel( e );

         if ( Keyboard.Modifiers.HasFlag( ModifierKeys.Control ) )
         {
            double delta = e.Delta > 0 ? 1 : -1;
            SetZoomLevel( delta, e.GetPosition( this ) );
         }
      }

      protected override void OnMouseEnter( MouseEventArgs e )
      {
         base.OnMouseEnter( e );

         // Mousing over the control steals focus so the keyboard events will work
         Focus();
      }

      protected override void OnMouseLeftButtonDown( MouseButtonEventArgs e )
      {
         base.OnMouseLeftButtonDown( e );

         _isLeftButtonDown = true;
         CaptureMouse();
         ChangeTile();
      }

      protected override void OnMouseRightButtonDown( MouseButtonEventArgs e )
      {
         base.OnMouseRightButtonDown( e );

         _isRightButtonDown = true;
         CaptureMouse();
         Cursor = Cursors.ScrollAll;
         _dragAnchorPoint = e.GetPosition( this );
         _dragStartOffset = Offset;
      }

      protected override void OnMouseMove( MouseEventArgs e )
      {
         base.OnMouseMove( e );

         if ( _overlayBitmap is null )
         {
            return;
         }

         var mousePos = e.GetPosition( this );
         var mapRect = new Rect( Offset.X * Zoom, Offset.Y * Zoom, _overlayBitmap.Width * Zoom, _overlayBitmap.Height * Zoom );

         if ( mapRect.Contains( mousePos ) )
         {
            var tileSize = GetCurrentTileSize();
            _cellX = (int)( ( mousePos.X - Offset.X * Zoom ) / tileSize.Width );
            _cellY = (int)( ( mousePos.Y - Offset.Y * Zoom ) / tileSize.Height );

            TileHighlight = new Rect( _cellX * _tileSize, _cellY * _tileSize, _tileSize, _tileSize );
         }
         else
         {
            TileHighlight = Rect.Empty;
         }

         if ( _isLeftButtonDown )
         {
            ChangeTile();
         }

         if ( _isRightButtonDown )
         {
            Offset = _dragStartOffset + ( mousePos - _dragAnchorPoint ) / Zoom;
         }
      }

      protected override void OnMouseLeftButtonUp( MouseButtonEventArgs e )
      {
         base.OnMouseLeftButtonUp( e );

         if ( _isLeftButtonDown )
         {
            ReleaseMouseCapture();
         }

         _isLeftButtonDown = false;
      }

      protected override void OnMouseRightButtonUp( MouseButtonEventArgs e )
      {
         base.OnMouseRightButtonUp( e );

         if ( _isRightButtonDown )
         {
            ReleaseMouseCapture();
         }

         _isRightButtonDown = false;
         Cursor = Cursors.Arrow;
      }

      protected override void OnLostMouseCapture( MouseEventArgs e )
      {
         base.OnLostMouseCapture( e );

         _isLeftButtonDown = false;
         _isRightButtonDown = false;
         Cursor = Cursors.Arrow;
      }

      protected override void OnRender( DrawingContext dc )
      {
         dc.DrawRectangle( _background, null, new Rect( 0, 0, ActualWidth, ActualHeight ) );

         if ( _overlayBitmap is not null )
         {
            var transform = new TransformGroup();
            transform.Children.Add( new TranslateTransform( Offset.X, Offset.Y ) );
            transform.Children.Add( new ScaleTransform( Zoom, Zoom ) );

            dc.PushTransform( transform );
            dc.DrawImage( _overlayBitmap, new Rect( 0, 0, _overlayBitmap.Width, _overlayBitmap.Height ) );

            if ( TileHighlight != Rect.Empty && !_isRightButtonDown )
            {
               dc.DrawRectangle( _highlight, null, TileHighlight );
            }

            dc.Pop();
         }
      }
   }
}
