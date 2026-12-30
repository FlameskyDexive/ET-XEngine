using System;
using System.IO;
using System.Text;
using XEngine.Async;
using XEngine.Runtime;
using XEngine.Runtime.UI;
using XEngine.Vector;
using YIUIFramework;

namespace ET.Client
{
    [EntitySystemOf(typeof(LSUIComponent))]
    [FriendOf(typeof(LSUIComponent))]
    [FriendOf(typeof(LSCameraComponent))]
    [FriendOf(typeof(LSReplayUpdater))]
    public static partial class LSUIComponentSystem
    {
        private const string LoginPrefabLocation = "Packages/cn.etetet.statesync/Assets/GameRes/YIUI/Login/Prefabs/LoginPanel.prefab";
        private const string LobbyPrefabLocation = "Packages/cn.etetet.statesync/Assets/GameRes/YIUI/Lobby/Prefabs/LobbyPanel.prefab";
        private const string LoadingPrefabLocation = "Packages/cn.etetet.statesync/Assets/GameRes/YIUI/Loading/Prefabs/LoadingPanel.prefab";

        [EntitySystem]
        private static void Awake(this LSUIComponent self)
        {
            self.ResolveLayerRoot();
        }

        [EntitySystem]
        private static void Destroy(this LSUIComponent self)
        {
            self.ClearPlayerTags();
            DestroyIfValid(ref self.LoginPanelGo);
            DestroyIfValid(ref self.LobbyPanelGo);
            DestroyIfValid(ref self.LoadingPanelGo);
            DestroyIfValid(ref self.RoomHudGo);
        }

        private static RectTransform ResolveLayerRoot(this LSUIComponent self)
        {
            if (self.LayerRoot != null && self.LayerRoot.GameObject.IsValid())
            {
                return self.LayerRoot;
            }

            YIUIMgrComponent yiuiMgr = self.Root().GetComponent<YIUIMgrComponent>();
            if (yiuiMgr != null)
            {
                RectTransform panelLayer = yiuiMgr.GetLayerRect(EPanelLayer.Panel);
                if (panelLayer != null && panelLayer.GameObject.IsValid())
                {
                    self.LayerRoot = panelLayer;
                    return self.LayerRoot;
                }

                if (yiuiMgr.UILayerRoot != null && yiuiMgr.UILayerRoot.GameObject.IsValid())
                {
                    self.LayerRoot = yiuiMgr.UILayerRoot;
                    return self.LayerRoot;
                }
            }

            GameObject go = SceneFindHelper.Find("YIUILayerRoot");
            if (go != null && go.IsValid())
            {
                self.LayerRoot = go.GetComponent<RectTransform>();
            }

            return self.LayerRoot;
        }

        public static async ETTask ShowLoginAsync(this LSUIComponent self)
        {
            EntityRef<LSUIComponent> selfRef = self;
            self.HideAllPanels();

            if (self.LoginPanelGo == null || !self.LoginPanelGo.IsValid())
            {
                ResourcesLoaderComponent loader = self.Root().GetComponent<ResourcesLoaderComponent>();
                GameObject go = await loader.LoadAssetAsync<GameObject>(LoginPrefabLocation);
                self = selfRef;
                if (self == null)
                {
                    if (go != null && go.IsValid()) EngineObject.Destroy(go);
                    return;
                }

                if (go == null)
                {
                    Log.Error("LockStep ShowLoginAsync: failed to load LoginPanel.prefab");
                    return;
                }

                go.Name = "LSLoginPanel";
                self.AttachFullScreen(go);
                DisableYiuiBindScripts(go);

                foreach (InputField field in go.GetComponentsInChildren<InputField>())
                {
                    if (field == null || !field.IsValid()) continue;
                    string n = field.GameObject.Name;
                    if (n.Contains("Account", StringComparison.OrdinalIgnoreCase))
                    {
                        self.AccountInput = field;
                        field.Text = self.CurrentAccount;
                    }
                    else if (n.Contains("Password", StringComparison.OrdinalIgnoreCase))
                    {
                        self.PasswordInput = field;
                        field.Text = self.CurrentPassword;
                    }
                }

                // Add LockStep title banner cleanly above login inputs
                CreatePanelBox(go.Transform, "LSTitleBadge",
                    new Float2(0.5f, 0.5f), new Float2(0.5f, 0.5f), new Float2(0.5f, 0.5f),
                    new Float2(0f, 275f), new Float2(760f, 82f),
                    new Color(0.08f, 0.14f, 0.24f, 0.90f),
                    "ET11 LockStep · TrueSync 帧同步登录", 36, new Color(0.35f, 0.88f, 1f, 1f),
                    TextAlignment.CenterMiddle);

                Button loginBtn = null;
                foreach (Button btn in go.GetComponentsInChildren<Button>())
                {
                    if (btn != null && btn.IsValid())
                    {
                        loginBtn = btn;
                        break;
                    }
                }

                if (loginBtn != null)
                {
                    EntityRef<LSUIComponent> clickRef = self;
                    loginBtn.OnClick += () =>
                    {
                        LSUIComponent ui = clickRef;
                        ui?.OnLoginClickAsync().Coroutine();
                    };
                }

                self.LoginPanelGo = go;
                RefreshImages(go);
                RefreshImagesDelayedAsync(go).Forget();
            }

            self.LoginPanelGo.SetActive(true);
        }

        public static async ETTask OnLoginClickAsync(this LSUIComponent self)
        {
            EntityRef<LSUIComponent> selfRef = self;
            if (self.AccountInput != null && self.AccountInput.IsValid() && !string.IsNullOrWhiteSpace(self.AccountInput.Text))
            {
                self.CurrentAccount = self.AccountInput.Text.Trim();
            }

            if (self.PasswordInput != null && self.PasswordInput.IsValid() && !string.IsNullOrWhiteSpace(self.PasswordInput.Text))
            {
                self.CurrentPassword = self.PasswordInput.Text.Trim();
            }

            Scene root = self.Root();
            GlobalComponent globalComponent = root.GetComponent<GlobalComponent>();
            string address = globalComponent?.GlobalConfig?.Address ?? "127.0.0.1:10002";
            await LoginHelper.Login(root, address, self.CurrentAccount, self.CurrentPassword);
            self = selfRef;
            if (self != null && self.LoginPanelGo != null && self.LoginPanelGo.IsValid())
            {
                self.LoginPanelGo.SetActive(false);
            }
        }

        public static async ETTask ShowLobbyAsync(this LSUIComponent self)
        {
            EntityRef<LSUIComponent> selfRef = self;
            self.HideAllPanels();

            if (self.LobbyPanelGo == null || !self.LobbyPanelGo.IsValid())
            {
                ResourcesLoaderComponent loader = self.Root().GetComponent<ResourcesLoaderComponent>();
                GameObject go = await loader.LoadAssetAsync<GameObject>(LobbyPrefabLocation);
                self = selfRef;
                if (self == null)
                {
                    if (go != null && go.IsValid()) EngineObject.Destroy(go);
                    return;
                }

                if (go == null)
                {
                    Log.Error("LockStep ShowLobbyAsync: failed to load LobbyPanel.prefab");
                    return;
                }

                go.Name = "LSLobbyPanel";
                self.AttachFullScreen(go);
                DisableYiuiBindScripts(go);

                // Relabel Lobby texts for LockStep match / duo / replay
                foreach (TextComponent tc in go.GetComponentsInChildren<TextComponent>())
                {
                    if (tc == null || !tc.IsValid()) continue;
                    string txt = tc.Text?.Trim() ?? string.Empty;
                    if (txt == "Player#12345") tc.Text = self.CurrentAccount;
                    else if (txt == "Europe") tc.Text = "TrueSync 20Hz";
                    else if (txt == "No active sessions found") tc.Text = "ET11 LockStep 帧同步大厅";
                    else if (txt == "Create Server") tc.Text = "单人匹配 (1P)";
                    else if (txt == "Restart Client") tc.Text = "双人联机 (2P)";
                    else if (txt == "Single Player") tc.Text = "播放回放 (Replay)";
                    else if (txt == "Test 123 - Lordaeron") tc.Text = "ET11 LockStep Server";
                    else if (txt == "Lordaeron") tc.Text = "Map1 - LockStep Arena";
                    else if (txt == "Disconnected") tc.Text = "Connected (Gate)";
                    else if (txt == "1.0.0.0.0") tc.Text = ".NET 11 / XEngine";
                }

                // Wire the 3 crimson Lobby buttons cleanly
                foreach (Button btn in go.GetComponentsInChildren<Button>())
                {
                    if (btn == null || !btn.IsValid()) continue;
                    TextComponent label = btn.GameObject.GetComponentInChildren<TextComponent>();
                    string txt = label?.Text?.Trim() ?? string.Empty;
                    if (txt.Contains("单人匹配"))
                    {
                        btn.GameObject.Name = "MatchSoloBtn";
                        EntityRef<LSUIComponent> clickRef = self;
                        btn.OnClick += () =>
                        {
                            LSUIComponent ui = clickRef;
                            ui?.StartMatchAsync(1).Coroutine();
                        };
                    }
                    else if (txt.Contains("双人联机"))
                    {
                        btn.GameObject.Name = "MatchDuoBtn";
                        EntityRef<LSUIComponent> clickRef = self;
                        btn.OnClick += () =>
                        {
                            LSUIComponent ui = clickRef;
                            ui?.StartMatchAsync(2).Coroutine();
                        };
                    }
                    else if (txt.Contains("播放回放"))
                    {
                        btn.GameObject.Name = "PlayReplayBtn";
                        EntityRef<LSUIComponent> clickRef = self;
                        btn.OnClick += () =>
                        {
                            LSUIComponent ui = clickRef;
                            ui?.LoadSavedReplayAsync().Coroutine();
                        };
                    }
                }

                self.LobbyPanelGo = go;
                RefreshImages(go);
                RefreshImagesDelayedAsync(go).Forget();
            }

            self.LobbyPanelGo.SetActive(true);
        }

        public static async ETTask StartMatchAsync(this LSUIComponent self, int matchCount)
        {
            LSConstValue.MatchCount = matchCount;
            self.SetStatus(matchCount > 1 ? $"Matching ({matchCount}P Duo)..." : "Matching (1P Solo)...");
            await EnterMapHelper.Match(self.Fiber());
        }

        public static void TriggerLoadReplay(this LSUIComponent self, string fullPath)
        {
            self.LastReplayPath = fullPath;
            self.LoadSavedReplayAsync().Coroutine();
        }

        public static async ETTask LoadSavedReplayAsync(this LSUIComponent self)
        {
            EntityRef<LSUIComponent> selfRef = self;
            string fullPath = Path.GetFullPath(self.LastReplayPath);
            if (!File.Exists(fullPath))
            {
                self.SetStatus("No saved replay found yet.");
                return;
            }

            byte[] bytes = File.ReadAllBytes(fullPath);
            Replay replay = MemoryPackHelper.Deserialize(typeof(Replay), bytes, 0, bytes.Length) as Replay;
            self = selfRef;
            if (self != null && replay != null)
            {
                await LSSceneChangeHelper.SceneChangeToReplay(self.Root(), replay);
            }
        }

        public static async ETTask ShowLoadingAsync(this LSUIComponent self, string subtitle)
        {
            EntityRef<LSUIComponent> selfRef = self;
            if (self.LoginPanelGo != null && self.LoginPanelGo.IsValid()) self.LoginPanelGo.SetActive(false);
            if (self.LobbyPanelGo != null && self.LobbyPanelGo.IsValid()) self.LobbyPanelGo.SetActive(false);

            if (self.LoadingPanelGo == null || !self.LoadingPanelGo.IsValid())
            {
                ResourcesLoaderComponent loader = self.Root().GetComponent<ResourcesLoaderComponent>();
                GameObject go = await loader.LoadAssetAsync<GameObject>(LoadingPrefabLocation);
                self = selfRef;
                if (self == null)
                {
                    if (go != null && go.IsValid()) EngineObject.Destroy(go);
                    return;
                }

                if (go != null)
                {
                    go.Name = "LSLoadingPanel";
                    self.AttachFullScreen(go);
                    DisableYiuiBindScripts(go);
                    self.LoadingPanelGo = go;
                    RefreshImages(go);
                    RefreshImagesDelayedAsync(go).Forget();
                }
            }

            if (self.LoadingPanelGo != null && self.LoadingPanelGo.IsValid())
            {
                foreach (TextComponent tc in self.LoadingPanelGo.GetComponentsInChildren<TextComponent>())
                {
                    if (tc == null || !tc.IsValid()) continue;
                    string txt = tc.Text?.Trim() ?? string.Empty;
                    if (txt.Contains("Game Scene Name") || txt.Contains("LockStep")) tc.Text = "Map1 · LockStep Arena";
                    else if (txt.Contains("Description") || txt.Contains("Loading") || txt.Contains("Reconnecting") || txt.Contains("Entering")) tc.Text = subtitle;
                }

                self.LoadingPanelGo.SetActive(true);
            }
        }

        public static void ShowRoomHud(this LSUIComponent self, Room room)
        {
            if (self.LoginPanelGo != null && self.LoginPanelGo.IsValid()) self.LoginPanelGo.SetActive(false);
            if (self.LobbyPanelGo != null && self.LobbyPanelGo.IsValid()) self.LobbyPanelGo.SetActive(false);
            if (self.LoadingPanelGo != null && self.LoadingPanelGo.IsValid()) self.LoadingPanelGo.SetActive(false);

            if (self.RoomHudGo == null || !self.RoomHudGo.IsValid())
            {
                self.BuildRoomHud();
            }

            self.RoomHudGo.SetActive(true);
            self.RebuildPlayerTags(room);
            self.LastHudIsReplay = !room.IsReplay; // force label refresh in Update
            self.SetStatus(room.IsReplay
                ? "Replay Mode Active — Speed / Jump / Tab Camera Ready"
                : (room.IsReconnected ? "Reconnected to Server Room — Zero Hash Drift!" : "Deterministic 20Hz LockStep Active — WASD to Move"));
        }

        public static void SetStatus(this LSUIComponent self, string text)
        {
            self.StatusBanner = text;
            self.StatusTimer = 5f;
        }

        private static void HideAllPanels(this LSUIComponent self)
        {
            if (self.LoginPanelGo != null && self.LoginPanelGo.IsValid()) self.LoginPanelGo.SetActive(false);
            if (self.LobbyPanelGo != null && self.LobbyPanelGo.IsValid()) self.LobbyPanelGo.SetActive(false);
            if (self.LoadingPanelGo != null && self.LoadingPanelGo.IsValid()) self.LoadingPanelGo.SetActive(false);
            if (self.RoomHudGo != null && self.RoomHudGo.IsValid()) self.RoomHudGo.SetActive(false);
        }

        private static void BuildRoomHud(this LSUIComponent self)
        {
            RectTransform parent = self.ResolveLayerRoot();
            GameObject hudRoot = new GameObject("LSRoomHud");
            RectTransform rootRt = hudRoot.AddComponent<RectTransform>();
            if (parent != null)
            {
                rootRt.Transform.SetParent(parent.Transform, false);
            }
            rootRt.AnchorMin = Float2.Zero;
            rootRt.AnchorMax = Float2.One;
            rootRt.Pivot = new Float2(0.5f, 0.5f);
            rootRt.AnchoredPosition = Float2.Zero;
            rootRt.SizeDelta = Float2.Zero;
            rootRt.LocalScale = Float3.One;
            self.RoomHudGo = hudRoot;

            // Top-Left Glass Telemetry Panel
            GameObject cardGo = CreatePanelBox(hudRoot.Transform, "TelemetryCard",
                new Float2(0f, 1f), new Float2(0f, 1f), new Float2(0f, 1f),
                new Float2(28f, -24f), new Float2(710f, 232f),
                new Color(0.05f, 0.09f, 0.14f, 0.84f),
                null, 24, Color.White, TextAlignment.Top | TextAlignment.Left);

            // Top accent bar
            CreatePanelBox(cardGo.Transform, "AccentBar",
                new Float2(0f, 1f), new Float2(1f, 1f), new Float2(0.5f, 1f),
                new Float2(0f, -2f), new Float2(-16f, 4f),
                new Color(0.18f, 0.82f, 0.98f, 1f),
                null, 12, Color.White, TextAlignment.CenterMiddle);

            self.HudTitleText = CreateText(cardGo.Transform, "TitleText",
                new Float2(0f, 1f), new Float2(1f, 1f), new Float2(0f, 1f),
                new Float2(20f, -14f), new Float2(-40f, 40f),
                "ET11 LOCKSTEP · LIVE SYNC (20Hz)", 30, new Color(0.32f, 0.92f, 1f, 1f),
                TextAlignment.Center | TextAlignment.Left);

            self.HudStatsText = CreateText(cardGo.Transform, "StatsText",
                new Float2(0f, 1f), new Float2(1f, 1f), new Float2(0f, 1f),
                new Float2(20f, -58f), new Float2(-40f, 70f),
                "AuthorityFrame: 0  |  PredictionFrame: 0\nRollbacks: 0  |  HashCheck: OK (0 Fail)",
                24, new Color(0.92f, 0.96f, 1f, 1f),
                TextAlignment.Top | TextAlignment.Left);

            self.HudPlayersText = CreateText(cardGo.Transform, "PlayersText",
                new Float2(0f, 1f), new Float2(1f, 1f), new Float2(0f, 1f),
                new Float2(20f, -134f), new Float2(-40f, 44f),
                "Players: 0", 22, new Color(0.98f, 0.86f, 0.45f, 1f),
                TextAlignment.Center | TextAlignment.Left);

            self.HudStatusText = CreateText(cardGo.Transform, "StatusText",
                new Float2(0f, 0f), new Float2(1f, 0f), new Float2(0f, 0f),
                new Float2(20f, 12f), new Float2(-40f, 34f),
                "Ready", 20, new Color(0.55f, 0.95f, 0.68f, 1f),
                TextAlignment.Center | TextAlignment.Left);

            // Bottom Action Bar
            GameObject barGo = CreatePanelBox(hudRoot.Transform, "ActionBar",
                new Float2(0.5f, 0f), new Float2(0.5f, 0f), new Float2(0.5f, 0f),
                new Float2(0f, 24f), new Float2(920f, 76f),
                new Color(0.05f, 0.09f, 0.14f, 0.84f),
                null, 20, Color.White, TextAlignment.CenterMiddle);

            EntityRef<LSUIComponent> btnRef = self;

            self.HudAction1BtnText = CreateHudButton(barGo.Transform, "BtnAction1",
                new Float2(-300f, 0f), new Float2(270f, 52f),
                new Color(0.14f, 0.45f, 0.72f, 0.95f),
                "保存回放 (Save)", () =>
                {
                    LSUIComponent ui = btnRef;
                    ui?.OnHudAction1();
                });

            self.HudAction2BtnText = CreateHudButton(barGo.Transform, "BtnAction2",
                new Float2(0f, 0f), new Float2(270f, 52f),
                new Color(0.16f, 0.56f, 0.42f, 0.95f),
                "播放回放 (Replay)", () =>
                {
                    LSUIComponent ui = btnRef;
                    ui?.OnHudAction2Async().Coroutine();
                });

            self.HudSpeedBtnText = CreateHudButton(barGo.Transform, "BtnSwitchCam",
                new Float2(300f, 0f), new Float2(270f, 52f),
                new Color(0.58f, 0.36f, 0.14f, 0.95f),
                "切换视角 (Tab)", () =>
                {
                    LSUIComponent ui = btnRef;
                    ui?.OnHudSwitchCam();
                });
        }

        private static void OnHudAction1(this LSUIComponent self)
        {
            Room room = self.Root().GetComponent<Room>();
            if (room == null) return;

            if (!room.IsReplay)
            {
                string fullPath = Path.GetFullPath(self.LastReplayPath);
                string dir = Path.GetDirectoryName(fullPath);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                LSClientHelper.SaveReplay(room, fullPath);
                self.SetStatus($"Replay Saved ({room.Replay.FrameInputs.Count} frames)");
            }
            else
            {
                LSReplayUpdater updater = room.GetComponent<LSReplayUpdater>();
                if (updater != null)
                {
                    updater.ChangeReplaySpeed();
                    self.SetStatus($"Replay Speed -> x{updater.ReplaySpeed}");
                }
            }
        }

        private static async ETTask OnHudAction2Async(this LSUIComponent self)
        {
            EntityRef<LSUIComponent> selfRef = self;
            Room room = self.Root().GetComponent<Room>();
            if (room == null) return;

            if (!room.IsReplay)
            {
                string fullPath = Path.GetFullPath(self.LastReplayPath);
                string dir = Path.GetDirectoryName(fullPath);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                LSClientHelper.SaveReplay(room, fullPath);
                byte[] bytes = File.ReadAllBytes(fullPath);
                Replay replay = MemoryPackHelper.Deserialize(typeof(Replay), bytes, 0, bytes.Length) as Replay;
                self = selfRef;
                if (self != null && replay != null)
                {
                    await LSSceneChangeHelper.SceneChangeToReplay(self.Root(), replay);
                }
            }
            else
            {
                int targetFrame = Math.Max(0, room.Replay.FrameInputs.Count / 3);
                LSClientHelper.JumpReplay(room, targetFrame);
                self.SetStatus($"JumpReplay -> Frame {targetFrame}");
            }
        }

        private static void OnHudSwitchCam(this LSUIComponent self)
        {
            Room room = self.Root().GetComponent<Room>();
            LSCameraComponent cam = room?.GetComponent<LSCameraComponent>();
            if (cam != null)
            {
                cam.SwitchTarget();
                self.SetStatus($"Camera -> P{(cam.index % Math.Max(1, room.PlayerIds.Count)) + 1}");
            }
        }

        private static void ClearPlayerTags(this LSUIComponent self)
        {
            for (int i = 0; i < self.PlayerTags.Count; i++)
            {
                GameObject go = self.PlayerTags[i].Go;
                if (go != null && go.IsValid())
                {
                    EngineObject.Destroy(go);
                }
            }

            self.PlayerTags.Clear();
        }

        private static void RebuildPlayerTags(this LSUIComponent self, Room room)
        {
            self.ClearPlayerTags();
            if (room == null || self.RoomHudGo == null || !self.RoomHudGo.IsValid())
            {
                return;
            }

            long myId = self.Root().GetComponent<PlayerComponent>()?.MyId ?? 0;
            for (int i = 0; i < room.PlayerIds.Count; i++)
            {
                long pid = room.PlayerIds[i];
                bool isLocal = pid == myId;
                Color bg = isLocal ? new Color(0.06f, 0.34f, 0.50f, 0.86f) : new Color(0.46f, 0.28f, 0.06f, 0.86f);
                Color fg = isLocal ? new Color(0.45f, 0.96f, 1f, 1f) : new Color(1f, 0.88f, 0.42f, 1f);
                string tagText = isLocal ? $"P{i + 1} · Local" : $"P{i + 1} · Remote";

                GameObject tagGo = CreatePanelBox(self.RoomHudGo.Transform, $"PlayerTag_P{i + 1}",
                    new Float2(0.5f, 0.5f), new Float2(0.5f, 0.5f), new Float2(0.5f, 0.5f),
                    Float2.Zero, new Float2(175f, 34f),
                    bg, tagText, 22, fg, TextAlignment.CenterMiddle);

                self.PlayerTags.Add(new LSPlayerTagView
                {
                    PlayerId = pid,
                    Index = i + 1,
                    Go = tagGo,
                    Rect = tagGo.GetComponent<RectTransform>(),
                    Label = tagGo.GetComponentInChildren<Text>()
                });
            }
        }

        [EntitySystem]
        private static void Update(this LSUIComponent self)
        {
            if (self.RoomHudGo == null || !self.RoomHudGo.IsValid() || !self.RoomHudGo.EnabledInHierarchy)
            {
                return;
            }

            Room room = self.Root().GetComponent<Room>();
            if (room == null)
            {
                return;
            }

            if (self.LastHudIsReplay != room.IsReplay)
            {
                self.LastHudIsReplay = room.IsReplay;
                if (room.IsReplay)
                {
                    if (self.HudAction1BtnText != null) self.HudAction1BtnText.Text = "切换倍速 (Speed)";
                    if (self.HudAction2BtnText != null) self.HudAction2BtnText.Text = "跳帧定位 (Jump)";
                }
                else
                {
                    if (self.HudAction1BtnText != null) self.HudAction1BtnText.Text = "保存回放 (Save)";
                    if (self.HudAction2BtnText != null) self.HudAction2BtnText.Text = "播放回放 (Replay)";
                }
            }

            LSReplayUpdater replayUpdater = room.GetComponent<LSReplayUpdater>();
            LSCameraComponent camComp = room.GetComponent<LSCameraComponent>();
            int followIdx = room.PlayerIds.Count > 0 && camComp != null ? (camComp.index % room.PlayerIds.Count) + 1 : 1;

            if (self.HudTitleText != null && self.HudTitleText.IsValid())
            {
                self.HudTitleText.Text = room.IsReplay
                    ? $"ET11 LOCKSTEP · REPLAY (x{replayUpdater?.ReplaySpeed ?? 1})  |  Cam: P{followIdx}"
                    : (room.IsReconnected
                        ? $"ET11 LOCKSTEP · RECONNECTED  |  Cam: P{followIdx}"
                        : $"ET11 LOCKSTEP · LIVE SYNC ({room.PlayerIds.Count}P)  |  Cam: P{followIdx}");
            }

            if (self.HudStatsText != null && self.HudStatsText.IsValid())
            {
                string hashStr = room.HashFailCount == 0 ? "OK (0 Fail)" : $"MISMATCH ({room.HashFailCount})";
                if (room.IsReplay)
                {
                    self.HudStatsText.Text = $"ReplayFrame: {room.AuthorityFrame} / {room.Replay.FrameInputs.Count}  |  Speed: x{replayUpdater?.ReplaySpeed ?? 1}\nDeterministic Snapshots: {room.Replay.Snapshots.Count}  |  HashCheck: {hashStr}";
                }
                else
                {
                    self.HudStatsText.Text = $"AuthorityFrame: {room.AuthorityFrame}  |  PredictionFrame: {room.PredictionFrame}\nRollbacks: {room.RollbackCount}  |  HashCheck: {hashStr}";
                }
            }

            LSUnitComponent unitComp = room.LSWorld?.GetComponent<LSUnitComponent>();
            if (self.HudPlayersText != null && self.HudPlayersText.IsValid() && unitComp != null)
            {
                StringBuilder sb = new();
                for (int i = 0; i < room.PlayerIds.Count; i++)
                {
                    LSUnit u = unitComp.GetChild<LSUnit>(room.PlayerIds[i]);
                    if (u == null) continue;
                    Float3 p = u.Position.ToVector();
                    if (sb.Length > 0) sb.Append("   |   ");
                    sb.Append($"P{i + 1}: ({p.X:F1}, {p.Z:F1})");
                }

                self.HudPlayersText.Text = sb.ToString();
            }

            if (self.HudStatusText != null && self.HudStatusText.IsValid())
            {
                self.HudStatusText.Text = self.StatusBanner;
            }

            // Update floating overhead Player Tags via MainCamera VP projection
            Camera cam = camComp?.Camera;
            LSUnitViewComponent viewComp = room.GetComponent<LSUnitViewComponent>();
            if (cam != null && cam.IsValid() && viewComp != null)
            {
                Float4x4 vp = cam.NonJitteredProjectionMatrix * cam.ViewMatrix;
                for (int i = 0; i < self.PlayerTags.Count; i++)
                {
                    LSPlayerTagView tag = self.PlayerTags[i];
                    if (tag.Go == null || !tag.Go.IsValid() || tag.Rect == null) continue;
                    LSUnitView uv = viewComp.GetChild<LSUnitView>(tag.PlayerId);
                    if (uv?.Transform == null || !uv.Transform.GameObject.IsValid())
                    {
                        tag.Go.SetActive(false);
                        continue;
                    }

                    Float3 headWorld = uv.Transform.Position + new Float3(0f, 2.55f, 0f);
                    Float4 clip = Float4x4.TransformPoint(new Float4(headWorld.X, headWorld.Y, headWorld.Z, 1f), vp);
                    if (clip.W <= 0.01f)
                    {
                        tag.Go.SetActive(false);
                        continue;
                    }

                    Float3 ndc = new Float3(clip.X / clip.W, clip.Y / clip.W, clip.Z / clip.W);
                    if (ndc.Z < 0f || ndc.Z > 1f || MathF.Abs(ndc.X) > 1.15f || MathF.Abs(ndc.Y) > 1.15f)
                    {
                        tag.Go.SetActive(false);
                        continue;
                    }

                    tag.Go.SetActive(true);
                    float ax = ndc.X * 0.5f + 0.5f;
                    float ay = ndc.Y * 0.5f + 0.5f;
                    tag.Rect.AnchorMin = new Float2(ax, ay);
                    tag.Rect.AnchorMax = new Float2(ax, ay);
                    tag.Rect.AnchoredPosition = Float2.Zero;
                }
            }
        }

        private static void AttachFullScreen(this LSUIComponent self, GameObject go)
        {
            RectTransform parent = self.ResolveLayerRoot();
            RectTransform rt = go.GetComponent<RectTransform>() ?? go.AddComponent<RectTransform>();
            if (parent != null)
            {
                rt.Transform.SetParent(parent.Transform, false);
            }

            rt.AnchorMin = Float2.Zero;
            rt.AnchorMax = Float2.One;
            rt.Pivot = new Float2(0.5f, 0.5f);
            rt.AnchoredPosition = Float2.Zero;
            rt.SizeDelta = Float2.Zero;
            rt.LocalScale = Float3.One;
        }

        private static GameObject CreatePanelBox(
            Transform parent, string name,
            Float2 anchorMin, Float2 anchorMax, Float2 pivot,
            Float2 anchoredPos, Float2 sizeDelta, Color bgColor,
            string labelText, int fontSize, Color textColor, TextAlignment alignment)
        {
            GameObject go = new GameObject(name);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.Transform.SetParent(parent, false);
            rt.AnchorMin = anchorMin;
            rt.AnchorMax = anchorMax;
            rt.Pivot = pivot;
            rt.AnchoredPosition = anchoredPos;
            rt.SizeDelta = sizeDelta;
            rt.LocalScale = Float3.One;

            Image img = go.AddComponent<Image>();
            img.Color = bgColor;
            img.RaycastTarget = false;

            if (!string.IsNullOrEmpty(labelText))
            {
                CreateText(go.Transform, "Label", Float2.Zero, Float2.One, new Float2(0.5f, 0.5f),
                    Float2.Zero, Float2.Zero, labelText, fontSize, textColor, alignment);
            }

            return go;
        }

        private static Text CreateText(
            Transform parent, string name,
            Float2 anchorMin, Float2 anchorMax, Float2 pivot,
            Float2 anchoredPos, Float2 sizeDelta,
            string value, int fontSize, Color color, TextAlignment alignment)
        {
            GameObject go = new GameObject(name);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.Transform.SetParent(parent, false);
            rt.AnchorMin = anchorMin;
            rt.AnchorMax = anchorMax;
            rt.Pivot = pivot;
            rt.AnchoredPosition = anchoredPos;
            rt.SizeDelta = sizeDelta;
            rt.LocalScale = Float3.One;

            Text text = go.AddComponent<Text>();
            text.Text = value;
            text.Size = fontSize;
            text.TextColor = color;
            text.Alignment = alignment;
            text.HorizontalOverflow = HorizontalWrapMode.Wrap;
            text.VerticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private static Text CreateHudButton(
            Transform parent, string name, Float2 anchoredPos, Float2 sizeDelta,
            Color bgColor, string labelText, Action onClick)
        {
            GameObject go = new GameObject(name);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.Transform.SetParent(parent, false);
            rt.AnchorMin = new Float2(0.5f, 0.5f);
            rt.AnchorMax = new Float2(0.5f, 0.5f);
            rt.Pivot = new Float2(0.5f, 0.5f);
            rt.AnchoredPosition = anchoredPos;
            rt.SizeDelta = sizeDelta;
            rt.LocalScale = Float3.One;

            Image img = go.AddComponent<Image>();
            img.Color = bgColor;
            img.RaycastTarget = true;

            Button btn = go.AddComponent<Button>();
            btn.TransitionMode = Selectable.Transition.ColorTint;
            btn.NormalColor = bgColor;
            btn.HighlightedColor = new Color(Maths.Min(1f, bgColor.R + 0.12f), Maths.Min(1f, bgColor.G + 0.12f), Maths.Min(1f, bgColor.B + 0.12f), bgColor.A);
            btn.PressedColor = new Color(bgColor.R * 0.75f, bgColor.G * 0.75f, bgColor.B * 0.75f, bgColor.A);
            btn.SelectedColor = bgColor;
            img.Color = bgColor;
            btn.OnClick += onClick;

            return CreateText(go.Transform, "Text", Float2.Zero, Float2.One, new Float2(0.5f, 0.5f),
                Float2.Zero, Float2.Zero, labelText, 24, Color.White, TextAlignment.CenterMiddle);
        }

        private static void DisableYiuiBindScripts(GameObject rootGo)
        {
            foreach (MonoBehaviour mb in rootGo.GetComponentsInChildren<MonoBehaviour>())
            {
                if (mb == null || !mb.IsValid()) continue;
                string typeName = mb.GetType().Name;
                if (typeName.StartsWith("UITaskEventBind", StringComparison.Ordinal) ||
                    typeName.StartsWith("UIEventBind", StringComparison.Ordinal) ||
                    typeName.StartsWith("UIBind", StringComparison.Ordinal))
                {
                    mb.Enabled = false;
                }
            }
        }

        private static void RefreshImages(GameObject ownerGo)
        {
            if (ownerGo == null || !ownerGo.IsValid()) return;
            foreach (Image img in ownerGo.GetComponentsInChildren<Image>())
            {
                if (img == null || !img.IsValid()) continue;
                var _ = img.ActiveSprite;
                img.Enabled = false;
                img.Enabled = true;
                img.MarkDirty(UIDirtyFlags.Vertices | UIDirtyFlags.Material);
            }
        }

        private static async XTaskVoid RefreshImagesDelayedAsync(GameObject ownerGo)
        {
            for (int i = 0; i < 30; i++)
            {
                await XTask.Yield();
                if (ownerGo == null || !ownerGo.IsValid()) return;
                bool allReady = true;
                foreach (Image img in ownerGo.GetComponentsInChildren<Image>())
                {
                    if (img == null || !img.IsValid() || img.Sprite.IsExplicitNull) continue;
                    if (img.ActiveSprite == null || img.ActiveSprite.Texture.Res == null)
                    {
                        allReady = false;
                    }
                }

                if (allReady)
                {
                    RefreshImages(ownerGo);
                    return;
                }
            }

            RefreshImages(ownerGo);
        }

        private static void DestroyIfValid(ref GameObject go)
        {
            if (go != null && go.IsValid())
            {
                EngineObject.Destroy(go);
            }

            go = null;
        }
    }
}
