using CyberKnights_Szafari.Entities.Animals;
using CyberKnights_Szafari.Entities.Plants;
using CyberKnights_Szafari.Entities;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CyberKnights_Szafari.Model.SafariEventArgs;
using System.Windows.Threading;
using CyberKnights_Szafari.Entities.Jeep;
using CyberKnights_Szafari.Entities.Landmarks;
using CyberKnights_Szafari.Roads;

namespace CyberKnights_Szafari.Model
{
    /// <summary>
    /// The whole safari simulation model
    /// </summary>
    public class SafariModel : IAnimal, IJeep
    {
        //CItest

        #region Fields
        private ISafariTimer _modelTimer;

        /// <summary>
        /// Mennyi idő telt el a legutóbbi napszakváltozás óta
        /// </summary>
        private TimeSpan _lastTimeOfTheDayChange;

        /// <summary>
        /// Annak a küszöbszámlálója, hogy az előző termelődés óta hány tick telt el.
        /// </summary>
        private int _visitorArrivingThreshold = 0;

        /// <summary>
        /// Ettől az időponttól kezdve a küszöbértékek felett vagyunk
        /// </summary>
        private TimeSpan _thresholdsGoodFromThisTime = TimeSpan.FromMinutes(0);
        private Boolean _areWeAboveThreshold = false;

        #endregion

        #region Properties
        public int Money { set; get; }

        /// <summary>
        /// Represents in-game, ellapsed time
        /// </summary>
        public TimeSpan Time { private set; get; }

        /// <summary>
        /// List of all things in the Safari
        /// </summary>
        public List<Entity> Entities { private set; get; }
        public List<Landmark> Landmarks { private set; get; }
        public List<Herbivore> Herbivores { private set; get; }
        public List<Predator> Predators { private set; get; }
        public List<Road> Roads { private set; get; }
        public List<Jeep> Jeeps { private set; get; }
        public double ParkWidth { get; private set; }
        public double ParkHeight { get; private set; }

        /// <summary>
        /// A látóhatár sugara. Ez a távolság, ameddig a dolgok látnak.
        /// </summary>
        public double ViewHorizonRadius { get; private set; } = 800;

        /// <summary>
        /// Megadja, hogy hányat kell lépni tickenként.
        /// </summary>
        public double GameSpeed { get; set; } = 5;

        public int VisitorCount { get; private set; } = 0;

        public Difficulty Difficulty { get; set; } = Difficulty.Medium;
        #endregion

        #region Constructors
        public SafariModel(double parkWidth, double parkHeight, int money, ISafariTimer timer)
        {
            ParkHeight = parkHeight;
            ParkWidth = parkWidth;
            _modelTimer = timer;

            Money = money;
            Time = new(0);
            Entities = [];
            Landmarks = [];
            Herbivores = [];
            Predators = [];
            Roads = [];
            Jeeps = [];

            _modelTimer.Tick += ModelTimer_Tick!;
            _modelTimer.Start();
        }

        #endregion

        #region Events

        public event EventHandler? TimeUpdated;
        public event EventHandler? MoneyUpdated;
        public event EventHandler? GameWonEvent;
        public event EventHandler? GameLostEvent;
        public event EventHandler<EntityEventArgs>? EntityCreated;
        public event EventHandler<EntityEventArgs>? EntityUpdated;
        public event EventHandler<EntityEventArgs>? EntityDeleted;
        public event EventHandler? RoadUpdated;
        public event EventHandler? TimeOfTheDayChanged;
        public event EventHandler? VisitorCountChanged;
        public event EventHandler? DifficultyChanged;
        public event EventHandler? JeepCountChanged;
        #endregion

        #region Private methods
        private void ModelTimer_Tick(object sender, EventArgs e)
        {

            Time += TimeSpan.FromSeconds(1.0 * GameSpeed);

            //Napszakok
            CheckTimeOfTheDayChange();

            //Látogatók
            VisitorsArrive();

            //Jeep logika
            JeepStart();
            JeepStep();

            //Animal logika
            StepAnimals();

            //Az elfogyott landmarkokat töröljük
            DeleteEmptyLandmarks();

            OnTimeUpdated();

            //Ellenőrizzük, hogy a játék véget ért-e
            CheckGameEnd();
        }

        private Int32 CheckGameEnd()
        {
            if (Herbivores.Count + Predators.Count == 0 && Time >= TimeSpan.FromDays(5)) return 0;
            if (Money <= 100) return 0;
            if (Difficulty == Difficulty.Easy)
            {
                if(Herbivores.Count  >= 10 && Predators.Count >= 10 && VisitorCount >= 7 && Money >= 3000)
                {
                    if (!_areWeAboveThreshold)
                    {
                        _thresholdsGoodFromThisTime = Time;
                        _areWeAboveThreshold = true;
                    }
                }
                else
                {
                    _areWeAboveThreshold = false;
                }
                if(Time - _thresholdsGoodFromThisTime >= TimeSpan.FromDays(90) && _areWeAboveThreshold)
                {
                    return 1;
                }
            }
            else if (Difficulty == Difficulty.Medium)
            {
                if (Herbivores.Count >= 15 && Predators.Count >= 15 && VisitorCount >= 8 && Money >= 6000)
                {
                    if (!_areWeAboveThreshold)
                    {
                        _thresholdsGoodFromThisTime = Time;
                        _areWeAboveThreshold = true;
                    }
                }
                else
                {
                    _areWeAboveThreshold = false;
                }
                if (Time - _thresholdsGoodFromThisTime >= TimeSpan.FromDays(180) && _areWeAboveThreshold)
                {
                    return 1;
                }
            }
            else if (Difficulty == Difficulty.Hard) 
            {
                if (Herbivores.Count >= 20 && Predators.Count >= 20 && VisitorCount >= 9 && Money >= 12000)
                {
                    if (!_areWeAboveThreshold)
                    {
                        _thresholdsGoodFromThisTime = Time;
                        _areWeAboveThreshold = true;
                    }
                }
                else
                {
                    _areWeAboveThreshold = false;
                }
                if (Time - _thresholdsGoodFromThisTime >= TimeSpan.FromDays(360) && _areWeAboveThreshold)
                {
                    return 1;
                }
            }
            return 2;
        }

        private void CheckTimeOfTheDayChange()
        {
            // Például 33 másodpercenként változik a napszak
            TimeSpan interval = TimeSpan.FromMilliseconds(20000);

            if (Time - _lastTimeOfTheDayChange >= interval)
            {
                OnTimeOfTheDayChanged();
                _lastTimeOfTheDayChange = Time;
            }
        }
        public void OnEntityCreated(Entity e)
        {
            EntityCreated?.Invoke(this, new EntityEventArgs(e));
        }
        public void OnEntityUpdated(Entity e)
        {
            EntityUpdated?.Invoke(this, new EntityEventArgs(e));
        }
        public void OnEntityDeleted(Entity e)
        {
            EntityDeleted?.Invoke(this, new EntityEventArgs(e));
        }
        private void OnGameWon()
        {
            GameWonEvent?.Invoke(this, EventArgs.Empty);
        }
        private void OnGameLost()
        {
            GameLostEvent?.Invoke(this, EventArgs.Empty);
        }
        private void OnTimeUpdated()
        {
            TimeUpdated?.Invoke(this, EventArgs.Empty);
        }
        private void OnMoneyUpdated()
        {
            MoneyUpdated?.Invoke(this, EventArgs.Empty);
        }
        private void OnRoadUpdated()
        {
            RoadUpdated?.Invoke(this, EventArgs.Empty);
        }
        private void OnTimeOfTheDayChanged()
        {
            TimeOfTheDayChanged?.Invoke(this, EventArgs.Empty);
        }
        private void OnVisitorCountChanged()
        {
            VisitorCountChanged?.Invoke(this, EventArgs.Empty);
        }
        private void OnDifficultyChanged()
        {
            DifficultyChanged?.Invoke(this, EventArgs.Empty);
        }

        private void OnJeepCountChanged()
        {
            JeepCountChanged?.Invoke(this, EventArgs.Empty);
        }
        /// <summary>
        /// Ellenőrzi, hogy a játék véget ért-, majd kiadja a megfelelő eseményt.
        /// </summary>
        private void CheckGameEnd()
        {
            List<Herbivore> Herbivores = new List<Herbivore>();
            List<Predator> Predators = new List<Predator>();
            foreach (Animal animal in Animals)
            {
                if (animal is Herbivore herbivore)
                {
                    Herbivores.Add(herbivore);
                }
                else if (animal is Predator predator)
                {
                    Predators.Add(predator);
                }
            }
            if (Herbivores.Count + Predators.Count == 0 && Time >= TimeSpan.FromDays(5)) OnGameLost();
            if (Money <= 100) OnGameLost();
            if (Difficulty == Difficulty.Easy)
            {
                if (Herbivores.Count >= 10 && Predators.Count >= 10 && VisitorCount >= 7 && Money >= 3000)
                {
                    if (!_areWeAboveThreshold)
                    {
                        _thresholdsGoodFromThisTime = Time;
                        _areWeAboveThreshold = true;
                    }
                }
                else
                {
                    _areWeAboveThreshold = false;
                }
                if (Time - _thresholdsGoodFromThisTime >= TimeSpan.FromDays(90) && _areWeAboveThreshold)
                {
                    OnGameWon();
                }
            }
            else if (Difficulty == Difficulty.Medium)
            {
                if (Herbivores.Count >= 15 && Predators.Count >= 15 && VisitorCount >= 8 && Money >= 6000)
                {
                    if (!_areWeAboveThreshold)
                    {
                        _thresholdsGoodFromThisTime = Time;
                        _areWeAboveThreshold = true;
                    }
                }
                else
                {
                    _areWeAboveThreshold = false;
                }
                if (Time - _thresholdsGoodFromThisTime >= TimeSpan.FromDays(180) && _areWeAboveThreshold)
                {
                    OnGameWon();
                }
            }
            else if (Difficulty == Difficulty.Hard)
            {
                if (Herbivores.Count >= 20 && Predators.Count >= 20 && VisitorCount >= 9 && Money >= 12000)
                {
                    if (!_areWeAboveThreshold)
                    {
                        _thresholdsGoodFromThisTime = Time;
                        _areWeAboveThreshold = true;
                    }
                }
                else
                {
                    _areWeAboveThreshold = false;
                }
                if (Time - _thresholdsGoodFromThisTime >= TimeSpan.FromDays(360) && _areWeAboveThreshold)
                {
                    OnGameWon();
                }
            }
            return;
        }


        private void OnGameWon()
        {
            GameWonEvent?.Invoke(this, EventArgs.Empty);
        }

        private void OnGameLost()
        {
            GameLostEvent?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// A látogatók érkezését szimulálja, a nehézségi szint függvényében.
        /// </summary>
        private void VisitorsArrive()
        {
            _visitorArrivingThreshold++;
            if (VisitorCount >= 10) return; //Ha már 10 látogató van, akkor nem érkezhet több
            int probability = 0; //Annak a valószínűsége, hogy ebben a lépésben érkezik látogató
            int maxDb = 0; //A maximális látogatószám, ami érkezhet
            switch (Difficulty)
            {
                case Difficulty.Easy:
                    if(_visitorArrivingThreshold < 150) return; 
                    probability = 95;
                    maxDb = 3;
                    break;
                case Difficulty.Medium:
                    if (_visitorArrivingThreshold < 175) return; 
                    probability = 90;
                    maxDb = 2;
                    break;
                case Difficulty.Hard:
                    if (_visitorArrivingThreshold < 200) return; 
                    probability = 80;
                    maxDb = 1;
                    break;
                default:
                    break;
            }
            if(VisitorCount+ maxDb > 10) maxDb = 10 - VisitorCount; //Ha már 10 látogató van, akkor nem érkezhet több
            Random random = new Random();
            int p = random.Next(0, 100);
            int db = random.Next(0, maxDb);
            if(db > 0) _visitorArrivingThreshold = 0; //Ha érkezett látogató, akkor újraindítjuk a számlálót    
            if (p < probability)
            {
                VisitorCount += db;
                OnVisitorCountChanged();
            }
        }

        /// <summary>
        /// Lehetséges, hogy elindít egy jeepet.
        /// </summary>
        private void JeepStart()
        {
            if(Jeeps.Count == 0) return;
            if(Roads.Count == 0) return;
            if(VisitorCount <= 0) return; 
            //Keresünk egy jeepet, amelyik még nem indult el
            foreach (Jeep jeep in Jeeps)
            {
                if (jeep.State == JeepState.Waiting)
                {
                    //Beállítjuk az útját és a látogatók számát
                    Random r = new Random();
                    int roadId = r.Next(0, Roads.Count);
                    int visitorCount = r.Next(1, Math.Min(VisitorCount, 4));
                    jeep.SetRoad(visitorCount, roadId);
                    VisitorCount -= visitorCount;
                    break;
                }
            }

        }
        /// <summary>
        /// Lépteti a jeepeket.
        /// </summary>
        private void JeepStep()
        {
            //Move jeeps
            foreach (Jeep jeep in Jeeps)
            {
                jeep.StepJeep();
            }
        }


        /// <summary>
        /// Megnézi, hogy a lehelyezés valid-e.
        /// </summary>
        private bool IsValidPlantPlacement(Double x, Double y, Entity e)
        {
            int r = e.Radius;
            //Landmarkra nem lehet tenni semmit
            foreach (Landmark landmark in Landmarks)
            {
                int r1 = landmark.Radius;

                if (Math.Sqrt((landmark.X - x) * (landmark.X - x) + (landmark.Y - y) * (landmark.Y - y)) <= r + r1)
                {
                    return false;
                }
            }
            //Útra szintné nem lehet tenni
            foreach (Road road in Roads)
            {
                foreach (Point point in road.Points)
                {
                    if (Math.Sqrt((point.X - x) * (point.X - x) + (point.Y - y) * (point.Y - y)) <= r)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// Megnézi, hogy a vásárlásra van e elég pénzünk.
        /// </summary>
        private bool IsEnoughMoney(Entity e)
        {
            if (e.Price > Money) return false;
            Money -= e.Price;
            OnMoneyUpdated();
            return true;
        }

        /// <summary>
        /// Megkeresi az összes entitást a megadott körön belül. Ez a körbenézés segédeljárása.
        /// </summary>
        public List<Entity> GetEntitiesInRadius(double x, double y, double radius)
        {
            List<Entity> entities = new List<Entity>();
            foreach (Entity entity in Entities)
            {
                if (Math.Sqrt((entity.X - x) * (entity.X - x) + (entity.Y - y) * (entity.Y - y)) <= radius)
                {
                    entities.Add(entity);
                }
            }
            return entities;
        }

        /// <summary>
        /// Lépteti az összes állatot.
        /// </summary>
        private void StepAnimals()
        {
            for(int i = 0; i < Herbivores.Count; i++)
            {
                Herbivores[i].StepAnimal();
            }
            for (int i = 0; i < Predators.Count; i++)
            {
                Predators[i].StepAnimal();
            }
        }

        /// <summary>
        /// Kitörtli a modellból azokat a landmarkokat, amik már nem élnek (kifogytak).
        /// </summary>
        private void DeleteEmptyLandmarks()
        {
            List<Landmark> landmarksToDelete = new List<Landmark>();
            foreach (Landmark landmark in Landmarks)
            {
                if (landmark is Water water && water.GetLevel() <= 0)
                {
                    landmarksToDelete.Add(landmark);
                }
                else if (landmark is Plant plant && plant.GetLevel() <= 0)
                {
                    landmarksToDelete.Add(landmark);
                }
            }
            foreach (Landmark landmark1 in landmarksToDelete)
            {
                DeleteEntity(landmark1);
            }
        }


        #endregion

        #region Public methods



        /// <summary>
        /// Létrehoz egy új entitást a megadott típus alapján.
        /// </summary>
        public void CreateEntity(String? type, Double x, Double y)
        {
            if (type == null) return;

            Entity? e = null;
            switch (type)
            {
                case "grass":
                    e = new Grass(x, y); break;
                case "flower":
                    e = new Flower(x, y); break;
                case "bush":
                    e = new Bush(x, y); break;
                case "water":
                    e = new Water(x, y, 100); break;
                case "tree":
                    e = new Tree(x, y); break;
                case "gazelle":
                    e = new Gazelle(x, y, this); break;
                case "lion":
                    e = new Lion(x, y, this); break;
                case "zebra":
                    e = new Zebra(x, y, this); break;
                case "leopard":
                    e = new Leopard(x, y, this); break;
                default:
                    Debug.WriteLine("Entity Not Found!: " + type);
                    break;
            }
            if (e == null) return;
            if (!IsValidPlantPlacement(x, y, e)) return;
            if (!IsEnoughMoney(e)) return;
            switch (e)
            {
                case Herbivore a:
                    Herbivores.Add(a); break;
                case Predator a:
                    Predators.Add(a); break;
                case Landmark a:
                    Landmarks.Add(a); break;
                default: break;
            }
            if (e != null)
            {
                Entities.Add(e);
                OnEntityCreated(e);
            }
        }

        /// <summary>
        /// Kitörli az entitást a parkból.
        /// </summary>
        public void DeleteEntity(Entity e)
        {
            if (e == null) return;
            if (Entities.Contains(e))
            {
                Entities.Remove(e);
                OnEntityDeleted(e);
            }
            if (e is Herbivore herbivore)
            {
                Herbivores.Remove(herbivore);
                OnEntityDeleted(herbivore);
            }
            else if (e is Predator predator)
            {
                Predators.Remove(predator);
                OnEntityDeleted(predator);
            }
            else if (e is Landmark landmark)
            {
                Landmarks.Remove(landmark);
                OnEntityDeleted(landmark);
            }
        }

        /// <summary>
        /// A model szerint ellenőrzni, hogy az adott út valid -e.
        /// </summary>
        /// <param name="road">A validálni kívánt út</param>
        public bool IsTheRoadValid(Road road)
        {
            //Meg kell nézni, hogy elég hosszú-e egyáltalán
            if (road.Points.Count < 2)
            {
                Debug.WriteLine("The road is too short.");
                return false;
            }
            //A kezdete legyen a bejárat közelében, ami a (0,0) pont
            double threshold = ParkHeight / 10;
            if (Math.Sqrt(Math.Pow(road.Points[0].X, 2) + Math.Pow(road.Points[0].Y, 2)) > threshold)
            {
                Debug.WriteLine("The road is too far from the entrance.");
                return false;
            }
            //Az út vége legyen a jobb alsóban
            if (Math.Sqrt(Math.Pow(road.Points[road.Points.Count - 1].X - ParkWidth, 2) + Math.Pow(road.Points[road.Points.Count - 1].Y - ParkHeight, 2)) > threshold)
            {
                Debug.WriteLine("The road is too far from the exit.");
                return false;
            }
            //Nem metszhet össze semmilyen landmarkkal
            foreach (Landmark landmark in Landmarks)
            {
                //Végigmegyünk az út pontjain, és megnézzük, hogy metszik-e az adott park elemet (X,Y,radius)
                foreach (Point p in road.Points)
                {
                    double tav = Math.Sqrt((landmark.X - p.X) * (landmark.X - p.X) + (landmark.Y - p.Y) * (landmark.Y - p.Y));


                    if (tav < landmark.Radius) { Debug.WriteLine("The road intersects with a landmark."); return false; }
                }
            }
            return true;
        }
        /// <summary>
        /// Út hozzáadása a parkhoz.
        /// </summary>
        /// <param name="road">A hozzáadni kívánt út.</param>
        public void AddRoad(Road road)
        {
            if (Money < 100) return;
            Debug.WriteLine("Adding road");
            Debug.WriteLine(IsTheRoadValid(road));
            if (IsTheRoadValid(road))
            {
                Money -= 100; OnMoneyUpdated();

                List<Point> points = new List<Point>();
                points.Add(new Point(0, 0));
                for (int i = 0; i < road.Points.Count; i++)
                {
                    points.Add(road.Points[i]);
                }
                points.Add(new Point((int)ParkWidth, (int)ParkHeight));
                Roads.Add(new Road(points));
            }
            else
            {
                throw new ArgumentException("The road is not valid.");
            }
            OnRoadUpdated();
        }

        /// <summary>
        /// Hozzáad egy új jeepet a parkhoz.
        /// </summary>
        public void BuyJeep()
        {
            if (Money < 100) return;
            if(Jeeps.Count >= 5) return; //Maximum 5 jeep lehet
            Money -= 100; OnMoneyUpdated();
            Jeep jeep = new Jeep(this);
            Jeeps.Add(jeep);
            Entities.Add(jeep);
            OnEntityCreated(jeep); OnEntityUpdated(jeep);
            OnJeepCountChanged();
        }

        #endregion
    }
}
