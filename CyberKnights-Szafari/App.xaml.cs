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
            _model = new SafariModel(2000, 2000, 1000);
            _viewModel = new SafariViewModel(_model);

            //Model event handlers
            _model.GameLostEvent += GameLostEventHandler!;
            _model.GameWonEvent += GameWonEventHandler!;

            //Random cucc
            //Jeep jeepa = new Jeep();
            //_model.AddJeep(jeepa);


            //DataContext binding
            _view = new MainWindow();
            _view.DataContext = _viewModel;

            //Show the main window
            _view.Show();
        }

        #endregion

        #region EventHandlers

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
