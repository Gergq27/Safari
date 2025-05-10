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
using CyberKnights_Szafari.Entities.Jeep;
using CyberKnights_Szafari.Entities.Landmarks;
using CyberKnights_Szafari.Roads;
using Newtonsoft.Json;
using System.Runtime.Serialization;
using CyberKnights_Szafari_Model.Model.Time;
using CyberKnights_Szafari_Model.Entities.Landmarks;

namespace CyberKnights_Szafari.Model
{
    /// <summary>
    /// The whole safari simulation model
    /// </summary>
    /// 
    [JsonObject(MemberSerialization.OptOut)]
    public class SafariModel : IAnimal, IJeep
    {

        #region Fields

        /// <summary>
        /// Az időzítő, amely a szimulációt vezérli.
        /// </summary>
        [JsonIgnore]
        private ISafariTimer _modelTimer;

        /// <summary>
        /// A látogatók érkezése óta eltelt tick-ek száma.
        /// </summary>
        [JsonProperty]
        private int _visitorArrivingThreshold = 0;

        /// <summary>
        /// Az az időpont, amikortól a játék megfelel a győzelmi feltételeknek.
        /// </summary>
        [JsonProperty]
        private TimeSpan _thresholdsGoodFromThisTime = TimeSpan.FromMinutes(0);

        /// <summary>
        /// Jelzi, hogy a játék megfelel-e a győzelmi feltételeknek.
        /// </summary>
        [JsonProperty]
        private Boolean _areWeAboveThreshold = false;

        #endregion

        #region Properties

        /// <summary>
        /// A játékos aktuális pénzmennyisége.
        /// </summary>
        [JsonProperty]
        public int Money { set; get; }

        /// <summary>
        /// A játékban eltelt idő.
        /// </summary>
        [JsonProperty]
        public TimeSpan Time { set; get; }

        /// <summary>
        /// A játékbeli napszak.
        /// </summary>
        [JsonProperty]
        public TimeOfDay TimeOfDay { set; get; }

        /// <summary>
        /// A szafariban található összes entitás listája.
        /// </summary>
        [JsonProperty]
        public List<Entity> Entities { private set; get; }

        /// <summary>
        /// A szafariban található összes landmark listája.
        /// </summary>
        [JsonProperty]
        public List<Landmark> Landmarks { private set; get; }

        /// <summary>
        /// A szafariban található összes állat listája.
        /// </summary>
        [JsonProperty]
        public List<Animal> Animals { private set; get; }

        /// <summary>
        /// A szafariban található összes út listája.
        /// </summary>
        [JsonProperty]
        public List<Road> Roads { private set; get; }

        /// <summary>
        /// A szafariban található összes jeep listája.
        /// </summary>
        [JsonProperty]
        public List<Jeep> Jeeps { private set; get; }

        /// <summary>
        /// A szafari park szélessége.
        /// </summary>
        [JsonProperty]
        public double ParkWidth { get; private set; }

        /// <summary>
        /// A szafari park magassága.
        /// </summary>
        [JsonProperty]
        public double ParkHeight { get; private set; }

        /// <summary>
        /// A parkolóban lévő jeepek száma.
        /// </summary>
        [JsonProperty]
        public int ParkingJeeps => Jeeps.Count(jeep => jeep.State == JeepState.Waiting);

        /// <summary>
        /// A látóhatár sugara, amely meghatározza, hogy az entitások milyen messzire látnak.
        /// </summary>
        [JsonProperty]
        public double ViewHorizonRadius { get; private set; } = 800;

        /// <summary>
        /// A szimulációban másodpercenkénti tick-ek száma.
        /// </summary>
        [JsonProperty]
        public double TickFrequency { get; private set; } = 60;

        /// <summary>
        /// A játék sebességének szorzója.
        /// </summary>
        [JsonProperty]
        public double GameSpeed { get; set; } = 5;

        /// <summary>
        /// Az egyes tick-ek között eltelt idő ezredmásodpercben.
        /// </summary>
        [JsonProperty]
        public double TickTimeElapsed => GameSpeed * 1000.0;

        /// <summary>
        /// A szafariban lévő látogatók száma.
        /// </summary>
        [JsonProperty]
        public int VisitorCount { get; private set; } = 0;

        /// <summary>
        /// A játék nehézségi szintje.
        /// </summary>
        [JsonProperty]
        public Difficulty Difficulty { get; set; } = Difficulty.Medium;
        #endregion

        #region Constructors

        [OnDeserialized]
        private void AfterLoad(StreamingContext ctx)
        {
            // 1) timer példány – egyelőre még nem indul
            _modelTimer = (ISafariTimer)ctx.Context ?? new SafariTimer();

            // 2) gyerekek visszakötése
            foreach (var animal in Animals) animal.ReAttach(this);
            foreach (var jeep in Jeeps) jeep.ReAttach(this);

            foreach (var e in Entities) e.IsVisible = true;

            // 2/a) ►► UI értesítése ◄◄  (EZ HIÁNYZOTT)
            foreach (var e in Entities)
                OnEntityCreated(e);        // vagy OnEntityUpdated(e);

            // 3) timer start
            _modelTimer.Tick += ModelTimer_Tick!;
            //_modelTimer.Start();

            // 4) egyéb UI-adatok
            OnTimeUpdated();
            TimeOfDay = TimeOfDayExtensions.GetTimeOfDay(Time);
            OnTimeOfTheDayChanged();

            Debug.WriteLine("SSS Animals: " + Animals.Count);
        }

        /// <summary>
        /// Létrehoz egy új <see cref="SafariModel"/> példányt.
        /// </summary>
        /// <param name="parkWidth">A szafari park szélessége.</param>
        /// <param name="parkHeight">A szafari park magassága.</param>
        /// <param name="money">A kezdő pénzmennyiség.</param>
        /// <param name="timer">Az időzítő, amely a szimulációt vezérli.</param>
        /// <param name="generateMap">Jelzi, hogy generáljon-e alapértelmezett térképet.</param>
        public SafariModel(double parkWidth, double parkHeight, int money, ISafariTimer timer, Boolean generateMap = false)
        {
            ParkHeight = parkHeight;
            ParkWidth = parkWidth;
            _modelTimer = timer;

            Money = money;
            Time = new(0, 0, 0, 0);
            Entities = [];
            Landmarks = [];
            Animals = [];
            Roads = [];
            Jeeps = [];

            if (generateMap)
            {
                MapGenerator mapGenerator = new MapGenerator(this);
                mapGenerator.GenerateMap();
            }

            TimeOfDay = TimeOfDayExtensions.GetTimeOfDay(Time); 
            if(_modelTimer!=null)
            {
                _modelTimer.Tick += ModelTimer_Tick!;
                //_modelTimer.Start();
            }
            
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

        public void AttachTimer(ISafariTimer timer)
        {
            _modelTimer = timer;
            _modelTimer.Tick += ModelTimer_Tick!;
            _modelTimer.Start();
        }

        private void ModelTimer_Tick(object sender, EventArgs e)
        {
            Time += TimeSpan.FromMilliseconds(TickTimeElapsed);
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

        private void CheckTimeOfTheDayChange()
        {
            TimeOfDay newTimeOfDay = TimeOfDayExtensions.GetTimeOfDay(Time);
            if (newTimeOfDay != TimeOfDay)
            {
                TimeOfDay = newTimeOfDay;
                OnTimeOfTheDayChanged();
            }
        }
        private void StopTimer()
        {
            _modelTimer.Stop();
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
            if (Herbivores.Count + Predators.Count == 0 && Time >= TimeSpan.FromSeconds(10000))
            {
                StopTimer();
                OnGameLost();

            }
            if (Money <= 100)
            {
                StopTimer();
                OnGameLost();

            }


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
                    StopTimer();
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
                    StopTimer();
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
                    StopTimer();
                    OnGameWon();

                }
            }
            return;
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
                    if (_visitorArrivingThreshold < 150) return;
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
            if (VisitorCount + maxDb > 10) maxDb = 10 - VisitorCount; //Ha már 10 látogató van, akkor nem érkezhet több
            Random random = new Random();
            int p = random.Next(0, 100);
            int db = random.Next(0, maxDb);
            if (db > 0) _visitorArrivingThreshold = 0; //Ha érkezett látogató, akkor újraindítjuk a számlálót    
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
            if (Jeeps.Count == 0) return;
            if (Roads.Count == 0) return;
            if (VisitorCount <= 0) return;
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
            OnJeepCountChanged();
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
            // A parkoló és a kapuk ellenőrzése
            // Parkoló
            if (50 < x && x < 170 && 120 < y && y < 430) return false;
            // Kapuk
            if (0 < x && x < 70 && 0 < y && y < 100) return false;
            if (ParkWidth - 70 < x && x < ParkWidth && ParkHeight - 100 < y && y < ParkHeight) return false;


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
            List<String> newAnimals = new List<String>();
            for (int i = 0; i < Animals.Count; i++)
            {
                newAnimals.Add(Animals[i].StepAnimal());
            }

            for (int j = 0; j < Animals.Count; j++)
            {
                if (j < newAnimals.Count - 1)
                {
                    String child = newAnimals[j];
                    CreateEntity(child, Animals[j].X, Animals[j].Y);
                }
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
                    e = new Water(x, y, 1000); break;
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
                case "lamp":
                    e = new Lamp(x, y); break;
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
        /// Entitást teszünk a parkba.
        /// </summary>
        public bool AddEntity(Entity e)
        {
            if (!IsValidPlantPlacement(e.X, e.Y, e)) return false;
            switch (e)
            {
                case Animal a:
                    Animals.Add(a); break;
                case Landmark a:
                    Landmarks.Add(a); break;
                default: break;
            }
            Entities.Add(e);
            OnEntityCreated(e);
            return true;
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
            if (e is Animal animal)
            {
                Animals.Remove(animal);
                OnEntityDeleted(animal);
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
            if (Jeeps.Count >= 5) return; //Maximum 5 jeep lehet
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
