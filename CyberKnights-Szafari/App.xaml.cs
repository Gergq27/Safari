using CyberKnights_Szafari.Model;
using CyberKnights_Szafari.ViewModel;
using CyberKnights_Szafari.View;
using Microsoft.Win32;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using CyberKnights_Szafari.Entities.Jeep;
using CyberKnights_Szafari_Model.Persistence;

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
            SafariTimer safariTimer = new SafariTimer();
            _model = new SafariModel(2000, 2000, 3000, safariTimer, true);
            _viewModel = new SafariViewModel(_model);

            //Model event handlers
            _model.GameLostEvent += GameLostEventHandler!;
            _model.GameWonEvent += GameWonEventHandler!;

            //ViewModel event handlers for save/load/newgame
            _viewModel.SaveGame += SaveGameEventHandler!;
            _viewModel.LoadGame += LoadGameEventHandler!;
            _viewModel.NewGame += NewGameEventHandler!;


            //DataContext binding
            _view = new MainWindow();
            _view.DataContext = _viewModel;

            //Show the main window
            _view.Show();

            safariTimer.Start();
        }

        #endregion

        #region EventHandlers

        /// <summary>
        /// A modell eseménykezelője, amely akkor hívódik meg, amikor a játékos vesztett.
        /// </summary>
        private void GameLostEventHandler(object sender, EventArgs e)
        {
            MessageBox.Show("GAMELOST");

        }

        /// <summary>
        /// A modell eseménykezelője, amely akkor hívódik meg, amikor a játékos nyert.
        /// </summary>
        private void GameWonEventHandler(object sender, EventArgs e)
        {
            MessageBox.Show("GAMEWON");

        }

        private void SaveGameEventHandler(object sender, EventArgs e)
        {
            double gameSpeed = _model.GameSpeed;    
            _model.GameSpeed = 0;
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";
            saveFileDialog.Title = "Save Game";
            if (saveFileDialog.ShowDialog() == true)
            {
                SafariPersistence.Save(saveFileDialog.FileName, _model);
            }

            _model.GameSpeed = gameSpeed;
        }

        private void LoadGameEventHandler(object sender, EventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                Title = "Load Game"
            };

            if (openFileDialog.ShowDialog() != true) return;

            // a) új modell
            var timer = new SafariTimer();
            var model = SafariPersistence.Load(openFileDialog.FileName, timer);

            // b) leiratkozás a régi modell eseményeiről
            _model.GameWonEvent -= GameWonEventHandler!;
            _model.GameLostEvent -= GameLostEventHandler!;

            // c) új modell → új ViewModel
            _model = model;
            _viewModel = new SafariViewModel(_model);

            // d) új feliratkozások
            _model.GameWonEvent += GameWonEventHandler!;
            _model.GameLostEvent += GameLostEventHandler!;
            _viewModel.SaveGame += SaveGameEventHandler!;
            _viewModel.LoadGame += LoadGameEventHandler!;

            // e) UI frissítése
            _view.DataContext = _viewModel;

            timer.Start();
        }

        private void NewGameEventHandler(object sender, EventArgs e)
        {
            // Új játék inicializálása
            SafariTimer safariTimer = new SafariTimer();
            _model = new SafariModel(2000, 2000, 3000, safariTimer, true);
            _viewModel = new SafariViewModel(_model);

            // Modell eseménykezelők
            _model.GameLostEvent += GameLostEventHandler!;
            _model.GameWonEvent += GameWonEventHandler!;

            // ViewModel eseménykezelők
            _viewModel.SaveGame += SaveGameEventHandler!;
            _viewModel.LoadGame += LoadGameEventHandler!;
            _viewModel.NewGame += NewGameEventHandler!;

            // Frissítjük az ablak DataContext-jét
            _view.DataContext = _viewModel;

            // Timer indítása
            safariTimer.Start();
        }




        #endregion
    }

}
