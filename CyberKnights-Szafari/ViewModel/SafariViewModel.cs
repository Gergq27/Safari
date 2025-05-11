using CommunityToolkit.Mvvm.Input;
using CyberKnights_Szafari.Model;
using CyberKnights_Szafari.Roads;
using CyberKnights_Szafari.Entities.Plants;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Diagnostics;
using System.Linq;
using System.Windows.Input;
using CyberKnights_Szafari.Model.SafariEventArgs;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows;
using Point = System.Drawing.Point;
using Color = System.Windows.Media.Color;
using CyberKnights_Szafari_Model.Model.Time;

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
        private List<Point> _actualRoadPoint = [];

        /// <summary>
        /// A kiválasztott entitás sprite-ja.
        /// </summary>
        private Sprite? _selectedSprite = null;

        /// <summary>
        /// A Canvas nagyításához
        /// </summary>
        private ScaleTransform _canvasZoom = new(2, 2);

        /// <summary>
        /// A Canvas mozgatásához
        /// </summary>
        private TranslateTransform _canvasPan = new();

        /// <summary>
        /// Átmenet a nappal és éjszaka között
        /// </summary>
        private Int32 _timeOfDayTransition = 0;

        /// <summary>
        /// A világítás rajzolásához
        /// </summary>
        private DrawingGroup _nightDrawingGroup { get; set; }

        /// <summary>
        /// A éjszakai háttér színe
        /// </summary>
        private SolidColorBrush _nightTransparency = new SolidColorBrush(Colors.Black);

        /// <summary>
        /// A világítás színe
        /// </summary>
        private RadialGradientBrush _lightingBrush = new RadialGradientBrush
        {
            Center = new System.Windows.Point(0.5, 0.5),
            RadiusX = 0.5,
            RadiusY = 0.5,
            GradientStops = {
                new GradientStop(Colors.White, 0),
                new GradientStop(System.Windows.Media.Color.FromArgb(175, 255, 255, 255), 0.8),
                new GradientStop(Colors.Transparent, 1)
            }

        };


        #endregion

        #region Properties for View

        public String DifficultyString => _model.Difficulty switch
        {
            Difficulty.Easy => "Könnyű",
            Difficulty.Medium => "Közepes",
            Difficulty.Hard => "Nehéz",
            _ => "Nehéz"
        };

        /// <summary>
        /// A jeepek száma
        /// </summary>
        public Int32 JeepCount => _model.Jeeps.Count;

        /// <summary>
        /// A látogatók száma.
        /// </summary>
        public Int32 VisitorCount => _model.VisitorCount;

        /// <summary>
        /// A játékban tárolt egységek.
        /// </summary>
        public ObservableCollection<Sprite> Sprites { get; set; } = [];

        /// <summary>
        /// Az utak listája.
        /// </summary>
        public ObservableCollection<RoadItem> RoadItems { get; set; } = [];

        /// <summary>
        /// Pénz
        /// </summary>
        public Int32 Money => _model.Money;

        /// <summary>
        /// Játékbeli idő
        /// </summary>
        public String GameTime => $"{_model.Time.Days + 1}. nap {_model.Time.Hours:D2}:{_model.Time.Minutes:D2} ×{_model.GameSpeed}";

        /// <summary>
        /// Nap vagy éjszaka
        /// </summary>
        public String IsNight => _model.TimeOfDay == TimeOfDay.Night ? "Visible" : "Hidden";

        /// <summary>
        /// A safari szélessége
        /// </summary>
        public Double ParkWidth => _model.ParkWidth;

        /// <summary>
        /// A safari magassága
        /// </summary>
        public Double ParkHeight => _model.ParkHeight;

        /// <summary>
        /// Cursor
        /// </summary>
        public Cursor MouseCursor => _mouseStatus.Cursor;

        public String InfoBarVisible => _selectedSprite != null ? "Visible" : "Hidden";

        public String InfoBarText => _selectedSprite != null ? _selectedSprite.Entity.Info : "Nincs Entitás kiválasztva!";

        public String Jeep1Parking => _model.ParkingJeeps >= 1 ? "Visible" : "Hidden";
        public String Jeep2Parking => _model.ParkingJeeps >= 2 ? "Visible" : "Hidden";
        public String Jeep3Parking => _model.ParkingJeeps >= 3 ? "Visible" : "Hidden";
        public String Jeep4Parking => _model.ParkingJeeps >= 4 ? "Visible" : "Hidden";
        public String Jeep5Parking => _model.ParkingJeeps >= 5 ? "Visible" : "Hidden";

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

        /// <summary>
        /// A világítás rajzolásához a canvasan
        /// </summary>
        public DrawingBrush CanvasOpacity { get; set; }
        public Sprite? SelectedSprite
        {
            get => _selectedSprite;
            set
            {
                _selectedSprite = value;
                OnPropertyChanged(nameof(SelectedSprite));
                UpdateInfoBar();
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

        /// <summary>
        /// Parancs a zoomoláshoz
        /// </summary>
        public ICommand ZoomCommand { get; set; }

        /// <summary>
        /// Parancs a játék sebességének megváltoztatásához
        /// </summary>
        public ICommand ChangeGameSpeedCommand { get; set; }

        /// <summary>
        /// Parancs a játék mentéséhez
        /// </summary>
        public ICommand SaveGameCommand { get; set; }

        /// <summary>
        /// Parancs a játék betöltéséhez
        /// </summary>
        public ICommand LoadGameCommand { get; set; }

        /// <summary>
        /// Parancs a jeep megvásárlásához
        /// </summary>
        public ICommand BuyJeepCommand { get; set; }
        public ICommand SelectSpriteCommand { get; set; }
        public ICommand DeleteSpriteSelection { get; set; }
        public ICommand SellCommand { get; set; }
        public ICommand NewGameCommand { get; set; }
        public ICommand ChangeDifficultyCommand { get; set; }


        #endregion

        #region Updates for UI

        /// <summary>
        /// Minden modelhez tartozó adatot frissít ami a GameMenun van
        /// </summary>
        private void UpdateGameMenu()
        {
            OnPropertyChanged(nameof(Money));
            OnPropertyChanged(nameof(GameTime));
            OnPropertyChanged(nameof(VisitorCount));
            OnPropertyChanged(nameof(JeepCount));
            OnPropertyChanged(nameof(DifficultyString));
        }

        /// <summary>
        /// Fríssiti minden Sprite helyzetét
        /// </summary>
        private void UpdateSpritesPosition()
        {
            foreach (Sprite s in Sprites) s.UpdatePosition();
        }

        private void UpdateSpritesLighting()
        {
            UpdateCanvasOpacity();
            foreach (Sprite s in Sprites) s.UpdateLighting();
        }

        private void UpdateCanvasOpacity()
        {
            Color c = _nightTransparency.Color;
            c.A = (Byte)((c.A + _timeOfDayTransition) % 256);
            _nightTransparency.Color = Color.FromArgb(c.A, c.R, c.G, c.B);
            if (c.A == 15 || c.A == 255) _timeOfDayTransition = 0;
        }

        private void UpdateMouseCursor()
        {
            OnPropertyChanged(nameof(MouseCursor));
        }

        private void UpdateCanvasRender()
        {
            OnPropertyChanged(nameof(CanvasRender));
        }

        /// <summary>
        /// Az út kirajzolásának frissítése a modell adatai alapján.
        /// </summary>
        private void CanvasRoadUpdate()
        {
            RoadItems.Clear();
            //Grid frissítése az utakkal
            for (Int32 i = 0; i < _model.Roads.Count; i++)
            {
                //Az út szakaszai
                for (Int32 j = 1; j < _model.Roads[i].Points.Count; j++)
                {
                    RoadItem roadItem = new RoadItem();
                    roadItem.X1 = _model.Roads[i].Points[j - 1].X;
                    roadItem.Y1 = _model.Roads[i].Points[j - 1].Y;
                    roadItem.X2 = _model.Roads[i].Points[j].X;
                    roadItem.Y2 = _model.Roads[i].Points[j].Y;
                    RoadItems.Add(roadItem);
                }
            }
            OnPropertyChanged(nameof(RoadItems));
        }

        private void JeepParkingUpdate()
        {
            OnPropertyChanged(nameof(Jeep1Parking));
            OnPropertyChanged(nameof(Jeep2Parking));
            OnPropertyChanged(nameof(Jeep3Parking));
            OnPropertyChanged(nameof(Jeep4Parking));
        }

        private void UpdateInfoBar()
        {
            OnPropertyChanged(nameof(InfoBarVisible));
            OnPropertyChanged(nameof(InfoBarText));
        }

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
            _model.EntityCreated += new EventHandler<EntityEventArgs>(Model_EntityCreated);
            _model.EntityUpdated += new EventHandler<EntityEventArgs>(Model_EntityUpdated);
            _model.EntityDeleted += new EventHandler<EntityEventArgs>(Model_EntityDeleted);
            _model.TimeUpdated += new EventHandler(Model_TimeUpdatedEventHandler);
            _model.MoneyUpdated += new EventHandler(Model_MoneyUpdatedEventHandler);
            _model.RoadUpdated += new EventHandler(Model_RoadUpdatedEventHandler);
            _model.TimeOfTheDayChanged += new EventHandler(Model_TimeOfTheDayChanged);
            _model.VisitorCountChanged += new EventHandler(Model_VisitorCountChangedEventHandler);
            _model.DifficultyChanged += new EventHandler(Model_DifficultyChangedEventHandler);
            _model.JeepCountChanged += new EventHandler(Model_JeepCountChangedEventHandler);



            //Commandok
            DrawRoadCommand = new RelayCommand(DrawRoadCommandHandler!);
            CreateEntityCommand = new RelayCommand<String?>(CreateEntityHandler!);
            CanvasMouseDownCommand = new RelayCommand<Object>(MouseDownHandler!);
            CanvasMouseUpCommand = new RelayCommand<Object>(MouseUpHandler!);
            CanvasMouseMoveCommand = new RelayCommand<Object>(MouseMoveHandler!);
            CanvasMouseWheelCommand = new RelayCommand<Object>(MouseWheelHandler!);
            DefaultZoomCommand = new RelayCommand(DefaultZoomHandler!);
            ZoomCommand = new RelayCommand<String?>(ZoomHandler!);
            ChangeGameSpeedCommand = new RelayCommand<String?>(ChangeGameSpeedHandler!);
            BuyJeepCommand = new RelayCommand(BuyJeepHandler!);
            SelectSpriteCommand = new RelayCommand<MouseButtonEventArgs>(SelectSpriteCommandHandler!);
            DeleteSpriteSelection = new RelayCommand(DeleteSpriteSelectionHandler!);
            SaveGameCommand = new RelayCommand(SaveGameCommandHandler!);
            LoadGameCommand = new RelayCommand(LoadGameCommandHandler!);
            NewGameCommand = new RelayCommand(NewGameCommandHandler!);
            SellCommand = new RelayCommand<Object>(SellHandler!);
            ChangeDifficultyCommand = new RelayCommand(ChangeDifficultyHandler!);

            // Entitások másolása
            foreach (var entity in _model.Entities) Sprites.Add(new Sprite(entity));

            _nightDrawingGroup = new DrawingGroup();

            // Background (Transparent)
            _nightDrawingGroup.Children.Add(new GeometryDrawing(
                _nightTransparency,
                null,
                new RectangleGeometry(new Rect(0, 0, _model.ParkWidth, _model.ParkHeight))
            ));

            foreach (Sprite sprite in Sprites)
                _nightDrawingGroup.Children.Add(new GeometryDrawing(
                    _lightingBrush,
                    null,
                    sprite.Light
                ));

            // Create the DrawingBrush
            CanvasOpacity = new DrawingBrush
            {
                Drawing = _nightDrawingGroup,
                Viewport = new Rect(0, 0, _model.ParkWidth, _model.ParkHeight),
                ViewportUnits = BrushMappingMode.Absolute,
                Viewbox = new Rect(0, 0, _model.ParkWidth, _model.ParkHeight),
                ViewboxUnits = BrushMappingMode.Absolute,
            };

            OnPropertyChanged(nameof(CanvasOpacity));

            //Frissítjük a nézetet
            CanvasRoadUpdate();
            UpdateGameMenu();
            UpdateMouseCursor();
            OnPropertyChanged(nameof(IsNight));
        }

        #endregion

        #region Events
        public event EventHandler? SaveGame;
        public event EventHandler? LoadGame;
        public event EventHandler? NewGame;

        private void OnSaveGame()
        {
            SaveGame?.Invoke(this, EventArgs.Empty);
        }
        private void OnLoadGame()
        {
            LoadGame?.Invoke(this, EventArgs.Empty);
        }

        private void OnNewGame()
        {
            NewGame?.Invoke(this, EventArgs.Empty);
        }
        #endregion

        #region Model Event Handlers

        private void Model_JeepCountChangedEventHandler(Object? sender, EventArgs e)
        {
            UpdateGameMenu();
        }
        private void Model_DifficultyChangedEventHandler(Object? sender, EventArgs e)
        {
            UpdateGameMenu();
        }
        private void Model_VisitorCountChangedEventHandler(Object? sender, EventArgs e)
        {
            UpdateGameMenu();
        }
        private void Model_TimeUpdatedEventHandler(Object? sender, EventArgs e)
        {
            UpdateGameMenu();
            UpdateSpritesPosition();
            JeepParkingUpdate();
            UpdateSpritesLighting();
            UpdateInfoBar();
        }

        private void Model_MoneyUpdatedEventHandler(Object? sender, EventArgs e)
        {
            UpdateGameMenu();
        }

        private void Model_RoadUpdatedEventHandler(Object? sender, EventArgs e)
        {
            CanvasRoadUpdate();
        }

        private void Model_EntityCreated(Object? sender, EntityEventArgs e)
        {
            Sprite s = new Sprite(e.Entity);
            Sprites.Add(s);
            _nightDrawingGroup.Children.Add(new GeometryDrawing(
                _lightingBrush,
                null,
                s.Light
            ));
        }


        private void Model_EntityUpdated(Object? sender, EntityEventArgs e)
        {
            Sprite s = Sprites.Single(s => s.Entity == e.Entity);
            s.RedrawSprite();
        }
        private void Model_EntityDeleted(Object? sender, EntityEventArgs e)
        {
            // Find the sprite that corresponds to the deleted entity.
            var spriteToRemove = Sprites.FirstOrDefault(s => s.Entity == e.Entity);
            if (spriteToRemove != null)
            {
                Sprites.Remove(spriteToRemove);
            }
        }

        private void Model_TimeOfTheDayChanged(Object? sender, EventArgs e)
        {
            Debug.WriteLine($"Time of the day changed!: {_model.TimeOfDay}");
            _timeOfDayTransition = _model.TimeOfDay == TimeOfDay.Night ? -1 : 1;
            OnPropertyChanged(nameof(IsNight));
            OnPropertyChanged(nameof(CanvasOpacity));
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
            UpdateMouseCursor();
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
            UpdateMouseCursor();
        }

        private void DefaultZoomHandler()
        {
            _canvasPan.X = _canvasPan.Y = 0;
            _canvasZoom.ScaleX = _canvasZoom.ScaleY = 2;
            UpdateCanvasRender();
        }

        private void ZoomHandler(String? direction)
        {
            Double zoomFactor = Math.Clamp(_canvasZoom.ScaleX * (direction == "in" ? 1.1 : 0.9), 0.2, 5);
            _canvasZoom.ScaleX = zoomFactor;
            _canvasZoom.ScaleY = zoomFactor;
            UpdateCanvasRender();
        }

        private void ChangeGameSpeedHandler(String? direction)
        {
            if (direction == "up") _model.GameSpeed++;
            else if (direction == "down") _model.GameSpeed--;
            else if (direction == "pause") _model.GameSpeed = _model.GameSpeed == 0 ? 4 : 0;

            _model.GameSpeed = Math.Clamp(_model.GameSpeed, 0, 25);
        }

        /// <summary>
        /// A jeep megvásárlásának parancs kezelője.
        /// </summary>
        private void BuyJeepHandler()
        {
            _model.BuyJeep();
        }

        private void SelectSpriteCommandHandler(MouseButtonEventArgs me)
        {
            
            Debug.WriteLine(me.Source);
            if ( me.Source is Image img)
            {
                if (img.DataContext is Sprite sprite)
                {
                    _selectedSprite = sprite;
                    SelectedSprite = sprite;
                    UpdateInfoBar();
                }
            }
            me.Handled = false;
        }
        private void DeleteSpriteSelectionHandler()
        {
            _selectedSprite = null;
            UpdateInfoBar();
        }

        private void SaveGameCommandHandler()
        {
            OnSaveGame();
        }
        private void LoadGameCommandHandler()
        {
            OnLoadGame();
        }
        private void NewGameCommandHandler()
        {
            OnNewGame();
        }

        /// <summary>
        /// Az állatok eladásának kezelője
        /// </summary>
        private void SellHandler(Object? parameter)
        {
            if (parameter is Sprite selectedSprite)
            {
                // Töröljük az állatot a modellből
                _model.DeleteEntity(selectedSprite.Entity);

                // Frissítjük a nézetet
                _selectedSprite = null;
                UpdateInfoBar();

                // Példa: Pénz hozzáadása az eladás után
                _model.Money += (selectedSprite.Entity.Price/2);

                MessageBox.Show($"Eladtad az állatot: {selectedSprite.Entity.Info}");
            }
            else
            {
                MessageBox.Show("Nincs kiválasztott állat az eladáshoz!");
            }
        }

        /// <summary>
        /// Játék nehézségét változtatja
        /// </summary>
        private void ChangeDifficultyHandler()
        {
            if (_model.Difficulty == Difficulty.Easy) _model.Difficulty = Difficulty.Medium;
            else if (_model.Difficulty == Difficulty.Medium) _model.Difficulty = Difficulty.Hard;
            else if (_model.Difficulty == Difficulty.Hard) _model.Difficulty = Difficulty.Easy;
        }

        #endregion

        #region Mouse Command Methods

        /// <summary>
        /// Az egér lenyomásának parancs kezelője.
        /// </summary>
        private void MouseDownHandler(Object e)
        {
            // Itt mindeféle egérkattintás kezelése történik
            // Az aktuális egérkattintáshoz tartoózó művelet szerint el kell ágazni, majd a megfelelőt végrehajtani

            if (e is MouseEventArgs me)
            {
                Canvas? canvas = null;
                if (me.Source is Canvas c) canvas = c;
                if (me.Source is Image img)
                {
                    if (img.Parent is Canvas can) canvas = can;
                }
                if (canvas == null) return;

                Double x = me.GetPosition(canvas).X;
                Double y = me.GetPosition(canvas).Y;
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

                UpdateMouseCursor();
            }
        }

        /// <summary>
        /// Az egér felengedésének parancs kezelője.
        /// </summary>
        private void MouseUpHandler(Object e)
        {
            if (e is MouseEventArgs me)
            {
                //Touchpad miatt ellenőrizni kell, hogy minkét gomb felengedve van-e
                //if (me.LeftButton != MouseButtonState.Released && me.RightButton != MouseButtonState.Released)
                //{
                //    return;
                //}

                switch (_mouseStatus.status)
                {
                    case MouseClickStatus.RoadMove:
                        //Most itt meg kellene nézni, az út két pontja között kb. egyenletes -e a távolság
                        for (Int32 i = 0; i < _actualRoadPoint.Count - 1; i++)
                        {
                            Double tav = Math.Sqrt(Math.Pow(_actualRoadPoint[i].X - _actualRoadPoint[i + 1].X, 2) + Math.Pow(_actualRoadPoint[i].Y - _actualRoadPoint[i + 1].Y, 2));
                            if (tav > 10)
                            {
                                //Kellene bele egyenletesen tenni még fiktív pontokat
                                Double dx = (_actualRoadPoint[i + 1].X - _actualRoadPoint[i].X);
                                Double dy = (_actualRoadPoint[i + 1].Y - _actualRoadPoint[i].Y);
                                Int32 db = (Int32)(tav / 10);
                                for (Int32 j = 1; j < db; j++)
                                {
                                    _actualRoadPoint.Insert(i + j, new Point((Int32)(_actualRoadPoint[i].X + j * dx / db), (Int32)(_actualRoadPoint[i].Y + j * dy / db)));
                                }
                            }
                        }


                        //Az út hozzáadása a modellhez
                        List<Point> roadPoints = [];
                        for (Int32 i = 0; i < _actualRoadPoint.Count; i++)
                        {
                            roadPoints.Add(new Point(_actualRoadPoint[i].X, _actualRoadPoint[i].Y));
                        }
                        //Most validálni kéne az utat, hogy az megfelelő-e
                        if (_model.IsTheRoadValid(new Road(roadPoints)))
                        {
                            _model.AddRoad(new Road(roadPoints));
                        }
                        //Az egérkattintás státuszának visszaállítása
                        _mouseStatus.status = MouseClickStatus.None;
                        //Az ideiglenes út törlése
                        _actualRoadPoint.Clear();
                        CanvasRoadUpdate();
                        break;
                    case MouseClickStatus.Panning:
                        _mouseStatus.status = MouseClickStatus.None;
                        UpdateMouseCursor();
                        break;
                    default:
                        break;
                }

                UpdateMouseCursor();
            }
        }

        /// <summary>
        /// Az egér mozgatásának parancs kezelője.
        /// </summary>
        private void MouseMoveHandler(Object e)
        {
            if (e is MouseEventArgs me)
            {
                if (me.Source is Canvas canvas)
                {
                    Double x = me.GetPosition(canvas).X;
                    Double y = me.GetPosition(canvas).Y;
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
                                UpdateMouseCursor();
                                return;
                            }
                            //Az út rajzolásának folytatása
                            MayAddPointToRoad(x, y);
                            break;
                        case MouseClickStatus.Panning:
                            _canvasPan.X -= _mouseStatus.poz.Item1 - x;
                            _canvasPan.Y -= _mouseStatus.poz.Item2 - y;
                            UpdateCanvasRender();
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
                        UpdateMouseCursor();
                    }
                }
            }
        }

        /// <summary>
        /// Az Egérgörgő esemény kelezelője
        /// </summary>
        /// <param name="e">Esemény</param>
        private void MouseWheelHandler(Object e)
        {
            if (e is MouseWheelEventArgs me)
            {
                Double zoomFactor = Math.Clamp(_canvasZoom.ScaleX * (me.Delta > 0 ? 1.1 : 0.9), 0.2, 5);
                _canvasZoom.ScaleX = zoomFactor;
                _canvasZoom.ScaleY = zoomFactor;
                UpdateCanvasRender();
            }
        }

        #endregion

        #region PrivateMethods

        /// <summary>
        /// Ez egy segéd arra, hogy csak megfelleő távolságnál messzebbi pontokat vegyünk fel az útba.
        /// Emellett pedig minden frissítésnél a kirajzolást is megoldja.
        /// </summary>
        private void MayAddPointToRoad(Double x, Double y)
        {
            //Ha üres, akkor biztosan bele kell tenni
            if (_actualRoadPoint.Count == 0) { _actualRoadPoint.Add(new Point((Int32)x, (Int32)y)); return; }
            //Megnézzük az utolsó pontot: ha mondjuk egy küszöbértéknél messzebb van, akkor beletesszük
            Double tavKuszob = 2;
            if (Math.Sqrt(Math.Pow(_actualRoadPoint.Last().X - x, 2) + Math.Pow(_actualRoadPoint.Last().Y - y, 2)) > tavKuszob)
            {
                _actualRoadPoint.Add(new Point((Int32)x, (Int32)y));

                //Itt pedig a kirajzolást oldjuk meg
                //Elő kell állítani a RoadItemeket -> megoldja az, ha egyszer a modellben lévőket újrateszem
                CanvasRoadUpdate();
                //Majd most ezekből egy RoadItem listát kell csinálni
                //Az út szakaszai
                for (Int32 j = 1; j < _actualRoadPoint.Count; j++)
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
    }
}
