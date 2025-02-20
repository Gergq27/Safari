using CyberKnights_Szafari.Model;
using CyberKnights_Szafari.ViewModel;
using CyberKnights_Szafari.View;
using Microsoft.Win32;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;

namespace CyberKnights_Szafari
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        #region Fields

        private SafariModel _model = null!;
        private SafariViewModel _viewModel = null!;
        private MainWindow _view = null!;
        #endregion


        #region Constructor
        public App()
        {
            Startup += new StartupEventHandler(App_Startup);
        }

        private void App_Startup(Object? sender, StartupEventArgs e)
        {
            _model = new SafariModel(900, 600, 1000);
            _viewModel = new SafariViewModel(_model);

            //Model event handlers
            _model.GameLostEvent += GameLostEventHandler!;
            _model.GameWonEvent += GameWonEventHandler!;

            //DataContext binding
            _view = new MainWindow();
            _view.DataContext = _viewModel;
            _view.GameCanvas.MouseDown += GameCanvasMouseDown;
            _view.GameCanvas.MouseUp += GameCanvasMouseUp;
            _view.GameCanvas.MouseMove += GameCanvasMouseMove;

            //Show the main window
            _view.Show();
        }

        #endregion

        #region EventHandlers

        /// <summary>
        /// Annak kezelése, hogy a játékos kattintott a pályára.
        /// </summary>
        private void GameCanvasMouseDown(object? sender, MouseButtonEventArgs e)
        {
            Point clickPosition = e.GetPosition(_view.GameCanvas);
            _viewModel.MouseDownHandler(clickPosition.X, clickPosition.Y);
        }

        /// <summary>
        /// Annak kezelése, hogy a játékos elengedte az egeret.
        /// </summary>
        private void GameCanvasMouseUp(object? sender, MouseButtonEventArgs e)
        {
            Point clickPosition = e.GetPosition(_view.GameCanvas);
            _viewModel.MouseUpHandler(clickPosition.X, clickPosition.Y);
        }

        /// <summary>
        /// Annak kezelése, hogy az egér mozgott.
        /// </summary>
        private void GameCanvasMouseMove(object? sender, MouseEventArgs e)
        {
            Point clickPosition = e.GetPosition(_view.GameCanvas);
            _viewModel.MouseMoveHandler(clickPosition.X, clickPosition.Y);
        }

        /// <summary>
        /// A modell eseménykezelője, amely akkor hívódik meg, amikor a játékos vesztett.
        /// </summary>
        private void GameLostEventHandler(object sender, EventArgs e)
        {
            _viewModel.UpdateDisplay();
            MessageBox.Show("GAMELOST");
        }

        /// <summary>
        /// A modell eseménykezelője, amely akkor hívódik meg, amikor a játékos nyert.
        /// </summary>
        private void GameWonEventHandler(object sender, EventArgs e)
        {
            _viewModel.UpdateDisplay();
            MessageBox.Show("GAMEWON");
        }

        #endregion
    }

}
