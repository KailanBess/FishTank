using System.Windows.Forms;
namespace FishTank;
public sealed partial class Desktop
{
    private AquariumDesktop.CornerLauncher cornerLauncher;
    private void InitializeCornerLauncher()
    {
        Shown += delegate
        {
            cornerLauncher = new AquariumDesktop.CornerLauncher(this, Core.Data, 3, false, RestoreFromTray);
        };
    }
    private void OpenCornerLauncher() { if (cornerLauncher != null) cornerLauncher.Edit(); }
}
