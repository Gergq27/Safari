using CommunityToolkit.Mvvm.Input;
using CyberKnights_Szafari.Model;
using CyberKnights_Szafari.Road;
using CyberKnights_Szafari.Entities.Plants;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using CyberKnights_Szafari.Model.SafariEventArgs;
using System.Windows.Controls;
using System.Windows.Media; 
using System.Windows;
using Point = System.Drawing.Point;
using System.Windows.Shapes;

namespace CyberKnights_Szafari.ViewModel
{
    public class SafariViewModel : ViewModelBase
    {
        #region Private Fields

        /// <summary>
        /// A játék modellje.
        /// </summary>
        private SafariModel _model;

        /// <summary>
        /// Az egér kattintásának státusza.
        /// </summary>
        private MouseStatus _mouseStatus = new();

        /// <summary>
        /// Ebben tároljuk a jelenleg rajzolt útnak a pontjait.
        /// </summary>
        private List<Point> _actualRoadPoint = new List<Point>();

        private string _VMInfo = "";

        private ScaleTransform _canvasZoom = new(2, 2);
        private TranslateTransform _canvasPan = new();

        #endregion

        #region Properties for View

        /// <summary>
        /// A játékban tárolt egységek.
        /// </summary>
        public ObservableCollection<Sprite> Sprites { get; set; } = new();

        /// <summary>
        /// Az utak listája.
        /// </summary>
        public ObservableCollection<RoadItem> RoadItems { get; set; } = new();

        /// <summary>
        /// A model információja szövegként fűzve.
        /// </summary>
        public string ModelInfo => "ModelInfoBinding";

        /// <summary>
        /// A ViewModel információja szövegként fűzve.
        /// </summary>
        public string VWInfo
        {
            get => _VMInfo;
            set
            {
                _VMInfo = value;
                OnPropertyChanged(nameof(VWInfo));
            }
        }

        public int Money
        {
            get => _model.Money;
        }

        public int GameTimeSeconds
        {
            get => Convert.ToInt32(_model.Time);
        }

        public double ParkWidth => _model.ParkWidth;

        public double ParkHeight => _model.ParkHeight;

        /// <summary>
        /// Cursor
        /// </summary>
        public Cursor MouseCursor => _mouseStatus.Cursor;

        /// <summary>
        /// A Canvas mozgatásához és nagyításához
        /// </summary>
        public TransformGroup CanvasRender
        {
            get
            {
                var transformGroup = new TransformGroup();
                transformGroup.Children.Add(_canvasZoom);
                transformGroup.Children.Add(_canvasPan);
                return transformGroup;
            }
        }

        #endregion

        #region Commands

        /// <summary>
        /// Az út rajzolásának parancsa (igazából ez jelzi, hogy most majd út rajzolásra kerül sor)
        /// </summary>
        public ICommand DrawRoadCommand { get; set; }

        /// <summary>
        /// Entity létrehozzásának parancsa
        /// </summary>
        public ICommand CreateEntityCommand { get; set; }

        /// <summary>
        /// Az egér lenyomásának parancsa
        /// </summary>
        public ICommand CanvasMouseDownCommand { get; set; }

        /// <summary>
        /// Az egér felengedésének parancsa
        /// </summary>
        public ICommand CanvasMouseUpCommand { get; set; }

        /// <summary>
        /// Az egér mozgatásának parancsa
        /// </summary>
        public ICommand CanvasMouseMoveCommand { get; set; }

        /// <summary>
        /// Az egér görgő parancsa
        /// </summary>
        public ICommand CanvasMouseWheelCommand { get; set; }

        /// <summary>
        /// Parancs az alapértelmezett zoom visszaálljtáshoz
        /// </summary>
        public ICommand DefaultZoomCommand { get; set; }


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
            _model.EntityCreated += new EventHandler<EntityEventArgs>(Model_EntityCreated);

            //Commandok
            DrawRoadCommand = new RelayCommand(DrawRoadCommandHandler!);
            CreateEntityCommand = new RelayCommand<String?>(CreateEntityHandler!);
            CanvasMouseDownCommand = new RelayCommand<object>(MouseDownHandler!);
            CanvasMouseUpCommand = new RelayCommand<object>(MouseUpHandler!);
            CanvasMouseMoveCommand = new RelayCommand<object>(MouseMoveHandler!);
            CanvasMouseWheelCommand = new RelayCommand<object>(MouseWheelHandler!);
            DefaultZoomCommand = new RelayCommand(DefaultZoomHandler!);

            //Frissítjük a nézetet
            CanvasRoadUpdate();
            UpdateDisplay();
        }
        #endregion

        #region Model Event Handlers

        /// <summary>
        /// A modell eseménykezelője, amely akkor hívódik meg, amikor a játéktér frissült.
        /// </summary>
        private void ModelUpdatedEventHandler(object sender, EventArgs e)
        {
            UpdateDisplay();
            CanvasRoadUpdate();
            UpdateEntities();
            OnPropertyChanged(nameof(Sprites));
            OnPropertyChanged(nameof(_model.Money));
            OnPropertyChanged(nameof(GameTimeSeconds));
        }
        private void UpdateEntities()
        {
            Sprites.Clear();
            foreach (var entity in _model.Entities)
            {
                Sprites.Add(new Sprite(entity));
            }
            OnPropertyChanged(nameof(Sprites));
        }

        private void Model_EntityCreated(Object? sender, EntityEventArgs e)
        {
            Sprites.Add(new Sprite(e.Entity));
        }

        #endregion

        #region Command Methods

        /// <summary>
        /// Az út rajzolás parancs kezelője.
        /// </summary>
        private void DrawRoadCommandHandler()
        {
            //Beállítjuk, hogy most majd utat akarunk rajzolni
            _mouseStatus.status = MouseClickStatus.RoadStart;
            //VMkijezlés
            VWInfo = "Út rajzolása";
            UpdateDisplay(); 
        }

        /// <summary>
        /// Az entitás létrehozásának parancs kezelője.
        /// </summary>
        /// <param name="type"></param>
        private void CreateEntityHandler(String? type)
        {
            if (type == null) return;
            _mouseStatus.status = MouseClickStatus.PlaceEntity;
            _mouseStatus.param = type;
            OnPropertyChanged(nameof(MouseCursor));
        }

        private void DefaultZoomHandler()
        {
            _canvasPan.X = _canvasPan.Y = 0;
            _canvasZoom.ScaleX = _canvasZoom.ScaleY = 2;
            OnPropertyChanged(nameof(CanvasRender));
        }

        #endregion

        #region Mouse Command Methods

        /// <summary>
        /// Az egér lenyomásának parancs kezelője.
        /// </summary>
        private void MouseDownHandler(object e)
        {
            // Itt mindeféle egérkattintás kezelése történik
            // Az aktuális egérkattintáshoz tartoózó művelet szerint el kell ágazni, majd a megfelelőt végrehajtani

            if (e is MouseEventArgs me)
            {
                //Touchpad miatt ellenőrizni kell, hogy a bal gomb lenyomva van-e
                if (me.LeftButton != MouseButtonState.Pressed)
                {
                    return;
                }
                if (me.Source is Canvas canvas)
                {
                    double x = me.GetPosition(canvas).X;
                    double y = me.GetPosition(canvas).Y;
                    switch (_mouseStatus.status)
                    {
                        case MouseClickStatus.None:
                            _mouseStatus.status = MouseClickStatus.Panning;
                            _mouseStatus.poz = (x, y);
                            break;
                        case MouseClickStatus.PlaceEntity:
                            if (_mouseStatus.param != null)
                                _model.CreateEntity(_mouseStatus.param, x, y);
                            _mouseStatus.status = MouseClickStatus.None;
                            _mouseStatus.param = null;
                            break;
                        case MouseClickStatus.RoadStart:
                            //Innen kezdődik ez az aktuális út megrajzolása
                            _actualRoadPoint.Clear();
                            //Beletesszük talán a pontot
                            MayAddPointToRoad(x, y);
                            //Beállítjuk, hogy húzással a többi pontot is be tudjuk tenni
                            _mouseStatus.status = MouseClickStatus.RoadMove;
                            break;
                        default:
                            break;
                    }

                    OnPropertyChanged(nameof(MouseCursor));
                }
            }
        }

        /// <summary>
        /// Az egér felengedésének parancs kezelője.
        /// </summary>
        private void MouseUpHandler(object e)
        {
            if (e is MouseEventArgs me)
            {
                //Touchpad miatt ellenőrizni kell, hogy minkét gomb felengedve van-e
                if (me.LeftButton != MouseButtonState.Released && me.RightButton != MouseButtonState.Released)
                {
                    return;
                }
                if (me.Source is Canvas canvas)
                {
                    double x = me.GetPosition(canvas).X;
                    double y = me.GetPosition(canvas).Y;

                    switch (_mouseStatus.status)
                    {
                        case MouseClickStatus.RoadMove:
                            //Az út rajzolásának befejezése
                            MayAddPointToRoad(x, y);
                            //Most itt meg kellene nézni, az út két pontja között kb. egyenletes -e a távolság
                            for(int i = 0; i < _actualRoadPoint.Count - 1; i++)
                            {
                                double tav = Math.Sqrt(Math.Pow(_actualRoadPoint[i].X - _actualRoadPoint[i + 1].X, 2) + Math.Pow(_actualRoadPoint[i].Y - _actualRoadPoint[i + 1].Y, 2));
                                if (tav > 10)
                                {
                                    //Kellene bele egyenletesen tenni még fiktív pontokat
                                    double dx = (_actualRoadPoint[i + 1].X - _actualRoadPoint[i].X);
                                    double dy = (_actualRoadPoint[i + 1].Y - _actualRoadPoint[i].Y);
                                    int db = (int)(tav / 10);
                                    for (int j = 1; j < db; j++)
                                    {
                                        _actualRoadPoint.Insert(i + j, new Point((int)(_actualRoadPoint[i].X + j * dx / db), (int)(_actualRoadPoint[i].Y + j * dy / db)));
                                    }
                                }
                            }


                            //Az út hozzáadása a modellhez
                            List<Point> roadPoints = new List<Point>();
                            for (int i = 0; i < _actualRoadPoint.Count; i++)
                            {
                                roadPoints.Add(new Point(_actualRoadPoint[i].X, _actualRoadPoint[i].Y));
                            }
                            //Most validálni kéne az utat, hogy az megfelelő-e
                            if (_model.IsTheRoadValid(new Road.Road(roadPoints)))
                            {
                                _model.AddRoad(new Road.Road(roadPoints));
                                _VMInfo = "Út hozzáadva";
                            }
                            else
                            {
                                _VMInfo = "Az út nem megfelelő";
                            }
                            //Az egérkattintás státuszának visszaállítása
                            _mouseStatus.status = MouseClickStatus.None;
                            //Az ideiglenes út törlése
                            _actualRoadPoint.Clear();
                            CanvasRoadUpdate();
                            break;
                        case MouseClickStatus.Panning:
                            _mouseStatus.status = MouseClickStatus.None;
                            OnPropertyChanged(nameof(MouseCursor));
                            break;
                        default:
                            break;
                    }
                }

                OnPropertyChanged(nameof(MouseCursor));
            }
        }

        /// <summary>
        /// Az egér mozgatásának parancs kezelője.
        /// </summary>
        private void MouseMoveHandler(object e)
        {
            if (e is MouseEventArgs me)
            {
                if (me.Source is Canvas canvas)
                {
                    double x = me.GetPosition(canvas).X;
                    double y = me.GetPosition(canvas).Y;
                    switch (_mouseStatus.status)
                    {
                        case MouseClickStatus.RoadMove:
                            //Ellenőrizni kell, hogy a bal gomb lenyomva van-e
                            if (me.LeftButton != MouseButtonState.Pressed)
                            {
                                //Ha nem, akkor az út rajzolásának megszakítása
                                _actualRoadPoint.Clear();
                                CanvasRoadUpdate();

                                _mouseStatus.status = MouseClickStatus.None;
                                OnPropertyChanged(nameof(MouseCursor));
                                return;
                            }
                            //Az út rajzolásának folytatása
                            MayAddPointToRoad(x, y);
                            _VMInfo = "Út rajzolása...";
                            break;
                        case MouseClickStatus.Panning:
                            _canvasPan.X -= _mouseStatus.poz.Item1 - x;
                            _canvasPan.Y -= _mouseStatus.poz.Item2 - y;
                            OnPropertyChanged(nameof(CanvasRender));
                            break;
                        default:
                            break;
                    }
                }
                else if (me.Source is FrameworkElement fe)
                {
                    if (_mouseStatus.status == MouseClickStatus.Panning)
                    {
                        _mouseStatus.status = MouseClickStatus.None;
                        OnPropertyChanged(nameof(MouseCursor));
                    }
                }
            }
        }
        
        private void MouseWheelHandler(object e)
        {
            if (e is MouseWheelEventArgs me)
            {
                double zoomFactor = Math.Clamp(_canvasZoom.ScaleX * (me.Delta > 0 ? 1.1 : 0.9), 0.2, 5);
                _canvasZoom.ScaleX = zoomFactor;
                _canvasZoom.ScaleY = zoomFactor;
                // Debug.WriteLine(CanvasZoom.ScaleX);
                OnPropertyChanged(nameof(CanvasRender));
            }
        }

        #endregion

        #region PrivateMethods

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
            double tavKuszob = 10;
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
            OnPropertyChanged(nameof(RoadItems));
            OnPropertyChanged(nameof(MouseCursor));
        }

        #endregion
    }
}
