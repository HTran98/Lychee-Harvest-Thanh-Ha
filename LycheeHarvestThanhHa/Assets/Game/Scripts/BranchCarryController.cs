using UnityEngine;
using UnityEngine.InputSystem;

namespace LycheeHarvest
{
    public sealed class BranchCarryController : MonoBehaviour
    {
        private HarvestInventory inventory;
        private Camera playerCamera;
        private GameObject heldView;
        private bool dropHeld;

        private void Awake()
        {
            inventory = GetComponent<HarvestInventory>();
            playerCamera = GetComponentInChildren<Camera>();
            inventory.Changed += RefreshHeldView;
            CreateHeldView();
            RefreshHeldView();
        }

        private void OnDestroy()
        {
            if (inventory != null) inventory.Changed -= RefreshHeldView;
        }

        private void Update()
        {
            bool pressed = Keyboard.current != null && Keyboard.current.qKey.isPressed;
            if (pressed && !dropHeld && inventory.DropBranch()) SpawnDroppedBranch();
            dropHeld = pressed;
        }

        private void CreateHeldView()
        {
            heldView = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            heldView.name = "VIEW_HeldBranch";
            heldView.transform.SetParent(playerCamera.transform, false);
            heldView.transform.localPosition = new Vector3(0.07f, -0.14f, 0.55f);
            heldView.transform.localRotation = Quaternion.Euler(68f, 0f, -28f);
            heldView.transform.localScale = new Vector3(0.03f, 0.32f, 0.03f);
            Destroy(heldView.GetComponent<Collider>());
            heldView.GetComponent<Renderer>().material.color = Palette.Bamboo;
        }

        private void RefreshHeldView()
        {
            if (heldView != null) heldView.SetActive(inventory.Branches > 0);
        }

        private void SpawnDroppedBranch()
        {
            var branch = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            branch.name = "INT_DroppedBranch";
            branch.transform.position = playerCamera.transform.position + playerCamera.transform.forward * 1.4f - Vector3.up * 0.65f;
            branch.transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 90f);
            branch.transform.localScale = new Vector3(0.07f, 0.55f, 0.07f);
            branch.GetComponent<Renderer>().material.color = Palette.Bamboo;
            branch.AddComponent<DroppedBranchPickup>();
        }
    }
}
