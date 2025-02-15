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
        /// <summary>
        /// A főablak.
        /// </summary>
        MainWindow mainWindow = new MainWindow();
        /// <summary>
        /// A játék nézetmodellje.
        /// </summary>
        SafariViewModel _safariViewModel;
        /// <summary>
        /// A játék modellje.
        /// </summary>
        SafariModel _model;
        #endregion

        #region Constructor
        public App()
        {
            _model = new SafariModel(900, 600, 1000);
            _safariViewModel = new SafariViewModel(_model);

            //Model event handlers
            _model.GameLostEvent += GameLostEventHandler!;
            _model.GameWonEvent += GameWonEventHandler!;

            //DataContext binding
            mainWindow.DataContext = _safariViewModel;
            mainWindow.palyaCanvas.MouseDown += MouseDownEventHandler;
            mainWindow.palyaCanvas.MouseUp += MouseUpEventHandler;
            mainWindow.palyaCanvas.MouseMove += MouseMoveEventHandler;
            //Show the main window
            mainWindow.Show();
        }
        #endregion

        #region EventHandlers
        /// <summary>
        /// Annak kezelése, hogy a játékos kattintott a pályára.
        /// </summary>
        private void MouseDownEventHandler(object sender, MouseButtonEventArgs e)
        {
            Point clickPosition = e.GetPosition(mainWindow.palyaCanvas);
            _safariViewModel.MouseDownHandler(clickPosition.X, clickPosition.Y);
            //Debug console
            //Debug.WriteLine(e.GetPosition(mainWindow.palyaCanvas));
        }
        /// <summary>
        /// Annak kezelése, hogy a játékos elengedte az egeret.
        /// </summary>
        private void MouseUpEventHandler(object sender, MouseButtonEventArgs e)
        {
            Point clickPosition = e.GetPosition(mainWindow.palyaCanvas);
            _safariViewModel.MouseUpHandler(clickPosition.X, clickPosition.Y);
            //Debug console
            Debug.WriteLine(e.GetPosition(mainWindow.palyaCanvas));
        }
        /// <summary>
        /// Annak kezelése, hogy az egér mozgott.
        /// </summary>
        private void MouseMoveEventHandler(object sender, MouseEventArgs e)
        {
            Point clickPosition = e.GetPosition(mainWindow.palyaCanvas);
            _safariViewModel.MouseMoveHandler(clickPosition.X, clickPosition.Y);
            //Debug console
            //Debug.WriteLine(e.GetPosition(mainWindow.palyaCanvas));
        }

        /// <summary>
        /// A modell eseménykezelője, amely akkor hívódik meg, amikor a játékos vesztett.
        /// </summary>
        private void GameLostEventHandler(object sender, EventArgs e)
        {
            _safariViewModel.UpdateDisplay();
            MessageBox.Show("GAMELOST");
        }
        /// <summary>
        /// A modell eseménykezelője, amely akkor hívódik meg, amikor a játékos nyert.
        /// </summary>
        private void GameWonEventHandler(object sender, EventArgs e)
        {
            _safariViewModel.UpdateDisplay();
            MessageBox.Show("GAMEWON");
        }

        #endregion
    }

}
