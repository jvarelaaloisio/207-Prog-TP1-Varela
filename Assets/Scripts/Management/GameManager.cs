using System;
using Core.Game;
using Core.Game.Enums;
using Core.Services;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using VarelaAloisio.Core;

namespace Management
{
    /// <summary>
    /// The main orchestrator for the game.
    /// It controls scene loading/unloading, level manager and decides when the player wins/looses and retries. 
    /// Author: Juan Pablo Varela Aloisio
    /// email: juampyvarela@gmail.com
    /// </summary>
    public class GameManager : MacacoBehaviour, IGameManager
    {
        [SerializeField] private string uiName;
        [SerializeField] private string level1Name;
        [SerializeField] private string level2Name;
        [SerializeField] private int lives = 3;
        [SerializeField] private float delayBeforeGoingIntoNextLevel = 3f;
        [SerializeField] private float delayBeforeEndingGame = 3f;

        public UnityEvent<ILevelManager> onEnterLevel;
        public event Action<ILevelManager> OnPlayerWonLevel; 
        public event Action<ILevelManager> OnPlayerLost; 
        public event Action<ILevelManager> OnAllowRetry; 
        public event Action OnGameEnded; 

        private ILevelManager _currentLevel;

        public ILevelManager CurrentLevel => _currentLevel;
        public int LivesLeft { get; private set; }

        protected override void Awake()
        {
            base.Awake();
            Service.Add<IGameManager>(this);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            Service.Remove<IGameManager>();
        }

        protected override void Start()
        {
            base.Start();
            SceneManager.LoadSceneAsync(uiName, LoadSceneMode.Additive);
        }

        public void EnterGame()
        {
            LivesLeft = lives;
            EnterLevel(level1Name);
        }

        private async void EnterLevel(string sceneName)
        {
            #region Load and capture scene

            Scene loadedScene = default;
            UnityAction<Scene, LoadSceneMode> onSceneLoaded = (scene, mode) =>
            {
                if (mode == LoadSceneMode.Additive && scene.name == sceneName && scene.isLoaded)
                    loadedScene = scene;
            };
            SceneManager.sceneLoaded += onSceneLoaded;
            try
            {
                await SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            }
            catch (Exception e)
            {
                LogException(e);
            }
            finally
            {
                SceneManager.sceneLoaded -= onSceneLoaded;
            }

            if (!loadedScene.IsValid() || !loadedScene.isLoaded)
            {
                LogError($"Level manager not found in scene {sceneName}");
                return;
            }

            #endregion

            var rootGameObjects = loadedScene.GetRootGameObjects();
            foreach (GameObject go in rootGameObjects)
                if (go.TryGetComponent(out _currentLevel))
                    break;

            if (_currentLevel is null)
            {
                LogError($"Level manager not found in scene {loadedScene.name}");
                return;
            }

            _currentLevel.OnTeamDefeated += HandleTeamDefeated;
            onEnterLevel.Invoke(_currentLevel);
        }

        private async void HandleTeamDefeated(Team team)
        {
            Service.TryGet(out IUnitsRepository unitsRepository);
            if (team is Team.Player)
            {
                if (--LivesLeft <= 0)
                {
                    OnPlayerLost?.Invoke(_currentLevel);
                    if (TryGetLoadedScene(level1Name, out Scene level1Scene))
                        await SceneManager.UnloadSceneAsync(level1Scene);
                    if (TryGetLoadedScene(level2Name, out Scene level2Scene))
                        await SceneManager.UnloadSceneAsync(level2Scene);
                    await Awaitable.WaitForSecondsAsync(delayBeforeEndingGame);
                    if (DisableCancellationToken.IsCancellationRequested)
                        return;
                    unitsRepository?.Flush();
                    OnGameEnded?.Invoke();
                }
                else
                    OnAllowRetry?.Invoke(_currentLevel);
                return;
            }
            _currentLevel.OnTeamDefeated -= HandleTeamDefeated;
            OnPlayerWonLevel?.Invoke(_currentLevel);
            await Awaitable.WaitForSecondsAsync(delayBeforeGoingIntoNextLevel);
            if (unitsRepository?.TryGetShipsOfType(ShipType.Player, out var ships) ?? false)
                foreach (IShip ship in ships)
                    ship.Kill();
            if (_currentLevel.Level == 1
                && TryGetLoadedScene(level1Name, out Scene currentLevelScene))
                await SceneManager.UnloadSceneAsync(currentLevelScene);
            if (_currentLevel.Level == 2)
            {
                if (TryGetLoadedScene(level2Name, out Scene level2Scene))
                    await SceneManager.UnloadSceneAsync(level2Scene);
                await Awaitable.WaitForSecondsAsync(delayBeforeEndingGame);
                OnGameEnded?.Invoke();
            }
            else
                EnterLevel(level2Name);
        }

        //TODO: This is a travesty. We need to change this for a proper SceneService, which subscribes to the onLoad events and offers async tasks to await. 
        private static bool TryGetLoadedScene(string sceneName, out Scene scene)
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene candidate = SceneManager.GetSceneAt(i);
                if (candidate.isLoaded && candidate.name == sceneName)
                {
                    scene = candidate;
                    return true;
                }
            }
            scene = default;
            return false;
        }
    }
}
