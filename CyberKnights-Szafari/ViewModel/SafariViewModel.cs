using CommunityToolkit.Mvvm.Input;
using CyberKnights_Szafari.Model;
using CyberKnights_Szafari.Model.Road;
using MaciLaci_WPF.ViewModel;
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
using System.Net.Http.Headers;
using CyberKnights_Szafari.Model.SafariEventArgs;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace CyberKnights_Szafari.ViewModel
{
    public class SafariViewModel : ViewModelBase
    {
        #region Fields

        /// <summary>
        /// A játék modellje.
        /// </summary>
        private SafariModel _model;
        /// <summary>
        /// A játékban tárolt egységek.
        /// </summary>
        public ObservableCollection<DrawableEntity> Entities { get; set; } = new();

        /// <summary>
        /// Az utak listája.
        /// </summary>
        public ObservableCollection<RoadItem> RoadItems { get; set; } = new ObservableCollection<RoadItem>();

        /// <summary>
        /// Az egér kattintásának státusza.
        /// </summary>
        private MouseStatus _mouseStatus = new();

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
        public ICommand MouseWheelCommand { get; set; }

        public ICommand ViewBoxMouseMoveCommand { get; set; }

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
            _model.EntityCreated += new EventHandler<EntityEventArgs>(Model_EntityCreated);

            //Commandok
            DrawRoadCommand = new RelayCommand(DrawRoadCommandHandler!);
            CreateEntityCommand = new RelayCommand<String?>(CreateEntityHandler!);
            CanvasMouseDownCommand = new RelayCommand<object>(MouseDownHandler!);
            CanvasMouseUpCommand = new RelayCommand<object>(MouseUpHandler!);
            CanvasMouseMoveCommand = new RelayCommand<object>(MouseMoveHandler!);
            MouseWheelCommand = new RelayCommand<object>(MouseWheelHandler!);
            ViewBoxMouseMoveCommand = new RelayCommand<object>(ViewBoxMouseMoveHandler!);

            //Frissítjük a nézetet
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

        public ScaleTransform CanvasZoom { set; get; } = new(2, 2);
        public TranslateTransform CanvasPan { set; get; } = new();
        public TransformGroup CanvasRender
        {
            get
            {
                var transformGroup = new TransformGroup();
                transformGroup.Children.Add(CanvasZoom);
                transformGroup.Children.Add(CanvasPan);
                return transformGroup;
            }
        }

        public Cursor MouseCursor => _mouseStatus.Cursor;

        #endregion

        #region EventHandlers
        /// <summary>
        /// A modell eseménykezelője, amely akkor hívódik meg, amikor a játéktér frissült.
        /// </summary>
        private void ModelUpdatedEventHandler(object sender, EventArgs e)
        {
            UpdateDisplay();
            CanvasRoadUpdate();
        }

        #endregion

        #region CommandMethods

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

        /// <summary>
        /// Az egér lenyomásának parancs kezelője.
        /// </summary>
        private void MouseDownHandler(object e)
        {
            // Itt mindeféle egérkattintás kezelése történik
            // Az aktuális egérkattintáshoz tartoózó művelet szerint el kell ágazni, majd a megfelelőt végrehajtani

            if (e is MouseEventArgs me)
            {
                if (me.Source is Canvas canvas)
                {
                    int x = (int)me.GetPosition(canvas).X;
                    int y = (int)me.GetPosition(canvas).Y;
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
                if (me.Source is Canvas canvas)
                {
                    int x = (int)me.GetPosition(canvas).X;
                    int y = (int)me.GetPosition(canvas).Y;

                    switch (_mouseStatus.status)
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
                    int x = (int)me.GetPosition(canvas).X;
                    int y = (int)me.GetPosition(canvas).Y;
                    switch (_mouseStatus.status)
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
            }
        }
        
        private void MouseWheelHandler(object e)
        {
            if (e is MouseWheelEventArgs me)
            {
                double zoomFactor = Math.Clamp(CanvasZoom.ScaleX * (me.Delta > 0 ? 1.1 : 0.9), 0.2, 5);
                CanvasZoom.ScaleX = zoomFactor;
                CanvasZoom.ScaleY = zoomFactor;
                // Debug.WriteLine(CanvasZoom.ScaleX);
                OnPropertyChanged(nameof(CanvasRender));
            }
        }

        private void ViewBoxMouseMoveHandler(object? e)
        {
            if (e is MouseEventArgs me)
            {
                if (me.Source is Panel panel)
                { 
                    Double x = me.GetPosition(panel).X;
                    Double y = me.GetPosition(panel).Y;
                    switch (_mouseStatus.status)
                    {
                        case MouseClickStatus.Panning:
                            CanvasPan.X -= _mouseStatus.poz.Item1 - x;
                            CanvasPan.Y -= _mouseStatus.poz.Item2 - y;
                            OnPropertyChanged(nameof(CanvasRender));
                            break;
                        default:
                            break;
                    }
                }
            }
        }

        #endregion

        #region PrivateMethods

        /// <summary>
        /// A játéktér elemeinek pozícióját és tartalmát frissítő metódus.
        /// </summary>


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
            OnPropertyChanged(nameof(RoadItems));
            OnPropertyChanged(nameof(MouseCursor));
        }

        #endregion

        #region Model Events

        private void Model_EntityCreated(Object? sender, EntityEventArgs e)
        {
            Entities.Add(new DrawableEntity(e.e));
            // Debug.WriteLine("Entity Created!");
        }

        #endregion
    }
}
