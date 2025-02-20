using CyberKnights_Szafari.Model;
using CyberKnights_Szafari.ViewModel;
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
            _view.palyaCanvas.MouseDown += MouseDownEventHandler;
            _view.palyaCanvas.MouseUp += MouseUpEventHandler;
            _view.palyaCanvas.MouseMove += MouseMoveEventHandler;

            //Show the main window
            _view.Show();
        }

        #endregion

        #region EventHandlers
        /// <summary>
        /// Annak kezelése, hogy a játékos kattintott a pályára.
        /// </summary>
        private void MouseDownEventHandler(object sender, MouseButtonEventArgs e)
        {
            Point clickPosition = e.GetPosition(_view.palyaCanvas);
            _viewModel.MouseDownHandler(clickPosition.X, clickPosition.Y);
            //Debug console
            //Debug.WriteLine(e.GetPosition(mainWindow.palyaCanvas));
        }
        /// <summary>
        /// Annak kezelése, hogy a játékos elengedte az egeret.
        /// </summary>
        private void MouseUpEventHandler(object sender, MouseButtonEventArgs e)
        {
            Point clickPosition = e.GetPosition(_view.palyaCanvas);
            _viewModel.MouseUpHandler(clickPosition.X, clickPosition.Y);
            //Debug console
            Debug.WriteLine(e.GetPosition(_view.palyaCanvas));
        }
        /// <summary>
        /// Annak kezelése, hogy az egér mozgott.
        /// </summary>
        private void MouseMoveEventHandler(object sender, MouseEventArgs e)
        {
            Point clickPosition = e.GetPosition(_view.palyaCanvas);
            _viewModel.MouseMoveHandler(clickPosition.X, clickPosition.Y);
            //Debug console
            //Debug.WriteLine(e.GetPosition(mainWindow.palyaCanvas));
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
