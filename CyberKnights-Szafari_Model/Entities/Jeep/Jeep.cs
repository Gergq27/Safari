using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using CyberKnights_Szafari.Entities.Animals;
using CyberKnights_Szafari.Entities.Landmarks;
using CyberKnights_Szafari.Roads;
using Newtonsoft.Json;

namespace CyberKnights_Szafari.Entities.Jeep
{
    public class Jeep : Entity
    {

        protected Jeep() : base(0, 0, 25) { }

        public void ReAttach(IJeep model)
        {
            jeepInterfaceToModel = model;
        }



        [JsonProperty]
        private int roadPointId;
        [JsonProperty]
        private int roadId=-1;
        [JsonProperty]
        public int RoadId => roadId;
        [JsonProperty]
        public int RoadPointId => roadPointId;
        [JsonProperty]
        public override String Info => $"Jeep";

        [JsonProperty]
        public JeepState State { get; private set; } = new JeepState();
        [JsonProperty]
        public int CarriedVisitorCount { get; private set; } = 0;
        [JsonProperty]
        public List<Entity> SeenEntities { get; private set; } = new List<Entity>();
        [JsonProperty]
        IJeep jeepInterfaceToModel;

        #region Constructor
        public Jeep(IJeep jeepInterfaceToModel) : base(0, 0, 25)
        {
            State = JeepState.Waiting;
            roadPointId = 0;
            roadId = -1;
            IsVisible = false;
            this.jeepInterfaceToModel = jeepInterfaceToModel;
        }
        #endregion

        #region Public methods
        /// <summary>
        /// Ráteszi a jeepet egy útra, nulláz mindent kezdőértékre.
        /// </summary>
        public void SetRoad(int visitorCount, int roadId)
        {
            State = JeepState.MovingForward;
            CarriedVisitorCount = visitorCount;
            roadPointId = 0;
            X = jeepInterfaceToModel.Roads[roadId].Points[0].X;
            Y = jeepInterfaceToModel.Roads[roadId].Points[0].Y;
            this.roadId = roadId;
            IsVisible = true;
            SeenEntities.Clear();
        }
        /// <summary>
        /// Lépteti a jeepet.
        /// </summary>
        public void StepJeep()
        {
            if (State == JeepState.Waiting) return;

            Road aktRoad = jeepInterfaceToModel.Roads[roadId];
            //Mindig a roadPointId -> roadPointId+1 között megyünk, GameSpeed-nek megfelelően
            //Előre megyünk
            if (State == JeepState.MovingForward && roadPointId < aktRoad.Points.Count-1)
            {
                //Beállítjuk a következő pozíciót
                double distance = Math.Sqrt(Math.Pow(aktRoad.Points[roadPointId].X - aktRoad.Points[roadPointId + 1].X, 2) +
                    Math.Pow(aktRoad.Points[roadPointId].Y - aktRoad.Points[roadPointId + 1].Y, 2));
                X += (aktRoad.Points[roadPointId + 1].X - aktRoad.Points[roadPointId].X) / distance * jeepInterfaceToModel.GameSpeed;
                Y += (aktRoad.Points[roadPointId + 1].Y - aktRoad.Points[roadPointId].Y) / distance * jeepInterfaceToModel.GameSpeed;
                
                //Ha elértük a következő pontot, akkor lépünk egyet
                if (Math.Sqrt(Math.Pow(X - aktRoad.Points[roadPointId + 1].X, 2) + Math.Pow(Y - aktRoad.Points[roadPointId + 1].Y, 2)) <= jeepInterfaceToModel.GameSpeed)
                {
                    Angle = Math.Atan2(
                        aktRoad.Points[roadPointId + 1].Y - aktRoad.Points[roadPointId].Y,
                        aktRoad.Points[roadPointId + 1].X - aktRoad.Points[roadPointId].X
                    ) * 180 / Math.PI;
                    roadPointId++;
                    X = aktRoad.Points[roadPointId].X;
                    Y = aktRoad.Points[roadPointId].Y;
                }
                //Ha elértük a végpontot, akkor visszafelé megyünk
                if (roadPointId == aktRoad.Points.Count - 1)
                {
                    State = JeepState.MovingBackward;
                }
            }
            //Visszafelé megyünk
            else if (State == JeepState.MovingBackward && roadPointId > 0)
            {
                double distance = Math.Sqrt(Math.Pow(aktRoad.Points[roadPointId].X - aktRoad.Points[roadPointId - 1].X, 2) +
                    Math.Pow(aktRoad.Points[roadPointId].Y - aktRoad.Points[roadPointId - 1].Y, 2));
                X -= (aktRoad.Points[roadPointId].X - aktRoad.Points[roadPointId - 1].X) / distance * jeepInterfaceToModel.GameSpeed;
                Y -= (aktRoad.Points[roadPointId].Y - aktRoad.Points[roadPointId - 1].Y) / distance * jeepInterfaceToModel.GameSpeed;
                //Ha elértük a következő pontot, akkor lépünk egyet
                if (Math.Sqrt(Math.Pow(X - aktRoad.Points[roadPointId - 1].X, 2) + Math.Pow(Y - aktRoad.Points[roadPointId - 1].Y, 2)) <= jeepInterfaceToModel.GameSpeed)
                {
                    Angle = Math.Atan2(
                        aktRoad.Points[roadPointId - 1].Y - aktRoad.Points[roadPointId].Y,
                        aktRoad.Points[roadPointId - 1].X - aktRoad.Points[roadPointId].X
                    ) * 180 / Math.PI;
                    roadPointId--;
                    X = aktRoad.Points[roadPointId].X;
                    Y = aktRoad.Points[roadPointId].Y;
                }
                //Ha elértük a kezdőpontot, akkor megállunk
                if (roadPointId == 0)
                {
                    State = JeepState.Waiting;
                    roadId = -1;
                    roadPointId = 0;
                    IsVisible = false;
                    
                }
            }

            //DEBUG
            //Debug.WriteLine($"Jeep: {X:F2}, {Y:F2}, RoadPointId: {roadPointId}, RoadId: {roadId}, State: {State}");

            //Ha a jeep látómezejében van egy entity, akkor azt hozzáadjuk a látott entitásokhoz
            List<Entity> aktEntities = jeepInterfaceToModel.GetEntitiesInRadius(X, Y, jeepInterfaceToModel.ViewHorizonRadius);
            foreach (Entity entity in aktEntities)
            {
                if (!SeenEntities.Contains(entity))
                {
                    SeenEntities.Add(entity);
                    //A látott entitásonként kap is pénzt a parkigazgató
                    if (entity is Animal animal)
                    {
                        jeepInterfaceToModel.Money += (animal.Price/5)*CarriedVisitorCount;
                    }
                    else if (entity is Landmark landmark)
                    {
                        jeepInterfaceToModel.Money += (landmark.Price / 8) * CarriedVisitorCount;
                    }
                }
            }
        }
        #endregion
    }
}
