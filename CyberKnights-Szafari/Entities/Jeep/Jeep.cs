using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CyberKnights_Szafari.Road;

namespace CyberKnights_Szafari.Entities.Jeep
{
    public class Jeep : Entity
    {
        #region Fields
        private JeepState _state;
        private int roadPointId;
        private Road.Road?_road;
        #endregion

        #region Properties
        public JeepState State { get { return _state; } }
        public new double X
        {
            get
            {
                if (_road == null)
                {
                    return 0;
                }
                if (roadPointId < _road.Points.Count)
                {
                    return _road.Points[roadPointId].X;
                }
                else
                {
                    return _road.Points[roadPointId%_road.Points.Count].X;
                }
            }
        }
        public new double Y
        {
            get
            {
                if (_road == null)
                {
                    return 0;
                }
                if (roadPointId < _road.Points.Count)
                {
                    return _road.Points[roadPointId].Y;
                }
                else
                {
                    return _road.Points[roadPointId % _road.Points.Count].Y;
                }
            }
        }
        public int Degree
        {
            get {
                return 0;
            }
            /*get
            {
                if (_road == null)
                {
                    return 0;
                }
                if (roadPointId < _road.Points.Count - 1)
                {
                    return (int)(Math.Atan2(_road.Points[roadPointId + 1].Y - _road.Points[roadPointId].Y, _road.Points[roadPointId + 1].X - _road.Points[roadPointId].X) * 180 / Math.PI);
                }
                else
                {
                    return (int)(Math.Atan2(_road.Points[0].Y - _road.Points[roadPointId].Y, _road.Points[0].X - _road.Points[roadPointId].X) * 180 / Math.PI);
                }
            }*/
        }
        #endregion

        #region Constructor
        public Jeep() : base(50, 50, 25)
        {
            _state = JeepState.Waiting;
            roadPointId = 0;
        }
        #endregion

        #region Public methods
        public void SetRoad(Road.Road road)
        {
            _road = road;
            roadPointId = 0;
            _state = JeepState.Moving;
        }
        public void StepJeep()
        {
            if (_road == null)
            {
                return;
            }

            ///DEGUB
            Debug.WriteLine("Jeep" + roadPointId + " " + X + " " + Y + " " + Degree);

            if (_state == JeepState.Moving)
            {
                if (roadPointId < _road.Points.Count * 2)
                {
                    roadPointId++;
                }
                else
                {
                    roadPointId = 0;
                    _state = JeepState.Waiting;

                }

            }
        }
        #endregion
    }
}
