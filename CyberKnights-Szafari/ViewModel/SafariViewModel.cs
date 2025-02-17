using CommunityToolkit.Mvvm.Input;
using CyberKnights_Szafari.Model;
using CyberKnights_Szafari.Model.GroundItem;
using CyberKnights_Szafari.Model.Road;
using MaciLaci_WPF.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace CyberKnights_Szafari.ViewModel
{
    public class SafariViewModel : INotifyPropertyChanged
    {
        #region Fields
        /// <summary>
        /// A játék modellje.
        /// </summary>
        private SafariModel _model;
        /// <summary>
        /// A játékban megjelenítendő képek listája.
        /// </summary>
        public ObservableCollection<ImageItem> ImageItems { get; set; } = new ObservableCollection<ImageItem>();
        /// <summary>
        /// Az utak listája.
        /// </summary>
        public ObservableCollection<RoadItem> RoadItems { get; set; } = new ObservableCollection<RoadItem>();
        /// <summary>
        /// Az egér kattintásának státusza.
        /// </summary>
        private MouseClickStatus _mouseClickStatus;

        /// <summary>
        /// Annak a commandja, hogy most egy pályaelemet akarunk hozzáadni.
        /// </summary>
        public ICommand AddGroundItemCommand { get; set; }
        /// <summary>
        /// Az út rajzolásának parancsa (igazából ez jelzi, hogy most majd út rajzolásra kerül sor)
        /// </summary>
        public ICommand DrawRoadCommand { get; set; }
        /// <summary>
        /// Ebben tároljuk a jelenleg rajzolt útnak a pontjait.
        /// </summary>
        private List<Point> _actualRoadPoint = new List<Point>();


        private string _VMInfo = "";

        #endregion

        #region Constructor
        /// <summary>
        /// A játék nézetmodelljének konstruktora.
        /// </summary>
        /// <param name="model">Egy megejelíteni kívánt játék modellje.</param>
        public SafariViewModel(SafariModel model)
        {
            _model = model;
            //Felvesszük a frissítési eseménykezelőt
            _model.ModelUpdatedEvent += ModelUpdatedEventHandler!;
            //Kezdetben nincs kiválasztott egér művelet
            _mouseClickStatus = MouseClickStatus.None;

            //Commandok
            AddGroundItemCommand = new RelayCommand<string>(AddGroundItemCommandHandler!);
            DrawRoadCommand = new RelayCommand(DrawRoadCommandHandler!);

            //Frissítjük a nézetet
            CanvasPositionAndContentUpdate();
            CanvasRoadUpdate();
            UpdateDisplay();
        }
        #endregion

        #region Properties
        /// <summary>
        /// A model információja szövegként fűzve.
        /// </summary>
        public string ModelInfo
        {
            get
            {
                return "ModelInfoBinding";
            }
        }
        /// <summary>
        /// A ViewModel információja szövegként fűzve.
        /// </summary>
        public string VWInfo
        {
            get
            {
                return _VMInfo;
            }
            set
            {
                _VMInfo = value;
                OnPropertyChanged(nameof(VWInfo));
            }
        }

        public double ParkWidth
        {
            get
            {
                return _model.ParkWidth;
            }
        }
        public double ParkHeight
        {
            get
            {
                return _model.ParkHeight;
            }
        }

        #endregion

        #region Events
        /// <summary>
        /// Esemény, amely akkor következik be, amikor a nézetmodell tulajdonságai megváltoznak.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;
        #endregion

        #region EventHandlers
        /// <summary>
        /// Amikor egy tulajdonság értéke megváltozik, akkor ez a metódus hívódik meg.
        /// </summary>
        /// <param name="propertyName">A megváltozott tulajdonság neve.</param>
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        /// <summary>
        /// A modell eseménykezelője, amely akkor hívódik meg, amikor a játéktér frissült.
        /// </summary>
        private void ModelUpdatedEventHandler(object sender, EventArgs e)
        {
            UpdateDisplay();
            CanvasPositionAndContentUpdate();
            CanvasRoadUpdate();
        }

        #endregion

        #region CommandMethods
        /// <summary>
        /// A pályaelem hozzáadás parancs kezelője.
        /// </summary>
        private void AddGroundItemCommandHandler(string commandParameter)
        {
            if (commandParameter == null) return;
            switch (commandParameter)
            {
                case "Bush":
                    _mouseClickStatus = MouseClickStatus.AddBush;
                    break;
                case "Flower1":
                    _mouseClickStatus = MouseClickStatus.AddFlower1;
                    break;
                case "Flower2":
                    _mouseClickStatus = MouseClickStatus.AddFlower2;
                    break;
                case "Flower3":
                    _mouseClickStatus = MouseClickStatus.AddFlower3;
                    break;
                case "Grass":
                    _mouseClickStatus = MouseClickStatus.AddGrass;
                    break;
                case "Tree":
                    _mouseClickStatus = MouseClickStatus.AddTree;
                    break;
                case "Water":
                    _mouseClickStatus = MouseClickStatus.AddWater;
                    break;
                default:
                    _mouseClickStatus = MouseClickStatus.None;
                    break;
            }
            UpdateDisplay();
        }

        /// <summary>
        /// Az út rajzolás parancs kezelője.
        /// </summary>
        private void DrawRoadCommandHandler()
        {
            //Beállítjuk, hogy most majd utat akarunk rajzolni
            _mouseClickStatus = MouseClickStatus.RoadStart;
            //VMkijezlés
            VWInfo = "Út rajzolása";
            UpdateDisplay();
        }

        #endregion

        #region PrivateMethods
        /// <summary>
        /// Betölti a megfelelő képet a megfelelő elemhez.
        /// </summary>
        /// <param name="item">A megfelelő típusú elem.</param>
        /// <returns>A kép elérési útja.</returns>
        private string LoadImage(SafariParkGroundItem item)
        {
            switch (item)
            {
                case Bush _: return (@"Images/bush.png");
                case Flower1 _: return (@"Images/flower1.png");
                case Flower2 _: return (@"Images/flower2.png");
                case Flower3 _: return (@"Images/flower3.png");
                case Grass _: return (@"Images/grass.png");
                case Tree _: return (@"Images/tree.png");
                case Water _: return (@"Images/water.png");
            }
            return "";
        }
        /// <summary>
        /// A játéktér elemeinek pozícióját és tartalmát frissítő metódus.
        /// </summary>
        private void CanvasPositionAndContentUpdate()
        {
            //Grid kuka
            ImageItems.Clear();

            //Grid frissítése a képekkel
            for (int i = 0; i < _model.ParkGroundItems.Count; i++)
            {
                //Létrehozzuk az összes kirajzolandó elemet
                ImageItem imageItem = new ImageItem();
                imageItem.ImagePath = LoadImage(_model.ParkGroundItems[i]);
                imageItem.Height = _model.ParkGroundItems[i].Height;
                imageItem.Width = _model.ParkGroundItems[i].Width;
                imageItem.X = _model.ParkGroundItems[i].X;
                imageItem.Y = _model.ParkGroundItems[i].Y;
                //Betesszük a listába
                ImageItems.Add(imageItem);
            }

            UpdateDisplay();
        }

        /// <summary>
        /// Az út kirajzolásának frissítése a modell adatai alapján.
        /// </summary>
        private void CanvasRoadUpdate()
        {
            RoadItems.Clear();
            //Grid frissítése az utakkal
            for(int i = 0; i < _model.Roads.Count; i++)
            {
                //Az út szakaszai
                for(int j = 1; j < _model.Roads[i].Points.Count; j++)
                {
                    RoadItem roadItem = new RoadItem();
                    roadItem.X1 = _model.Roads[i].Points[j - 1].X;
                    roadItem.Y1 = _model.Roads[i].Points[j - 1].Y;
                    roadItem.X2 = _model.Roads[i].Points[j].X;
                    roadItem.Y2 = _model.Roads[i].Points[j].Y;
                    RoadItems.Add(roadItem);
                }
            }
            UpdateDisplay();
            OnPropertyChanged(nameof(RoadItems));
        }

        /// <summary>
        /// Ez egy segéd arra, hogy csak megfelleő távolságnál messzebbi pontokat vegyünk fel az útba.
        /// Emellett pedig minden frissítésnél a kirajzolást is megoldja.
        /// </summary>
        private void MayAddPointToRoad(double x, double y)
        {
            //Ha üres, akkor biztosan bele kell tenni
            if (_actualRoadPoint.Count==0) { _actualRoadPoint.Add(new Point((int)x, (int)y)); return; }
            //Megnézzük az utolsó pontot: ha mondjuk egy küszöbértéknél messzebb van, akkor beletesszük
            int tavKuszob = 10;
            if (Math.Sqrt(Math.Pow(_actualRoadPoint.Last().X - x, 2) + Math.Pow(_actualRoadPoint.Last().Y - y, 2)) > tavKuszob)
            {
                _actualRoadPoint.Add(new Point((int)x, (int)y));

                //Itt pedig a kirajzolást oldjuk meg
                //Elő kell állítani a RoadItemeket -> megoldja az, ha egyszer a modellben lévőket újrateszem
                CanvasRoadUpdate();
                //Majd most ezekből egy RoadItem listát kell csinálni
                //Az út szakaszai
                for (int j = 1; j < _actualRoadPoint.Count; j++)
                {
                    RoadItem roadItem = new RoadItem();
                    roadItem.X1 = _actualRoadPoint[j - 1].X;
                    roadItem.Y1 = _actualRoadPoint[j - 1].Y;
                    roadItem.X2 = _actualRoadPoint[j].X;
                    roadItem.Y2 = _actualRoadPoint[j].Y;
                    RoadItems.Add(roadItem);
                }
            }
        }
        #endregion

        #region PublicMethods
        /// <summary>
        /// A kijelzett adatok frissítése.
        /// </summary>
        public void UpdateDisplay()
        {
            OnPropertyChanged(nameof(ModelInfo));
            OnPropertyChanged(nameof(VWInfo));
            OnPropertyChanged(nameof(ImageItems));
            OnPropertyChanged(nameof(RoadItems));
        }

        public void MouseDownHandler(double x, double y)
        {
            //Itt mindeféle egérkattintás kezelése történik
            //Az aktuális egérkattintáshoz tartoózó művelet szerint el kell ágazni, majd a megfelelőt végrehajtani
            switch (_mouseClickStatus)
            {
                case MouseClickStatus.AddBush:
                    _model.AddBush(x,y);
                    _mouseClickStatus = MouseClickStatus.None;
                    break;
                case MouseClickStatus.AddFlower1:
                    _model.AddFlower1(x, y);
                    _mouseClickStatus = MouseClickStatus.None;
                    break;
                case MouseClickStatus.AddFlower2:
                    _model.AddFlower2(x, y);
                    _mouseClickStatus = MouseClickStatus.None;
                    break;
                case MouseClickStatus.AddFlower3:
                    _model.AddFlower3(x, y);
                    _mouseClickStatus = MouseClickStatus.None;
                    break;
                case MouseClickStatus.AddGrass:
                    _model.AddGrass(x, y);
                    _mouseClickStatus = MouseClickStatus.None;
                    break;
                case MouseClickStatus.AddTree:
                    _model.AddTree(x, y);
                    _mouseClickStatus = MouseClickStatus.None;
                    break;
                case MouseClickStatus.AddWater:
                    _model.AddWater(x, y);
                    _mouseClickStatus = MouseClickStatus.None;
                    break;
                case MouseClickStatus.RoadStart:
                    //Innen kezdődik ez az aktuális út megrajzolása
                    _actualRoadPoint.Clear();
                    //Beletesszük talán a pontot
                    MayAddPointToRoad(x, y);
                    //Beállítjuk, hogy húzással a többi pontot is be tudjuk tenni
                    _mouseClickStatus = MouseClickStatus.RoadMove;
                    break;
                default:
                    break;
            }
        }

        public void MouseUpHandler(double x, double y)
        {
            switch (_mouseClickStatus)
            {
                case MouseClickStatus.RoadMove:
                    //Az út rajzolásának befejezése
                    MayAddPointToRoad(x, y);
                    //TODO ??? !!! VALIDÁLNI KELLENE AZ UTAT HALÓÓÓ
                    //Az út hozzáadása a modellhez
                    List<Point> roadPoints = new List<Point>();
                    for (int i = 0; i < _actualRoadPoint.Count; i++)
                    {
                        roadPoints.Add(new Point(_actualRoadPoint[i].X, _actualRoadPoint[i].Y));
                    }
                    //Most validálni kéne az utat, hogy az megfelelő-e
                    if (_model.IsTheRoadValid(new Road(roadPoints)))
                    {
                        _model.AddRoad(new Road(roadPoints));
                        _VMInfo = "Út hozzáadva";
                    }
                    else
                    {
                        _VMInfo = "Az út nem megfelelő";
                    }
                    //Az egérkattintás státuszának visszaállítása
                    _mouseClickStatus = MouseClickStatus.None;
                    //Az ideiglenes út törlése
                    _actualRoadPoint.Clear();
                    CanvasRoadUpdate();
                    break;
                default:
                    break;
            }
        }

        public void MouseMoveHandler(double x, double y)
        {
            switch (_mouseClickStatus)
            {
                case MouseClickStatus.RoadMove:
                    //Az út rajzolásának folytatása
                    MayAddPointToRoad(x, y);
                    _VMInfo = "Út rajzolása...";
                    break;
                default:
                    break;
            }
        }
        #endregion

    }
}
