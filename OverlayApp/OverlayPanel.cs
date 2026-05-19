using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace OverlayApp
{
    public class OverlayPanel
    {
        
        private Rectangle _rect;
        // Handles: 0=top-left, 1=top-right, 2=bottom-left, 3=bottom-right
        private Rectangle[] _handles;
        // Container and canvas to hold the panel and handles
        private Grid _container;
        // The canvas is used to position the rect and handles together
        private Canvas _canvas;

        private bool _isDragging;
        private bool _isResizing;
        private int _activeHandle;
        private Point _dragOffset;
        private Point _resizeStart;
        private double _startWidth;
        private double _startHeight;
        private double _startLeft;
        private double _startTop;

        public PanelPreset GetPreset()
        {
            return new PanelPreset
            {
                Left = _canvas.Margin.Left,
                Top = _canvas.Margin.Top,
                Width = _canvas.Width,
                Height = _canvas.Height
            };
        }

        public static OverlayPanel FromPreset(Grid container, PanelPreset preset)
        {
            var panel = new OverlayPanel(container);
            panel._canvas.Margin = new Thickness(preset.Left, preset.Top, 0, 0);
            panel._canvas.Width = preset.Width;
            panel._canvas.Height = preset.Height;
            panel._rect.Width = preset.Width;
            panel._rect.Height = preset.Height;
            return panel;
        }

        public OverlayPanel(Grid container)
        {
            _container = container;

            // Create a canvas to hold the rect and handles
            _canvas = new Canvas
            {
                Width = 300,
                Height = 100,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(100, 100, 0, 0)
            };

            // Main black rectangle
            _rect = new Rectangle
            {
                Width = 300,
                Height = 100,
                Fill = new SolidColorBrush(Color.FromArgb(255, 0, 0, 0)),
                Cursor = Cursors.SizeAll
            };

            Canvas.SetLeft(_rect, 0);
            Canvas.SetTop(_rect, 0);
            _canvas.Children.Add(_rect);

            // Add resize handles
            _handles = new Rectangle[4];
            double[] hx = { 0, 292, 0, 292 };
            double[] hy = { 0, 0, 92, 92 };

            for (int i = 0; i < 4; i++)
            {
                var handle = new Rectangle
                {
                    Width = 8,
                    Height = 8,
                    Fill = Brushes.White,
                    Stroke = Brushes.Gray,
                    StrokeThickness = 1,
                    Cursor = Cursors.SizeNWSE,
                    Tag = i
                };

                Canvas.SetLeft(handle, hx[i]);
                Canvas.SetTop(handle, hy[i]);

                int index = i;
                handle.MouseLeftButtonDown += (s, e) => Handle_MouseLeftButtonDown(s, e, index);
                handle.MouseMove += Handle_MouseMove;
                handle.MouseLeftButtonUp += Handle_MouseLeftButtonUp;

                _handles[i] = handle;
                _canvas.Children.Add(handle);
            }

            // Right click to delete
            ContextMenu contextMenu = new ContextMenu();
            MenuItem deleteItem = new MenuItem { Header = "Delete Panel" };
            deleteItem.Click += (s, e) => _container.Children.Remove(_canvas);
            contextMenu.Items.Add(deleteItem);
            _rect.ContextMenu = contextMenu;

            // Drag the main rect
            _rect.MouseLeftButtonDown += Rect_MouseLeftButtonDown;
            _rect.MouseMove += Rect_MouseMove;
            _rect.MouseLeftButtonUp += Rect_MouseLeftButtonUp;

            _container.Children.Add(_canvas);
        }

        // ---- DRAGGING ----
        private void Rect_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _isDragging = true;
            _dragOffset = e.GetPosition(_canvas);
            _rect.CaptureMouse();
        }

        private void Rect_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_isDragging) return;

            Point pos = e.GetPosition(_container);
            double left = pos.X - _dragOffset.X;
            double top = pos.Y - _dragOffset.Y;
            _canvas.Margin = new Thickness(left, top, 0, 0);
        }

        private void Rect_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            _isDragging = false;
            _rect.ReleaseMouseCapture();
        }

        // ---- RESIZING ----
        private void Handle_MouseLeftButtonDown(object sender, MouseButtonEventArgs e, int index)
        {
            _isResizing = true;
            _activeHandle = index;
            _resizeStart = e.GetPosition(_container);
            _startWidth = _canvas.Width;
            _startHeight = _canvas.Height;
            _startLeft = _canvas.Margin.Left;
            _startTop = _canvas.Margin.Top;
            ((Rectangle)sender).CaptureMouse();
            e.Handled = true;
        }

        private void Handle_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_isResizing) return;

            Point pos = e.GetPosition(_container);
            double dx = pos.X - _resizeStart.X;
            double dy = pos.Y - _resizeStart.Y;

            double newWidth = _startWidth;
            double newHeight = _startHeight;
            double newLeft = _startLeft;
            double newTop = _startTop;

            switch (_activeHandle)
            {
                case 0: // Top left
                    newWidth = Math.Max(50, _startWidth - dx);
                    newHeight = Math.Max(50, _startHeight - dy);
                    newLeft = _startLeft + (_startWidth - newWidth);
                    newTop = _startTop + (_startHeight - newHeight);
                    break;
                case 1: // Top right
                    newWidth = Math.Max(50, _startWidth + dx);
                    newHeight = Math.Max(50, _startHeight - dy);
                    newTop = _startTop + (_startHeight - newHeight);
                    break;
                case 2: // Bottom left
                    newWidth = Math.Max(50, _startWidth - dx);
                    newHeight = Math.Max(50, _startHeight + dy);
                    newLeft = _startLeft + (_startWidth - newWidth);
                    break;
                case 3: // Bottom right
                    newWidth = Math.Max(50, _startWidth + dx);
                    newHeight = Math.Max(50, _startHeight + dy);
                    break;
            }

            // Update canvas size and position
            _canvas.Width = newWidth;
            _canvas.Height = newHeight;
            _canvas.Margin = new Thickness(newLeft, newTop, 0, 0);

            // Update rect size
            _rect.Width = newWidth;
            _rect.Height = newHeight;

            // Update handle positions
            double[] hx = { 0, newWidth - 8, 0, newWidth - 8 };
            double[] hy = { 0, 0, newHeight - 8, newHeight - 8 };

            for (int i = 0; i < 4; i++)
            {
                Canvas.SetLeft(_handles[i], hx[i]);
                Canvas.SetTop(_handles[i], hy[i]);
            }
        }

        private void Handle_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            _isResizing = false;
            ((Rectangle)sender).ReleaseMouseCapture();
        }
    }
}