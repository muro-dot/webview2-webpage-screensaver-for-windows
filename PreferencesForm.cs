using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Web_Page_Screensaver
{
    public partial class PreferencesForm : Form 
    {
        private PreferencesManager prefsManager = new PreferencesManager();
        private List<PrefsByScreenUserControl> screenUserControls;
        private string currentLanguage = "en";
        private bool isThemeEventRegistered = false;
        private bool isLayingOut = false;
        private bool updateNoticeShown = false;
        private readonly bool isSingleScreen = Screen.AllScreens.Length <= 1;
        private readonly Label lblSingleScreenNote = new Label { AutoSize = false, AutoEllipsis = true, Visible = false };

        private static int S(int px) => UiScale.S(px);

        public PreferencesForm()
        {
            InitializeComponent();
            try
            {
                Icon = ModernAppIcon.CreateAppIcon(32);
            }
            catch { }

            // Layout is computed from measured text in OnLayout. Size the window (including its frame) to fit the
            // working area; if content needs more height than that, the form scrolls instead of clipping.
            Rectangle workArea = Screen.FromPoint(Cursor.Position).WorkingArea;
            Size chrome = SizeFromClientSize(Size.Empty);
            int maxClientW = Math.Max(S(320), workArea.Width - chrome.Width);
            int maxClientH = Math.Max(S(240), workArea.Height - chrome.Height);
            MinimumSize = SizeFromClientSize(new Size(Math.Min(S(640), maxClientW), Math.Min(S(420), maxClientH)));
            ClientSize = new Size(Math.Min(S(920), maxClientW - S(16)), Math.Min(S(680), maxClientH - S(16)));
            AutoScroll = true;
            screenTabControl.ApplyScaledMetrics();
            screenTabPage1.Padding = new Padding(S(14));

            // LayoutShell owns all positions; designer anchors would otherwise shift children whenever a panel resizes.
            foreach (Control container in new Control[] { this, headerPanel, langPanel, multiScreenCard, bottomPanel })
            {
                foreach (Control child in container.Controls)
                {
                    child.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                }
            }

            lblSingleScreenNote.Font = new Font("Segoe UI", 9f);
            multiScreenCard.Controls.Add(lblSingleScreenNote);

            okButton.MinimumWidth = 104;
            cancelButton.MinimumWidth = 88;
            btnExport.TabIndex = 5;
            btnImport.TabIndex = 6;
            cancelButton.TabIndex = 7;
            okButton.TabIndex = 8;

            RemoveExtraTabPages();
            screenTabControl.TabPages[0].Text = "Main Display";
            WireScreenControl(prefsByScreenUserControl1);
            screenUserControls = new List<PrefsByScreenUserControl>() { prefsByScreenUserControl1 };
            LoadValuesForTab(0);

            // 시계 HUD 오버레이 체크 여부에 따라 위치 콤보박스 활성화/비활성화 연동
            cbClockOverlay.CheckedChanged += (s, e) =>
            {
                cmbClockPosition.Enabled = cbClockOverlay.Checked;
            };
        }

        private void PreferencesForm_Load(object sender, EventArgs e)
        {
            cbCloseOnActivity.Checked = prefsManager.CloseOnActivity;
            cbMuteAudio.Checked = prefsManager.MuteAudio;
            cbInPrivate.Checked = prefsManager.InPrivate;
            cbClockOverlay.Checked = prefsManager.ShowClockOverlay;
            cmbClockPosition.Enabled = cbClockOverlay.Checked;

            // 1. 윈도우 시스템 테마(다크/라이트) 감지 및 실시간 변경 이벤트 등록
            RegisterThemeEvents();
            bool isLight = ThemeManager.CheckWindowsLightTheme();
            ThemeManager.IsLightTheme = isLight;
            ApplyTheme(isLight);

            // 2. 저장된 언어 설정 로드 (기본 ko)
            currentLanguage = !string.IsNullOrEmpty(prefsManager.Language) ? prefsManager.Language : "en";

            if (Screen.AllScreens.Length <= 1)
            {
                spanScreensButton.Enabled = false;
                mirrorScreensButton.Enabled = false;
                separateScreensButton.Enabled = false;
                spanScreensButton.Visible = false;
                mirrorScreensButton.Visible = false;
                separateScreensButton.Visible = false;
                lblSingleScreenNote.Visible = true;
            }
            else
            {
                SetMultiScreenButtonFromMode();
                ArrangeScreenTabs();
                SelectPrimaryScreenTab();
            }

            ApplyLanguage(currentLanguage);

            // 3. 백그라운드에서 GitHub 최신 릴리즈 비동기 확인
            CheckForUpdatesAsync();
        }

        private async void CheckForUpdatesAsync()
        {
            try
            {
                var release = await UpdateChecker.CheckForUpdateAsync();
                if (release != null && release.HasUpdate && !IsDisposed && IsHandleCreated)
                {
                    BeginInvoke((MethodInvoker)(() =>
                    {
                        btnUpdateNotice.Text = $"🚀 New: v{release.LatestVersion}";
                        btnUpdateNotice.Tag = release.ReleaseUrl;
                        updateNoticeShown = true;
                        btnUpdateNotice.Visible = true;
                        AdjustResponsiveLayout();
                    }));
                }
            }
            catch { }
        }

        private void RegisterThemeEvents()
        {
            if (!isThemeEventRegistered)
            {
                SystemEvents.UserPreferenceChanged += SystemEvents_UserPreferenceChanged;
                isThemeEventRegistered = true;
            }
        }

        public void CleanupThemeEvents()
        {
            if (isThemeEventRegistered)
            {
                SystemEvents.UserPreferenceChanged -= SystemEvents_UserPreferenceChanged;
                isThemeEventRegistered = false;
            }
        }

        private void SystemEvents_UserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            // Windows 테마(라이트/다크) 변경 감지 시 UI 스레드에서 즉시 전환
            if (e.Category == UserPreferenceCategory.General || e.Category == UserPreferenceCategory.Color)
            {
                if (IsHandleCreated && !IsDisposed)
                {
                    try
                    {
                        BeginInvoke((MethodInvoker)(() =>
                        {
                            bool isLight = ThemeManager.CheckWindowsLightTheme();
                            ThemeManager.IsLightTheme = isLight;
                            ApplyTheme(isLight);
                        }));
                    }
                    catch { }
                }
            }
        }

        /// <summary>
        /// 다크 모드 / 라이트 모드 테마 적용
        /// </summary>
        public void ApplyTheme(bool isLight)
        {
            var colors = ThemeManager.Colors;

            // 1. 폼 및 DWM 윈도우 타이틀바 테마 적용
            BackColor = colors.Background;
            ForeColor = colors.TextPrimary;
            ThemeManager.SetFormTitleBarTheme(Handle, isLight);

            // 2. 헤더 라벨
            lblTitle.ForeColor = colors.TextPrimary;
            lblSubtitle.ForeColor = colors.TextSecondary;

            // 3. 다중 모니터 카드
            multiScreenCard.BackColor = colors.CardBackground;
            multiScreenCard.BorderColor = colors.CardBorder;

            Color multiScreenTextColor = isSingleScreen ? colors.TextMuted : colors.TextPrimary;
            lblMultiScreen.ForeColor = colors.TextPrimary;
            lblSingleScreenNote.ForeColor = colors.TextSecondary;
            spanScreensButton.ForeColor = multiScreenTextColor;
            mirrorScreensButton.ForeColor = multiScreenTextColor;
            separateScreensButton.ForeColor = multiScreenTextColor;

            // 4. 탭 컨트롤 및 각 탭 페이지
            screenTabControl.BackColor = colors.Background;
            foreach (TabPage tab in screenTabControl.TabPages)
            {
                tab.BackColor = colors.CardBackground;
            }

            // 5. 하단 패널 및 컨트롤
            cbCloseOnActivity.ForeColor = colors.TextPrimary;
            cbMuteAudio.ForeColor = colors.TextPrimary;
            cbInPrivate.ForeColor = colors.TextPrimary;
            cbClockOverlay.ForeColor = colors.TextPrimary;
            cmbClockPosition.BackColor = colors.InputBackground;
            cmbClockPosition.ForeColor = colors.TextPrimary;

            btnExport.Invalidate();
            btnImport.Invalidate();
            btnUpdateNotice.Invalidate();

            // 6. 자식 화면 컨트롤들에 테마 전파
            if (screenUserControls != null)
            {
                foreach (var ctrl in screenUserControls)
                {
                    ctrl.ApplyTheme(isLight);
                }
            }

            // 전체 다시 그리기
            Invalidate(true);
        }

        public void ApplyLanguage(string lang)
        {
            currentLanguage = lang;
            prefsManager.Language = lang;
            bool isKo = (lang == "ko");

            btnLangKor.IsSelected = isKo;
            btnLangEng.IsSelected = !isKo;

            string ver = UpdateChecker.CurrentVersionString;
            Text = isKo ? $"웹 화면보호기 설정 v{ver}" : $"WebView2 Web Page Screensaver Settings v{ver}";
            lblTitle.Text = isKo ? $"WebView2 웹 화면보호기 v{ver}" : $"WebView2 Web Screensaver v{ver}";
            lblSubtitle.Text = isKo ? "웹사이트 및 대시보드를 고해상도 화면보호기로 출력합니다" : "Display websites and live dashboards with Microsoft WebView2";
            lblMultiScreen.Text = isKo ? "다중 모니터:" : "Multiple displays:";
            lblSingleScreenNote.Text = isKo
                ? "모니터가 1대만 감지되었습니다. 모니터를 추가하면 확장·복제·개별 모드를 선택할 수 있습니다."
                : "One display detected. Span, mirror and per-display modes appear when another monitor is connected.";

            btnExport.Text = isKo ? "설정 백업…" : "Export settings…";
            btnImport.Text = isKo ? "설정 복원…" : "Import settings…";
            screenModeTooltip.SetToolTip(btnExport, isKo ? "모든 설정과 URL 목록을 JSON 파일로 저장합니다" : "Save every setting and URL list to a JSON file");
            screenModeTooltip.SetToolTip(btnImport, isKo ? "백업한 JSON 파일에서 설정을 불러옵니다" : "Load settings from a previously exported JSON file");
            screenModeTooltip.SetToolTip(btnGithub, isKo ? "프로젝트 페이지 열기" : "Open the project page");

            spanScreensButton.Text = isKo ? "확장 (하나로 연결)" : "Span across all";
            mirrorScreensButton.Text = isKo ? "복제 (동일 출력)" : "Mirror on each";
            separateScreensButton.Text = isKo ? "개별 (모니터별 목록)" : "Separate list per display";

            screenModeTooltip.SetToolTip(spanScreensButton, isKo ? "모든 모니터를 하나의 큰 화면으로 합쳐서 표시합니다" : "Stretch one page across every monitor as a single canvas");
            screenModeTooltip.SetToolTip(mirrorScreensButton, isKo ? "모든 모니터에 똑같은 웹사이트를 동시에 복제 출력합니다" : "Show the same pages on every monitor");
            screenModeTooltip.SetToolTip(separateScreensButton, isKo ? "각 모니터마다 서로 다른 웹사이트 목록을 설정합니다" : "Give each monitor its own list of pages");

            cbCloseOnActivity.Text = isKo ? "사용자 활동 시 종료" : "Exit on user activity";
            cbMuteAudio.Text = isKo ? "오디오 음소거" : "Mute audio";
            cbInPrivate.Text = isKo ? "InPrivate 브라우징 사용" : "Use InPrivate browsing";
            cbClockOverlay.Text = isKo ? "시계 오버레이 표시" : "Show clock overlay";
            screenModeTooltip.SetToolTip(cbCloseOnActivity,
                isKo
                    ? "켜면 마우스나 키보드 입력 시 종료됩니다. 끄면 마우스 움직임에 닫기 버튼이 나타나고 Esc 키로 종료할 수 있습니다."
                    : "When on, mouse or keyboard activity exits. When off, mouse movement shows a Close button and Esc exits.");
            screenModeTooltip.SetToolTip(cbInPrivate, isKo ? "쿠키와 로그인 정보를 저장하지 않습니다" : "Don't keep cookies or sign-ins between runs");
            screenModeTooltip.SetToolTip(cmbClockPosition, isKo ? "시계가 표시될 화면 모서리" : "Screen corner for the clock");

            // 시계 HUD 모서리 위치 선택 콤보박스 항목 갱신 (선택 상태 보존). 순서는 ClockPosition 열거형과 일치해야 함
            int selectedClockIndex = cmbClockPosition.SelectedIndex >= 0
                ? cmbClockPosition.SelectedIndex
                : (int)prefsManager.ClockPositionPref;

            cmbClockPosition.Items.Clear();
            if (isKo)
            {
                cmbClockPosition.Items.AddRange(new object[] {
                    "우측 하단",
                    "좌측 하단",
                    "우측 상단",
                    "좌측 상단"
                });
            }
            else
            {
                cmbClockPosition.Items.AddRange(new object[] {
                    "Bottom right",
                    "Bottom left",
                    "Top right",
                    "Top left"
                });
            }
            cmbClockPosition.SelectedIndex = (selectedClockIndex >= 0 && selectedClockIndex < cmbClockPosition.Items.Count)
                ? selectedClockIndex
                : 0;

            cancelButton.Text = isKo ? "취소" : "Cancel";
            okButton.Text = isKo ? "저장 및 적용" : "Save & Apply";

            // 탭 이름 갱신
            UpdateTabTitles();

            // 자식 화면 컨트롤들에 언어 적용
            if (screenUserControls != null)
            {
                foreach (var ctrl in screenUserControls)
                {
                    ctrl.ApplyLanguage(lang);
                }
            }

            // 언어별 텍스트 길이 변화에 맞춰 전체 레이아웃 재계산
            AdjustResponsiveLayout();
        }

        /// <summary>
        /// Re-runs the measured layout (kept public for callers such as the asset generator).
        /// </summary>
        public void AdjustResponsiveLayout()
        {
            PerformLayout();
            Invalidate(true);
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            LayoutShell();
        }

        /// <summary>
        /// Positions every top-level control from measured preferred sizes (scaled by system DPI),
        /// so labels never clip regardless of language, font size, or display scaling.
        /// </summary>
        // The form only ever scrolls vertically; never let focus changes shift content sideways.
        protected override Point ScrollToControl(Control activeControl)
        {
            return new Point(0, base.ScrollToControl(activeControl).Y);
        }

        private void LayoutShell()
        {
            if (isLayingOut || headerPanel == null || bottomPanel == null || screenTabControl == null) return;
            isLayingOut = true;
            try
            {
                int margin = S(24);
                int gap = S(8);
                int width = Math.Max(S(200), ClientSize.Width - margin * 2);

                // ── Header ──────────────────────────────────────────────
                int controlHeight = Math.Max(btnGithub.GetPreferredSize(Size.Empty).Height, btnLangEng.GetPreferredSize(Size.Empty).Height);
                int right = width;
                PlaceRight(btnGithub, ref right, controlHeight, gap);

                btnLangEng.MinimumWidth = 64;
                btnLangKor.MinimumWidth = 64;
                int langW = Math.Max(btnLangEng.GetPreferredSize(Size.Empty).Width, btnLangKor.GetPreferredSize(Size.Empty).Width);
                btnLangEng.Bounds = new Rectangle(0, 0, langW, controlHeight);
                btnLangKor.Bounds = new Rectangle(langW + S(2), 0, langW, controlHeight);
                int langPanelW = langW * 2 + S(2);
                langPanel.Bounds = new Rectangle(right - langPanelW, 0, langPanelW, controlHeight);
                right = langPanel.Left - gap;

                if (updateNoticeShown)
                {
                    PlaceRight(btnUpdateNotice, ref right, controlHeight, gap);
                }

                int textWidth = Math.Max(S(80), right - S(8));
                int titleH = TextRenderer.MeasureText("Ag", lblTitle.Font).Height;
                int subH = TextRenderer.MeasureText("Ag", lblSubtitle.Font).Height;
                lblTitle.AutoSize = false;
                lblSubtitle.AutoSize = false;
                lblTitle.AutoEllipsis = true;
                lblSubtitle.AutoEllipsis = true;
                lblTitle.Bounds = new Rectangle(0, 0, textWidth, titleH);
                lblSubtitle.Bounds = new Rectangle(S(1), titleH + S(2), textWidth, subH);
                int headerH = Math.Max(lblSubtitle.Bottom, controlHeight);
                headerPanel.Bounds = new Rectangle(margin, S(18), width, headerH);

                // ── Multiple displays card ─────────────────────────────
                int padX = S(16), padY = S(10);
                int innerW = width - padX * 2;
                lblMultiScreen.AutoSize = false;
                Size labelSize = TextRenderer.MeasureText(lblMultiScreen.Text, lblMultiScreen.Font);
                int rowH = Math.Max(labelSize.Height, spanScreensButton.GetPreferredSize(Size.Empty).Height);
                lblMultiScreen.Bounds = new Rectangle(padX, padY, labelSize.Width, rowH);
                lblMultiScreen.TextAlign = ContentAlignment.MiddleLeft;

                int x = lblMultiScreen.Right + S(16);
                int y = padY;
                if (isSingleScreen)
                {
                    lblSingleScreenNote.TextAlign = ContentAlignment.MiddleLeft;
                    lblSingleScreenNote.Bounds = new Rectangle(x, y, Math.Max(S(40), padX + innerW - x), rowH);
                }
                else
                {
                    foreach (var radio in new Control[] { spanScreensButton, mirrorScreensButton, separateScreensButton })
                    {
                        radio.AutoSize = false;
                        Size pref = radio.GetPreferredSize(Size.Empty);
                        if (x + pref.Width > padX + innerW && x > lblMultiScreen.Right + S(16))
                        {
                            x = lblMultiScreen.Right + S(16);
                            y += rowH + S(4);
                        }
                        radio.Bounds = new Rectangle(x, y, Math.Min(pref.Width, padX + innerW - x), rowH);
                        x = radio.Right + S(20);
                    }
                }
                multiScreenCard.Bounds = new Rectangle(margin, headerPanel.Bottom + S(14), width, y + rowH + padY);

                // ── Bottom: global options + actions ──────────────────
                Control[] col1 = { cbCloseOnActivity, cbInPrivate };
                Control[] col2 = { cbMuteAudio, cbClockOverlay };
                int checkH = cbCloseOnActivity.GetPreferredSize(Size.Empty).Height;
                int comboW = Math.Max(S(130), cmbClockPosition.PreferredItemWidth);
                int optRowH = Math.Max(checkH, cmbClockPosition.Height);
                int col1W = 0;
                foreach (var c in col1) col1W = Math.Max(col1W, c.GetPreferredSize(Size.Empty).Width);
                int col2X = col1W + S(40);

                for (int i = 0; i < 2; i++)
                {
                    int rowY = i * (optRowH + S(6));
                    col1[i].AutoSize = false;
                    col1[i].Bounds = new Rectangle(0, rowY + (optRowH - checkH) / 2, col1W, checkH);
                    col2[i].AutoSize = false;
                    Size p2 = col2[i].GetPreferredSize(Size.Empty);
                    col2[i].Bounds = new Rectangle(col2X, rowY + (optRowH - checkH) / 2, p2.Width, checkH);
                }
                int comboX = cbClockOverlay.Right + S(8);
                cmbClockPosition.Bounds = new Rectangle(comboX, optRowH + S(6) + (optRowH - cmbClockPosition.Height) / 2,
                    Math.Min(comboW, Math.Max(S(80), width - comboX)), cmbClockPosition.Height);

                int optionsH = optRowH * 2 + S(6);
                int actionsY = optionsH + S(18);
                int actionH = Math.Max(okButton.GetPreferredSize(Size.Empty).Height, S(34));

                int actionRight = width;
                PlaceRight(okButton, ref actionRight, actionH, gap, actionsY);
                PlaceRight(cancelButton, ref actionRight, actionH, gap, actionsY);

                int actionLeft = 0;
                foreach (var b in new ModernButton[] { btnExport, btnImport })
                {
                    Size pref = b.GetPreferredSize(Size.Empty);
                    b.Bounds = new Rectangle(actionLeft, actionsY, pref.Width, actionH);
                    actionLeft = b.Right + gap;
                }

                int bottomH = actionsY + actionH;

                // ── Tabs fill the remaining space, but never shrink below what the active page needs ─
                int tabTop = multiScreenCard.Bottom + S(14);
                int tabChrome = screenTabControl.Height - screenTabControl.DisplayRectangle.Height;
                if (tabChrome <= 0) tabChrome = S(36);
                int pageNeeds = 0;
                if (screenUserControls != null)
                {
                    foreach (var uc in screenUserControls) pageNeeds = Math.Max(pageNeeds, uc.MinimumContentHeight);
                }
                int minTabH = Math.Max(S(160), pageNeeds + tabChrome + screenTabPage1.Padding.Vertical + S(4));
                int bottomTop = Math.Max(ClientSize.Height - S(18) - bottomH, tabTop + minTabH + S(16));
                bottomPanel.Bounds = new Rectangle(margin, bottomTop, width, bottomH);
                screenTabControl.Bounds = new Rectangle(margin, tabTop, width, bottomPanel.Top - S(16) - tabTop);

                int requiredH = bottomPanel.Bottom + S(18);
                Size minScroll = requiredH > ClientSize.Height ? new Size(0, requiredH) : Size.Empty;
                if (AutoScrollMinSize != minScroll)
                {
                    AutoScrollMinSize = minScroll;
                    // The scrollbar changes ClientSize.Width; lay out again once it has settled.
                    if (IsHandleCreated) BeginInvoke((Action)PerformLayout);
                }

                // Bounds above are in content coordinates; shift them by the current scroll offset.
                Point scroll = AutoScrollPosition;
                if (scroll != Point.Empty)
                {
                    foreach (Control c in new Control[] { headerPanel, multiScreenCard, screenTabControl, bottomPanel })
                    {
                        c.Location = new Point(c.Left + scroll.X, c.Top + scroll.Y);
                    }
                }
            }
            finally
            {
                isLayingOut = false;
            }
        }

        private static void PlaceRight(ModernButton button, ref int right, int height, int gap, int top = 0)
        {
            Size pref = button.GetPreferredSize(Size.Empty);
            button.Bounds = new Rectangle(right - pref.Width, top, pref.Width, height);
            right = button.Left - gap;
        }

        private void btnLangKor_Click(object sender, EventArgs e)
        {
            ApplyLanguage("ko");
        }

        private void btnLangEng_Click(object sender, EventArgs e)
        {
            ApplyLanguage("en");
        }

        /// <summary>
        /// 빌드 시 자동 스크린샷 캡처를 위해 개인 URL 대신 안전한 예시 URL을 주입하고 화면을 정돈합니다.
        /// </summary>
        public void PrepareForScreenshot(string exampleUrl = "https://example.com/screensaver")
        {
            prefsManager.MultiScreenMode = PreferencesManager.MultiScreenModeItem.Separate;
            prefsManager.ResetEffectiveScreensList();
            SetMultiScreenButtonFromMode();
            ArrangeScreenTabs();

            if (screenUserControls != null)
            {
                foreach (var control in screenUserControls)
                {
                    control.lvUrls.Items.Clear();
                    control.lvUrls.Items.Add(exampleUrl);
                    control.nudRotationInterval.Value = 30;
                    control.cmbZoom.SelectedItem = "100%";
                    control.cbRandomize.Checked = false;
                    control.RefreshListState();
                }
            }

            SelectPrimaryScreenTab();
            cbCloseOnActivity.Checked = true;
            cbMuteAudio.Checked = true;
            cbInPrivate.Checked = true;
            cbClockOverlay.Checked = true;
            cmbClockPosition.Enabled = true;
            cmbClockPosition.SelectedIndex = 0;
            updateNoticeShown = false;
            btnUpdateNotice.Visible = false;
            ApplyLanguage("en");
        }

        /// <summary>
        /// 스크린샷 및 시연용으로 새 버전 업데이트 알림 배지를 활성화합니다.
        /// </summary>
        public void SetUpdateNoticeForDemo(string version = "1.0.8", string url = "https://github.com/muro-dot/Webview2_WebPage_Screensaver_for_Windows/releases")
        {
            btnUpdateNotice.Text = $"🚀 New: v{version}";
            btnUpdateNotice.Tag = url;
            updateNoticeShown = true;
            btnUpdateNotice.Visible = true;
            btnUpdateNotice.BringToFront();
            AdjustResponsiveLayout();
        }

        public void HideUpdateNotice()
        {
            updateNoticeShown = false;
            btnUpdateNotice.Visible = false;
            AdjustResponsiveLayout();
        }

        private void LoadValuesForTab(int screenNum)
        {
            if (screenNum < screenUserControls.Count)
            {
                var currentPrefsUserControl = screenUserControls[screenNum];
                loadUrlsForTabToControl(screenNum, currentPrefsUserControl);
                currentPrefsUserControl.nudRotationInterval.Value = Math.Max(1, prefsManager.GetRotationIntervalByScreen(screenNum));
                currentPrefsUserControl.cbRandomize.Checked = prefsManager.GetRandomizeFlagByScreen(screenNum);

                // 줌 팩터 반영
                int zoom = prefsManager.GetZoomFactorByScreen(screenNum);
                string zoomStr = $"{zoom}%";
            // 백업에만 있는 배율도 목록에 넣어 다시 저장할 때 100%로 바뀌지 않게 한다.
            var zoomBox = currentPrefsUserControl.cmbZoom;
            if (!zoomBox.Items.Contains(zoomStr)) zoomBox.Items.Add(zoomStr);
            zoomBox.SelectedItem = zoomStr;

                currentPrefsUserControl.ApplyLanguage(currentLanguage);
            }
        }

        private void UpdateTabTitles()
        {
            bool isKo = (currentLanguage == "ko");
            switch (prefsManager.MultiScreenMode)
            {
                case PreferencesManager.MultiScreenModeItem.Span:
                    if (screenTabControl.TabPages.Count > 0)
                        screenTabControl.TabPages[0].Text = isKo ? "통합 화면" : "Composite Display";
                    break;

                case PreferencesManager.MultiScreenModeItem.Mirror:
                    if (screenTabControl.TabPages.Count > 0)
                        screenTabControl.TabPages[0].Text = isKo ? "모든 모니터 (복제)" : "All Displays (Mirrored)";
                    break;

                case PreferencesManager.MultiScreenModeItem.Separate:
                    for (int i = 0; i < screenTabControl.TabPages.Count; i++)
                    {
                        string primaryIndicator = (i < Screen.AllScreens.Length && Screen.AllScreens[i].Primary)
                            ? (isKo ? " (기본)" : " (Primary)")
                            : string.Empty;
                        string prefix = isKo ? "화면" : "Screen";
                        screenTabControl.TabPages[i].Text = string.Format("{0} {1}{2}", prefix, i + 1, primaryIndicator);
                    }
                    break;
            }
        }

        private void ArrangeScreenTabs()
        {
            switch (prefsManager.MultiScreenMode)
            {
                case PreferencesManager.MultiScreenModeItem.Span:
                    RemoveExtraTabPages();
                    screenUserControls = new List<PrefsByScreenUserControl>() { prefsByScreenUserControl1 };
                    LoadValuesForTab(0);
                    break;

                case PreferencesManager.MultiScreenModeItem.Mirror:
                    RemoveExtraTabPages();
                    screenUserControls = new List<PrefsByScreenUserControl>() { prefsByScreenUserControl1 };
                    LoadValuesForTab(0);
                    break;

                case PreferencesManager.MultiScreenModeItem.Separate:
                    for (int i = 0; i < Screen.AllScreens.Length; i++)
                    {
                        TabPage tabPage = null; 

                        if (i >= screenTabControl.TabPages.Count)
                        {
                            tabPage = new TabPage();
                            tabPage.BackColor = ThemeManager.Colors.CardBackground;
                            tabPage.Padding = new Padding(UiScale.S(14));
                            screenTabControl.TabPages.Add(tabPage);

                            if (i > 0)
                            {
                                var prefsByScreenUserControl = new PrefsByScreenUserControl
                                {
                                    Name = string.Format("prefsByScreenUserControl{0}", i + 1),
                                    Dock = DockStyle.Fill,
                                    BackColor = ThemeManager.Colors.CardBackground,
                                    Font = new Font("Segoe UI", 9f)
                                };
                                prefsByScreenUserControl.lvUrls.ContextMenuStrip =
                                    prefsByScreenUserControl1.lvUrls.ContextMenuStrip;
                                prefsByScreenUserControl.ApplyTheme(ThemeManager.IsLightTheme);
                                WireScreenControl(prefsByScreenUserControl);
                                screenUserControls.Add(prefsByScreenUserControl);
                                tabPage.Controls.Add(prefsByScreenUserControl);
                            }
                        }
                        else if (screenTabControl.TabPages.Count == 1)
                        {
                            tabPage = screenTabControl.TabPages[0];
                            screenUserControls = new List<PrefsByScreenUserControl>() { prefsByScreenUserControl1 };
                        }

                        LoadValuesForTab(i);
                    }
                    break;
            }

            UpdateTabTitles();
        }

        private void RemoveExtraTabPages()
        {
            while (screenTabControl.TabPages.Count > 1)
            {
                TabPage page = screenTabControl.TabPages[screenTabControl.TabPages.Count - 1];
                screenTabControl.TabPages.Remove(page);
                foreach (Control child in page.Controls)
                {
                    if (child is PrefsByScreenUserControl uc)
                    {
                        // The context menu is shared with the first page and must outlive this one.
                        uc.lvUrls.ContextMenuStrip = null;
                        screenUserControls?.Remove(uc);
                    }
                }
                page.Dispose();
            }
        }

        private void WireScreenControl(PrefsByScreenUserControl uc)
        {
            uc.PreviewInPrivate = () => cbInPrivate.Checked;
            uc.MinimumContentHeightChanged += (s, e) =>
            {
                if (!isLayingOut && IsHandleCreated && !IsDisposed)
                {
                    BeginInvoke((MethodInvoker)(() => { if (!IsDisposed) PerformLayout(); }));
                }
            };
        }

        /// <summary>
        /// In Separate mode, open on the primary display's tab (which isn't always screen 1).
        /// </summary>
        private void SelectPrimaryScreenTab()
        {
            if (prefsManager.MultiScreenMode != PreferencesManager.MultiScreenModeItem.Separate) return;
            Screen[] screens = Screen.AllScreens;
            for (int i = 0; i < screens.Length && i < screenTabControl.TabPages.Count; i++)
            {
                if (screens[i].Primary)
                {
                    screenTabControl.SelectedIndex = i;
                    return;
                }
            }
        }

        private void SetMultiScreenButtonFromMode()
        {
            switch (prefsManager.MultiScreenMode)
            {
                case PreferencesManager.MultiScreenModeItem.Span:
                    spanScreensButton.Checked = true;
                    break;
                case PreferencesManager.MultiScreenModeItem.Mirror:
                    mirrorScreensButton.Checked = true;
                    break;
                case PreferencesManager.MultiScreenModeItem.Separate:
                    separateScreensButton.Checked = true;
                    break;
            }
        }

        private void setMultiScreenModeFromButtonState()
        {
            if (spanScreensButton.Checked)
            {
                prefsManager.MultiScreenMode = PreferencesManager.MultiScreenModeItem.Span;
            }
            else if (mirrorScreensButton.Checked)
            {
                prefsManager.MultiScreenMode = PreferencesManager.MultiScreenModeItem.Mirror;
            }
            else
            {
                prefsManager.MultiScreenMode = PreferencesManager.MultiScreenModeItem.Separate;
            }

            prefsManager.ResetEffectiveScreensList();
        }

        private void readBackValuesFromUI()
        {
            try
            {
                prefsManager.CloseOnActivity = cbCloseOnActivity.Checked;
                prefsManager.MuteAudio = cbMuteAudio.Checked;
                prefsManager.InPrivate = cbInPrivate.Checked;
                prefsManager.ShowClockOverlay = cbClockOverlay.Checked;
                if (cmbClockPosition.SelectedIndex >= 0)
                {
                    prefsManager.ClockPositionPref = (PreferencesManager.ClockPosition)cmbClockPosition.SelectedIndex;
                }
                prefsManager.Language = currentLanguage;

                for (var i = 0; i < screenUserControls.Count; i++)
                {
                    var currentPrefsUserControl = screenUserControls[i];
                    List<string> urls = (from ListViewItem lvUrlsItem in currentPrefsUserControl.lvUrls.Items
                        select PreferencesManager.NormalizeUrl(lvUrlsItem.Text))
                        .Where(u => u.Length > 0).ToList();
                    prefsManager.SetUrlsForScreen(i, urls);
                    prefsManager.SetRotationIntervalForScreen(i,
                        (int) currentPrefsUserControl.nudRotationInterval.Value);
                    prefsManager.SetRandomizeFlagForScreen(i, currentPrefsUserControl.cbRandomize.Checked);

                    if (currentPrefsUserControl.cmbZoom.SelectedItem != null)
                    {
                        string zoomStr = currentPrefsUserControl.cmbZoom.SelectedItem.ToString().TrimEnd('%');
                        if (int.TryParse(zoomStr, out int z))
                        {
                            prefsManager.SetZoomFactorForScreen(i, z);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
        }

        private void loadUrlsForTabToControl(int screenNum, PrefsByScreenUserControl currentPrefsUserControl)
        {
            currentPrefsUserControl.lvUrls.Items.Clear();

            var urls = prefsManager.GetUrlsByScreen(screenNum);

            foreach (var url in urls)
            {
                currentPrefsUserControl.lvUrls.Items.Add(url);
            }
            currentPrefsUserControl.RefreshListState();
        }

        protected override void OnClosed(EventArgs e)
        {
            CleanupThemeEvents();

            if (DialogResult == DialogResult.OK)
            {
                try
                {
                    readBackValuesFromUI();
                    prefsManager.SavePreferences();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[PreferencesForm.OnClosed] 설정 저장 중 오류: {ex.Message}");
                }
            }

            base.OnClosed(e);
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            readBackValuesFromUI();
            ConfigExportImport.ExportToFile(prefsManager, this, currentLanguage);
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            // 부분 백업에 없는 항목은 아직 저장하지 않은 화면의 값을 유지한다.
            readBackValuesFromUI();
            if (ConfigExportImport.ImportFromFile(prefsManager, this, currentLanguage))
            {
                cbCloseOnActivity.Checked = prefsManager.CloseOnActivity;
                cbMuteAudio.Checked = prefsManager.MuteAudio;
                cbInPrivate.Checked = prefsManager.InPrivate;
                cbClockOverlay.Checked = prefsManager.ShowClockOverlay;
                cmbClockPosition.Enabled = cbClockOverlay.Checked;
                cmbClockPosition.SelectedIndex = (int)prefsManager.ClockPositionPref;
                currentLanguage = prefsManager.Language ?? "en";
                SetMultiScreenButtonFromMode();
                ArrangeScreenTabs();
                SelectPrimaryScreenTab();
                ApplyLanguage(currentLanguage);
            }
        }

        private void btnUpdateNotice_Click(object sender, EventArgs e)
        {
            string url = btnUpdateNotice.Tag?.ToString();
            if (!string.IsNullOrEmpty(url))
            {
                try { System.Diagnostics.Process.Start(url); } catch { }
            }
        }

        private void btnGithub_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("https://github.com/muro-dot/Webview2_WebPage_Screensaver_for_Windows");
            }
            catch { }
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void anyMultiScreenModeButton_Click(object sender, EventArgs e)
        {
            readBackValuesFromUI();
            setMultiScreenModeFromButtonState();
            ArrangeScreenTabs();
            SelectPrimaryScreenTab();
        }
    }
}
