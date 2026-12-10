using System;
using System.Drawing;
using System.Windows.Forms;

namespace Web_Page_Screensaver
{
    public partial class PrefsByScreenUserControl : UserControl
    {
        private ListViewItem newlyAddedItem = null;
        private string currentLanguage = "en";
        private Action themeChangeHandler;
        private bool isLayingOut = false;

        private readonly Label lblListTitle = new Label { AutoSize = false, AutoEllipsis = true, TextAlign = ContentAlignment.MiddleLeft };
        private readonly Label lblListHint = new Label { AutoSize = false, AutoEllipsis = true, TextAlign = ContentAlignment.MiddleLeft };
        private readonly Label lblEmpty = new Label { AutoSize = false, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Cursor = Cursors.Hand, Visible = false };

        private static int S(int px) => UiScale.S(px);

        /// <summary>Height needed to show the list, every action button, and the options card without overlap.</summary>
        public int MinimumContentHeight { get; private set; }
        public event EventHandler MinimumContentHeightChanged;

        /// <summary>Whether previews should use a throwaway browser profile, like the screensaver does in InPrivate mode.</summary>
        public Func<bool> PreviewInPrivate { get; set; }

        public PrefsByScreenUserControl()
        {
            InitializeComponent();

            lblListTitle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblListHint.Font = new Font("Segoe UI", 8.5f);
            lblEmpty.Font = new Font("Segoe UI", 9.5f);
            lblEmpty.Click += (s, e) => btnAddUrl_Click(s, e);
            Controls.Add(lblListTitle);
            Controls.Add(lblListHint);
            listCard.Controls.Add(lblEmpty);
            lblEmpty.BringToFront();
            listCard.Padding = new Padding(S(6));

            // LayoutControls owns all positions; designer anchors would fight it on resize.
            foreach (Control container in new Control[] { this, optionsCard })
            {
                foreach (Control child in container.Controls)
                {
                    child.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                }
            }

            // Tab order follows the visual order: list, primary action, item actions, ordering, delete, options
            listCard.TabIndex = 0;
            btnAddUrl.TabIndex = 1;
            btnEdit.TabIndex = 2;
            btnPreview.TabIndex = 3;
            btnUp.TabIndex = 4;
            btnDown.TabIndex = 5;
            btnDelete.TabIndex = 6;
            optionsCard.TabIndex = 7;
            lblRotation.TabIndex = 0;
            nudRotationInterval.TabIndex = 1;
            lblSeconds.TabIndex = 2;
            lblZoom.TabIndex = 3;
            cmbZoom.TabIndex = 4;
            cbRandomize.TabIndex = 5;

            lvUrls.SelectedIndexChanged += (s, e) => UpdateButtonStates();
            nudRotationInterval.Minimum = PreferencesManager.MinIntervalSeconds;
            nudRotationInterval.Maximum = PreferencesManager.MaxIntervalSeconds;

            ApplyModernStyles();

            themeChangeHandler = () => ApplyTheme(ThemeManager.IsLightTheme);
            ThemeManager.ThemeChanged += themeChangeHandler;

            ApplyTheme(ThemeManager.IsLightTheme);
            ApplyLanguage(currentLanguage);
        }

        public void ApplyTheme(bool isLight)
        {
            var colors = ThemeManager.Colors;

            BackColor = colors.CardBackground;

            lblListTitle.ForeColor = colors.TextPrimary;
            lblListHint.ForeColor = colors.TextSecondary;
            lblEmpty.BackColor = colors.InputBackground;
            lblEmpty.ForeColor = colors.TextSecondary;

            // URL 목록 영역
            listCard.BackColor = colors.InputBackground;
            listCard.BorderColor = colors.CardBorder;
            lvUrls.BackColor = colors.InputBackground;
            lvUrls.ForeColor = colors.TextPrimary;

            // 하단 회전 주기 옵션 카드
            optionsCard.BackColor = colors.CardBackground;
            optionsCard.BorderColor = colors.CardBorder;
            nudRotationInterval.BackColor = colors.InputBackground;
            nudRotationInterval.ForeColor = colors.TextPrimary;

            // 라벨 및 체크박스 텍스트 색상
            lblRotation.ForeColor = colors.TextPrimary;
            lblSeconds.ForeColor = colors.TextSecondary;
            lblZoom.ForeColor = colors.TextPrimary;
            cbRandomize.ForeColor = colors.TextPrimary;

            // 컨트롤들 다시 그리기
            Invalidate(true);
        }

        private void ApplyModernStyles()
        {
            // ListView 컬럼 폭을 목록 폭에 맞춤 (가로 스크롤 방지)
            lvUrls.Resize += (s, e) => FitUrlColumn();
            FitUrlColumn();

            // 콤보박스 기본 선택 (100%)
            if (cmbZoom.SelectedIndex < 0)
            {
                cmbZoom.SelectedIndex = 1; // 100%
            }
        }

        private void FitUrlColumn()
        {
            if (lvUrls.Columns.Count > 0)
            {
                lvUrls.Columns[0].Width = Math.Max(S(120), lvUrls.ClientSize.Width - S(4));
            }
        }

        public void ApplyLanguage(string lang)
        {
            currentLanguage = lang;
            bool isKo = (lang == "ko");

            btnAddUrl.Text = isKo ? "＋ URL 추가" : "＋ Add URL";
            btnEdit.Text = isKo ? "수정" : "Edit";
            btnPreview.Text = isKo ? "미리보기" : "Preview";
            btnUp.Text = isKo ? "↑ 위로" : "↑ Move up";
            btnDown.Text = isKo ? "↓ 아래로" : "↓ Move down";
            btnDelete.Text = isKo ? "삭제" : "Delete";

            lblRotation.Text = isKo ? "페이지 전환 간격" : "Show each page for";
            lblSeconds.Text = isKo ? "초" : "seconds";
            lblZoom.Text = isKo ? "페이지 배율" : "Page zoom";
            cbRandomize.Text = isKo ? "무작위 순서" : "Shuffle order";

            lblListHint.Text = isKo
                ? "더블클릭 또는 F2: 수정 · Del: 삭제 · Alt+↑/↓: 순서 변경"
                : "Double-click or F2 to edit · Del to remove · Alt+↑/↓ to reorder";
            lblEmpty.Text = isKo
                ? "아직 페이지가 없습니다.\n여기를 클릭하거나 Insert 키를 눌러 웹사이트를 추가하세요."
                : "No pages yet.\nClick here or press Insert to add a website.";

            urlButtonsTooltip.SetToolTip(btnUp, isKo ? "선택한 URL을 위로 이동합니다 (Alt+↑)" : "Move the selected pages up (Alt+↑)");
            urlButtonsTooltip.SetToolTip(btnDown, isKo ? "선택한 URL을 아래로 이동합니다 (Alt+↓)" : "Move the selected pages down (Alt+↓)");
            urlButtonsTooltip.SetToolTip(btnAddUrl, isKo ? "목록에 새 사이트 URL을 추가하고 바로 편집합니다 (Insert)" : "Add a new page and type its address (Insert)");
            urlButtonsTooltip.SetToolTip(btnEdit, isKo ? "선택한 URL을 목록에서 직접 수정합니다 (F2 / 더블클릭)" : "Edit the selected address in place (F2 or double-click)");
            urlButtonsTooltip.SetToolTip(btnPreview, isKo ? "선택한 URL을 화면보호기 창으로 미리 봅니다" : "Open the selected page in a preview window");
            urlButtonsTooltip.SetToolTip(btnDelete, isKo ? "선택한 URL을 삭제합니다 (Del)" : "Remove the selected pages (Del)");
            urlButtonsTooltip.SetToolTip(nudRotationInterval, isKo ? "각 페이지를 보여줄 시간(초)" : "How long each page stays on screen before the next one");

            RefreshListState();
        }

        /// <summary>
        /// Updates the page count, empty state, and which actions are available.
        /// Call after the URL list is changed from outside this control.
        /// </summary>
        public void RefreshListState()
        {
            bool isKo = (currentLanguage == "ko");
            int count = lvUrls.Items.Count;
            lblListTitle.Text = isKo ? $"표시할 페이지 ({count})" : $"Pages to show ({count})";
            lblEmpty.Visible = count == 0;
            if (count == 0) lblEmpty.BringToFront();
            UpdateButtonStates();
            AdjustOptionsLayout();
        }

        private void UpdateButtonStates()
        {
            int selected = lvUrls.SelectedIndices.Count;
            bool canUp = false, canDown = false, gap = false;
            for (int i = 0; i < lvUrls.Items.Count; i++)
            {
                if (!lvUrls.Items[i].Selected) gap = true;
                else if (gap) { canUp = true; break; }
            }
            gap = false;
            for (int i = lvUrls.Items.Count - 1; i >= 0; i--)
            {
                if (!lvUrls.Items[i].Selected) gap = true;
                else if (gap) { canDown = true; break; }
            }

            btnEdit.Enabled = selected == 1;
            btnPreview.Enabled = selected == 1;
            btnDelete.Enabled = selected > 0;
            btnUp.Enabled = canUp;
            btnDown.Enabled = canDown;
        }

        /// <summary>
        /// Re-runs the measured layout after text changes (language switch, list count).
        /// </summary>
        public void AdjustOptionsLayout()
        {
            PerformLayout();
            Invalidate(true);
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            LayoutControls();
        }

        /// <summary>
        /// Lays out the list, action column, and per-display options from measured text so nothing clips at any DPI.
        /// </summary>
        private void LayoutControls()
        {
            if (isLayingOut || lvUrls == null || ClientSize.Width <= 0) return;
            isLayingOut = true;
            try
            {
                int width = ClientSize.Width;
                int height = ClientSize.Height;

                // ── Action column (width fits the longest label) ──────────
                var columnButtons = new[] { btnAddUrl, btnEdit, btnPreview, btnUp, btnDown, btnDelete };
                int buttonW = S(120);
                int buttonH = S(32);
                foreach (var b in columnButtons)
                {
                    Size pref = b.GetPreferredSize(Size.Empty);
                    buttonW = Math.Max(buttonW, pref.Width);
                    buttonH = Math.Max(buttonH, pref.Height);
                }
                int columnX = width - buttonW;

                // ── Header row ─────────────────────────────────────────────
                int titleH = TextRenderer.MeasureText("Ag", lblListTitle.Font).Height;
                int titleW = TextRenderer.MeasureText(lblListTitle.Text, lblListTitle.Font).Width + S(4);
                int headerH = titleH + S(2);
                lblListTitle.Bounds = new Rectangle(0, 0, titleW, headerH);
                int hintX = lblListTitle.Right + S(12);
                lblListHint.Bounds = new Rectangle(hintX, 0, Math.Max(0, columnX - S(12) - hintX), headerH);
                lblListHint.Visible = lblListHint.Width > S(120);

                // ── Options card (wraps "Shuffle" to a second row if needed) ─
                int padX = S(14), padY = S(10);
                int inputH = Math.Max(nudRotationInterval.PreferredHeight, cmbZoom.Height);
                int checkH = cbRandomize.GetPreferredSize(Size.Empty).Height;
                int rowH = Math.Max(inputH, checkH);

                int x = padX;
                x = PlaceLabel(lblRotation, x, padY, rowH) + S(8);
                nudRotationInterval.Bounds = new Rectangle(x, padY + (rowH - nudRotationInterval.PreferredHeight) / 2,
                    Math.Max(S(64), TextRenderer.MeasureText("86400", nudRotationInterval.Font).Width + S(30)), nudRotationInterval.PreferredHeight);
                x = nudRotationInterval.Right + S(6);
                x = PlaceLabel(lblSeconds, x, padY, rowH) + S(28);
                x = PlaceLabel(lblZoom, x, padY, rowH) + S(8);
                int zoomW = Math.Max(S(80), cmbZoom.PreferredItemWidth);
                cmbZoom.Bounds = new Rectangle(x, padY + (rowH - cmbZoom.Height) / 2, zoomW, cmbZoom.Height);
                x = cmbZoom.Right + S(28);

                cbRandomize.AutoSize = false;
                int shuffleW = cbRandomize.GetPreferredSize(Size.Empty).Width;
                int y = padY;
                if (x + shuffleW > width - padX)
                {
                    x = padX;
                    y += rowH + S(6);
                }
                cbRandomize.Bounds = new Rectangle(x, y + (rowH - checkH) / 2, shuffleW, checkH);
                int optionsH = y + rowH + padY;
                optionsCard.Bounds = new Rectangle(0, height - optionsH, width, optionsH);

                // ── List + buttons ─────────────────────────────────────────
                int top = headerH + S(8);
                int listBottom = optionsCard.Top - S(12);
                listCard.Bounds = new Rectangle(0, top, Math.Max(S(120), columnX - S(12)), Math.Max(S(60), listBottom - top));

                int by = top;
                int groupGap = S(14), itemGap = S(6);
                foreach (var b in columnButtons)
                {
                    if (b == btnUp || b == btnDelete) by += groupGap - itemGap;
                    b.Bounds = new Rectangle(columnX, by, buttonW, buttonH);
                    by = b.Bottom + itemGap;
                }

                int minHeight = Math.Max(top + S(60), by - itemGap) + S(12) + optionsH;
                if (minHeight != MinimumContentHeight)
                {
                    MinimumContentHeight = minHeight;
                    MinimumContentHeightChanged?.Invoke(this, EventArgs.Empty);
                }
            }
            finally
            {
                isLayingOut = false;
            }
        }

        private static int PlaceLabel(Label label, int x, int top, int rowH)
        {
            label.AutoSize = false;
            label.TextAlign = ContentAlignment.MiddleLeft;
            Size size = TextRenderer.MeasureText(label.Text, label.Font);
            label.Bounds = new Rectangle(x, top, size.Width, rowH);
            return label.Right;
        }

        #region URL 추가 / 수정 / 삭제 (인라인 편집 지원)

        /// <summary>
        /// 새 URL 항목을 목록 끝에 추가하고 즉시 인라인 편집 모드로 진입합니다.
        /// </summary>
        private void btnAddUrl_Click(object sender, EventArgs e)
        {
            var item = new ListViewItem("https://");
            lvUrls.Items.Add(item);

            // 포커스 및 선택
            foreach (ListViewItem old in lvUrls.SelectedItems)
            {
                old.Selected = false;
            }
            item.Selected = true;
            item.Focused = true;
            item.EnsureVisible();

            newlyAddedItem = item;
            RefreshListState();

            // UI 스레드 디스패치로 안전하게 인라인 편집 시작
            BeginInvoke((MethodInvoker)(() =>
            {
                if (item != null && item.ListView != null && !item.ListView.IsDisposed)
                {
                    item.BeginEdit();
                }
            }));
        }

        /// <summary>
        /// 선택된 항목의 인라인 편집을 시작합니다.
        /// </summary>
        private void btnEdit_Click(object sender, EventArgs e)
        {
            StartEditSelected();
        }

        private void lvUrls_DoubleClick(object sender, EventArgs e)
        {
            StartEditSelected();
        }

        private void StartEditSelected()
        {
            if (lvUrls.SelectedItems.Count > 0)
            {
                var item = lvUrls.SelectedItems[0];
                BeginInvoke((MethodInvoker)(() =>
                {
                    if (item != null && item.ListView != null && !item.ListView.IsDisposed)
                    {
                        item.BeginEdit();
                    }
                }));
            }
        }

        /// <summary>
        /// 인라인 편집 완료 또는 취소 시 처리 (프로토콜 보정 및 빈 값 정리)
        /// </summary>
        private void lvUrls_AfterLabelEdit(object sender, LabelEditEventArgs e)
        {
            var item = lvUrls.Items[e.Item];
            string editedText = e.Label;

            // 사용자가 수정을 취소했거나 아무것도 입력하지 않은 경우
            if (editedText == null)
            {
                // 새로 추가된 행인데 취소되었거나 기본 템플릿 그대로인 경우 자동 제거
                if (newlyAddedItem == item && (string.IsNullOrWhiteSpace(item.Text) || item.Text == "https://"))
                {
                    BeginInvoke((MethodInvoker)(() =>
                    {
                        item.Remove();
                        RefreshListState();
                    }));
                }
                newlyAddedItem = null;
                return;
            }

            editedText = PreferencesManager.NormalizeUrl(editedText);

            // 빈 값이 입력된 경우
            if (string.IsNullOrEmpty(editedText) || editedText == "https://" || editedText == "http://")
            {
                e.CancelEdit = true;
                if (newlyAddedItem == item)
                {
                    BeginInvoke((MethodInvoker)(() =>
                    {
                        item.Remove();
                        RefreshListState();
                    }));
                }
                newlyAddedItem = null;
                return;
            }

            // 프로토콜(https://) 자동 보정
            if (!editedText.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !editedText.StartsWith("https://", StringComparison.OrdinalIgnoreCase) &&
                !editedText.StartsWith("file://", StringComparison.OrdinalIgnoreCase))
            {
                editedText = "https://" + editedText;
            }

            e.CancelEdit = true; // 프레임워크 기본 대입 대신 보정된 텍스트 직접 할당
            item.Text = editedText;
            newlyAddedItem = null;
        }

        /// <summary>
        /// 키보드 단축키 (F2: 수정, Del: 삭제, Alt+Up/Down: 순서 이동)
        /// </summary>
        private void lvUrls_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                StartEditSelected();
            }
            else if (e.KeyCode == Keys.Delete)
            {
                e.Handled = true;
                DeleteAllSelectedUrls_Click(sender, e);
            }
            else if (e.Alt && e.KeyCode == Keys.Up)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                MoveAllSelectedUrlsUp_Click(sender, e);
            }
            else if (e.Alt && e.KeyCode == Keys.Down)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                MoveAllSelectedUrlsDown_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Insert)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                btnAddUrl_Click(sender, e);
            }
        }

        private void DeleteAllSelectedUrls_Click(object sender, EventArgs e)
        {
            for (int i = lvUrls.Items.Count - 1; i >= 0; i--)
            {
                if (lvUrls.Items[i].Selected)
                {
                    lvUrls.Items[i].Remove();
                }
            }
            RefreshListState();
        }

        #endregion

        #region 순서 이동 로직

        private void MoveAllSelectedUrlsDown_Click(object sender, EventArgs e)
        {
            bool gapFound = false;

            for (int i = lvUrls.Items.Count - 1; i >= 0; i--)
            {
                if (lvUrls.Items[i].Selected)
                {
                    if (gapFound)
                    {
                        Swap(lvUrls.Items, i, i + 1);
                    }
                }
                else
                {
                    gapFound = true;
                }
            }

            lvUrls.Select();
            UpdateButtonStates();
        }

        private void MoveAllSelectedUrlsUp_Click(object sender, EventArgs e)
        {
            bool gapFound = false;

            for (int i = 0; i < lvUrls.Items.Count; i++)
            {
                if (lvUrls.Items[i].Selected)
                {
                    if (gapFound)
                    {
                        Swap(lvUrls.Items, i, i - 1);
                    }
                }
                else
                {
                    gapFound = true;
                }
            }

            lvUrls.Select();
            UpdateButtonStates();
        }

        private static void Swap(ListView.ListViewItemCollection itemsList, int indexA, int indexB)
        {
            var a = Math.Min(itemsList.Count - 1, Math.Max(0, indexA));
            var b = Math.Min(itemsList.Count - 1, Math.Max(0, indexB));
            if (a != b)
            {
                var itemA = (ListViewItem)itemsList[a].Clone();
                bool itemASelected = itemsList[a].Selected;
                var itemB = (ListViewItem)itemsList[b].Clone();
                bool itemBSelected = itemsList[b].Selected;
                itemsList[a] = itemB;
                itemsList[a].Selected = itemBSelected;
                itemsList[b] = itemA;
                itemsList[b].Selected = itemASelected;
            }
        }

        #endregion

        #region 실시간 미리보기

        /// <summary>
        /// 목록에서 선택된 URL을 실제 화면보호기 모달 창으로 즉시 미리 봅니다.
        /// </summary>
        private void btnPreview_Click(object sender, EventArgs e)
        {
            if (lvUrls.SelectedItems.Count > 0)
            {
                string rawUrl = lvUrls.SelectedItems[0].Text;
                var parsed = ScreensaverUrlItem.Parse(rawUrl);
                if (!string.IsNullOrWhiteSpace(parsed.Url))
                {
                    double zoom = 1.0;
                    if (cmbZoom.SelectedItem != null)
                    {
                        string zoomStr = cmbZoom.SelectedItem.ToString().TrimEnd('%');
                        if (double.TryParse(zoomStr, out double z)) zoom = z / 100.0;
                    }

                    bool inPrivate = PreviewInPrivate?.Invoke() ?? false;
                    using (var dlg = new PreviewDialog(parsed.Url, zoom, true, currentLanguage, inPrivate))
                    {
                        dlg.ShowDialog(this.FindForm());
                    }
                }
            }
            else
            {
                bool isKo = (currentLanguage == "ko");
                MessageBox.Show(
                    isKo ? "미리 볼 URL을 목록에서 먼저 선택해 주세요." : "Please select a URL from the list to preview.",
                    isKo ? "안내" : "Notice",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        #endregion
    }
}
