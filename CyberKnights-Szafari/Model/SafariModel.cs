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
using CyberKnights_Szafari.Model.Time;

namespace CyberKnights_Szafari.Model
{
    /// <summary>
    /// The whole safari simulation model
    /// </summary>
    public class SafariModel
    {

        #region Fields

        /// <summary>
        /// The width of the park ground.
        /// </summary>
        private double _parkWidth;

        /// <summary>
        /// The height of the park ground.
        /// </summary>
        private double _parkHeight;

        /// <summary>
        /// A modell timerje, amely a játék időzítésére szolgál.
        /// </summary>
        private DispatcherTimer _modelTimer = new DispatcherTimer();

        /// <summary>
        /// Annak a küszöbszámlálója, hogy az előző termelődés óta hány tick telt el.
        /// </summary>
        private int _visitorArrivingThreshold = 0;

        #endregion

        #region Properties

        /// <summary>
        /// Actual money of the safari. "tőke" property
        /// </summary>
        public int Money { private set; get; }

        /// <summary>
        /// Represents in-game time
        /// </summary>
        public TimeSpan Time { private set; get; }

        /// <summary>
        /// Represents the time of the day.
        /// </summary>
        public TimeOfDay TimeOfDay { private set; get; }

        /// <summary>
        /// List of all things in the Safari
        /// </summary>
        public List<Entity> Entities { private set; get; }
        public List<Landmark> Landmarks { private set; get; }
        public List<Animal> Animals { private set; get; }
        public List<Road.Road> Roads { private set; get; }
        public List<Jeep> Jeeps { private set; get; }

        /// <summary>
        /// The width of the park ground.
        /// </summary>
        public double ParkWidth { get { return _parkWidth; } }

        /// <summary>
        /// The height of the park ground.
        /// </summary>
        public double ParkHeight { get { return _parkHeight; } }

        /// <summary>
        /// Megadja hány tick esemény legyen másodpercenként
        /// </summary>
        public double TickFrequency { get; private set; } = 60;

        /// <summary>
        /// Megadja, hogy a játékbeli idő hányszor gyorsabban telik, mint a valós idő
        /// </summary>
        public double GameSpeed { get; private set; } = 300;

        /// <summary>
        /// Mennyi idő telt el két tick között ezredmásodpercben
        /// </summary>
        public double TickTimeElapsed => GameSpeed * 1000.0 / TickFrequency;

        /// <summary>
        /// A látogatók száma a parkban.
        /// </summary>
        public int VisitorCount { get; private set; } = 0;

        /// <summary>
        /// A park nehézségi szintje.
        /// </summary>
        public Difficulty Difficulty { get; private set; } = Difficulty.Easy;

        #endregion

        #region Constructors

        public SafariModel(double parkWidth, double parkHeight, int money)
        {
            _parkWidth = parkWidth;
            _parkHeight = parkHeight;

            Money = money;
            Time = new(0, 17, 50, 0);
            Entities = [];
            Landmarks = [];
            Animals = [];
            Roads = [];
            Jeeps = [];

            TimeOfDay = TimeOfDayExtensions.GetTimeOfDay(Time);

            _modelTimer.Interval = TimeSpan.FromMilliseconds(1000.0 / TickFrequency);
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

            Time += TimeSpan.FromMilliseconds(TickTimeElapsed);

            //Random time to start jeeps
            /*if (Roads.Count>0)
            {
                //Keresünk egy jeepet, amelyik még nem indult el
                foreach (Jeep jeep in Jeeps)
                {
                    if (jeep.State == JeepState.Waiting)
                    {
                        //Beállítjuk az útját random
                        Random random = new Random();
                        jeep.SetRoad(Roads[random.Next(0, Roads.Count)]);
                        break;
                    }
                }
            }
           
            //Move jeeps
            foreach (Jeep jeep in Jeeps)
            {
                jeep.StepJeep();
            }*/

            // Csak teszteléshez
            // Minden Állat random irányba mozog
            //Random r = new Random();
            //foreach(Entity entity in Entities)
            //{
            //    if (entity is Animal)
            //    {
            //        entity.X += r.NextDouble() * 20 - 10;
            //        entity.Y += r.NextDouble() * 20 - 10;
            //    }
            //}
           

            Debug.WriteLine("Tick: " + Time);

            CheckTimeOfTheDayChange();
            VisitorsArrive();
            JeepStart();
            JeepStep();
            

            OnTimeUpdated();
            //OnRoadUpdated();
        }

        private void CheckTimeOfTheDayChange()
        {
            TimeOfDay newTimeOfDay = TimeOfDayExtensions.GetTimeOfDay(Time);
            if (newTimeOfDay != TimeOfDay)
            {
                TimeOfDay = newTimeOfDay;
                OnTimeOfTheDayChanged();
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
                    if(_visitorArrivingThreshold < 20) return; 
                    probability = 10;
                    maxDb = 3;
                    break;
                case Difficulty.Medium:
                    if (_visitorArrivingThreshold < 30) return; 
                    probability = 5;
                    maxDb = 2;
                    break;
                case Difficulty.Hard:
                    if (_visitorArrivingThreshold < 50) return; 
                    probability = 4;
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
            //Egyáltalán ne mindig induljanak jeepek
            Random random = new Random();
            int p = random.Next(0, 100);
            if (p < 95) return; 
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
                    jeep.SetRoad(Roads[roadId], visitorCount);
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
            foreach (Road.Road road in Roads)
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
                    e = new Gazelle(x, y); break;
                case "lion":
                    e = new Lion(x, y); break;
                default:
                    Debug.WriteLine("Entity Not Found!: " + type);
                    break;
            }
            if (e == null) return;
            if (!IsValidPlantPlacement(x, y, e)) return;
            if (!IsEnoughMoney(e)) return;
            switch (e)
            {
                case Animal a:
                    Animals.Add(a); break;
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
        /// A model szerint ellenőrzni, hogy az adott út valid -e.
        /// </summary>
        /// <param name="road">A validálni kívánt út</param>
        public bool IsTheRoadValid(Road.Road road)
        {
            //Meg kell nézni, hogy elég hosszú-e egyáltalán
            if (road.Points.Count < 2)
            {
                Debug.WriteLine("The road is too short.");
                return false;
            }
            //A kezdete legyen a bejárat közelében, ami a (0,0) pont
            double threshold = _parkHeight / 10;
            if (Math.Sqrt(Math.Pow(road.Points[0].X, 2) + Math.Pow(road.Points[0].Y, 2)) > threshold)
            {
                Debug.WriteLine("The road is too far from the entrance.");
                return false;
            }
            //Az út vége legyen a jobb alsóban
            if (Math.Sqrt(Math.Pow(road.Points[road.Points.Count - 1].X - _parkWidth, 2) + Math.Pow(road.Points[road.Points.Count - 1].Y - _parkHeight, 2)) > threshold)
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
        public void AddRoad(Road.Road road)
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
                points.Add(new Point((int)_parkWidth, (int)_parkHeight));
                Roads.Add(new Road.Road(points));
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
            Money -= 100; OnMoneyUpdated();
            Jeep jeep = new Jeep();
            Jeeps.Add(jeep);
            Entities.Add(jeep);
            OnEntityCreated(jeep); OnEntityUpdated(jeep);
            OnJeepCountChanged();
        }

        #endregion
    }
}
