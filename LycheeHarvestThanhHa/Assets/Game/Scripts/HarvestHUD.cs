using UnityEngine;
using UnityEngine.UI;

namespace LycheeHarvest
{
    public sealed class HarvestHUD : MonoBehaviour
    {
        [SerializeField] private Text statusText;
        [SerializeField] private Text promptText;
        private HarvestInventory inventory;
        private HarvestGameLoop loop;

        public void Initialize(Text status, Text prompt) { statusText = status; promptText = prompt; }
        public void SetPrompt(string value) { if (promptText != null) promptText.text = value; }

        private void Start()
        {
            inventory = FindAnyObjectByType<HarvestInventory>();
            loop = FindAnyObjectByType<HarvestGameLoop>();
        }

        private void LateUpdate()
        {
            if (inventory == null || loop == null || statusText == null) return;
            statusText.text = loop.State == HarvestRunState.Completed
                ? $"HOÀN THÀNH NGÀY LÀM VIỆC  •  +{inventory.Money}₫  •  Nhấn R để làm lại"
                : $"Mục tiêu: bán {loop.TargetBoxes} thùng  |  Cành {inventory.Branches}  •  Đã bỏ lá {inventory.CleanBranches}  •  Thùng {inventory.Boxes}  •  Tiền {inventory.Money}₫";
        }
    }
}
