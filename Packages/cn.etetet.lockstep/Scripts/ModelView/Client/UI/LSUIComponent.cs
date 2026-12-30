using System.Collections.Generic;
using XEngine.Runtime;
using XEngine.Runtime.UI;
using XEngine.Vector;

namespace ET.Client
{
    [EnableClass]
    public sealed class LSPlayerTagView
    {
        public long PlayerId;
        public int Index;
        public GameObject Go;
        public RectTransform Rect;
        public Text Label;
    }

    [ComponentOf(typeof(Scene))]
    public class LSUIComponent : Entity, IAwake, IUpdate, IDestroy
    {
        public RectTransform LayerRoot;

        public GameObject LoginPanelGo;
        public GameObject LobbyPanelGo;
        public GameObject LoadingPanelGo;
        public GameObject RoomHudGo;

        public InputField AccountInput;
        public InputField PasswordInput;

        public Text HudTitleText;
        public Text HudStatsText;
        public Text HudPlayersText;
        public Text HudStatusText;
        public Text HudSpeedBtnText;
        public Text HudAction1BtnText;
        public Text HudAction2BtnText;

        public readonly List<LSPlayerTagView> PlayerTags = new();

        public string CurrentAccount = "ls_player_1";
        public string CurrentPassword = "123456";
        public string LastReplayPath = "Temp/lockstep_replay.bytes";
        public string StatusBanner = "Ready";
        public float StatusTimer;
        public bool LastHudIsReplay;
    }
}
