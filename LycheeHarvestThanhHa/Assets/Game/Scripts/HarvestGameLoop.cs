using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

namespace LycheeHarvest
{
    public enum HarvestRunState { Running, Completed }

    public sealed class HarvestGameLoop : MonoBehaviour
    {
        [SerializeField] private int targetBoxes = 1;
        public HarvestRunState State { get; private set; } = HarvestRunState.Running;
        public int SoldBoxes { get; private set; }
        public int TargetBoxes => targetBoxes;
        private bool restartHeld;

        private void Start()
        {
            var inventory = FindAnyObjectByType<HarvestInventory>();
            if (inventory != null) inventory.BoxSold += OnBoxSold;
        }

        private void Update()
        {
            bool pressed = Keyboard.current != null && Keyboard.current.rKey.isPressed;
            if (State == HarvestRunState.Completed && pressed && !restartHeld)
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            restartHeld = pressed;
        }

        private void OnBoxSold(int value)
        {
            SoldBoxes++;
            if (SoldBoxes >= targetBoxes) State = HarvestRunState.Completed;
        }
    }
}
