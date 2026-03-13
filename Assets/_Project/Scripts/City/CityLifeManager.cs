using System.Collections.Generic;
using UnityEngine;
using IronDome.Core;

namespace IronDome.City
{
    public class CityLifeManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private List<CitizenController> citizens = new();
        [SerializeField] private List<VehicleController> vehicles = new();

        private void OnEnable()
        {
            GameEvents.OnGameStateChanged += HandleGameStateChanged;
            GameEvents.OnAlertStarted += HandleAlertStarted;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStateChanged -= HandleGameStateChanged;
            GameEvents.OnAlertStarted -= HandleAlertStarted;
        }

        private void HandleGameStateChanged(GameState state)
        {
            switch (state)
            {
                case GameState.MainMenu:
                    ActivateCityLife();
                    break;
                case GameState.AlertSequence:
                    // Alert will trigger reaction separately
                    break;
                case GameState.GameOver:
                    DeactivateCityLife();
                    break;
            }
        }

        private void HandleAlertStarted()
        {
            foreach (var citizen in citizens)
                citizen.RunToShelter();

            foreach (var vehicle in vehicles)
                vehicle.StopVehicle();
        }

        private void ActivateCityLife()
        {
            foreach (var citizen in citizens)
                citizen.StartWalking();

            foreach (var vehicle in vehicles)
                vehicle.StartDriving();
        }

        private void DeactivateCityLife()
        {
            foreach (var citizen in citizens)
                citizen.Hide();

            foreach (var vehicle in vehicles)
                vehicle.StopVehicle();
        }
    }
}
