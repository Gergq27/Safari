using CyberKnights_Szafari.Model;
using CyberKnights_Szafari.Roads;
using CyberKnights_Szafari_Model.Model.Time;
using CyberKnights_Szafari_Model.Persistence;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

namespace SafariTest
{
    [TestClass]
    public class SafariPersistenceTests
    {
        private const string TempFileName = "test_safari.json";

        [TestMethod]
        public void SaveAndLoad_ShouldPreserveModelState()
        {
            // Arrange
            var timer = new MockSafariTimer();
            var originalModel = new SafariModel(2000, 2000, 3000, timer, true)
            {
                Money = 5000,
                Time = TimeSpan.FromHours(10),
                TimeOfDay = TimeOfDay.Daytime,
                Difficulty = Difficulty.Medium
            };

            // Add entities
            originalModel.CreateEntity("gazelle", 100, 100);
            originalModel.CreateEntity("lion", 200, 200);
            originalModel.CreateEntity("water", 300, 300);
            originalModel.BuyJeep();

            // Act
            SafariPersistence.Save(TempFileName, originalModel);
            var loadedModel = SafariPersistence.Load(TempFileName, timer);

            // Assert
            Assert.AreEqual(originalModel.Money, loadedModel.Money, "Money should be preserved.");
            Assert.AreEqual(originalModel.Time, loadedModel.Time, "Time should be preserved.");
            Assert.AreEqual(originalModel.TimeOfDay, loadedModel.TimeOfDay, "TimeOfDay should be preserved.");
            Assert.AreEqual(originalModel.Difficulty, loadedModel.Difficulty, "Difficulty should be preserved.");
            Assert.AreEqual(originalModel.ParkWidth, loadedModel.ParkWidth, "ParkWidth should be preserved.");
            Assert.AreEqual(originalModel.ParkHeight, loadedModel.ParkHeight, "ParkHeight should be preserved.");

            // Check entities
            Assert.AreEqual(originalModel.Entities.Count, loadedModel.Entities.Count, "Entities count should be preserved.");
            Assert.AreEqual(originalModel.Animals.Count, loadedModel.Animals.Count, "Animals count should be preserved.");
            Assert.AreEqual(originalModel.Landmarks.Count, loadedModel.Landmarks.Count, "Landmarks count should be preserved.");
            Assert.AreEqual(originalModel.Roads.Count, loadedModel.Roads.Count, "Roads count should be preserved.");
            Assert.AreEqual(originalModel.Jeeps.Count, loadedModel.Jeeps.Count, "Jeeps count should be preserved.");

            // Check specific entity properties
            var originalGazelle = originalModel.Animals[0];
            var loadedGazelle = loadedModel.Animals[0];
            Assert.AreEqual(originalGazelle.X, loadedGazelle.X, "Animal X coordinate should be preserved.");
            Assert.AreEqual(originalGazelle.Y, loadedGazelle.Y, "Animal Y coordinate should be preserved.");

        }

        [TestCleanup]
        public void Cleanup()
        {
            // Töröljük az ideiglenes fájlt, ha létezik
            if (File.Exists(TempFileName))
            {
                File.Delete(TempFileName);
            }
        }
    }

    // Mock SafariTimer for testing
    public class MockSafariTimer : ISafariTimer
    {
        public event EventHandler Tick;

        public void Start() { }
        public void Stop() { }
    }
}
