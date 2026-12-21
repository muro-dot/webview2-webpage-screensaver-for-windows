using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace Web_Page_Screensaver
{
    /// <summary>
    /// Converts 96-DPI design pixels into device pixels for the current system DPI.
    /// Fonts are specified in points and grow with DPI automatically; every hard-coded
    /// pixel value (sizes, gaps, radii) must go through this helper so layout grows with them.
    /// </summary>
    public static class UiScale
    {
        private static float? factor;

        public static float Factor
        {
            get
            {
                if (!factor.HasValue)
                {
                    try
                    {
                        using (var g = Graphics.FromHwnd(IntPtr.Zero))
                        {
                            factor = Math.Max(1f, g.DpiX / 96f);
                        }
                    }
                    catch
                    {
                        factor = 1f;
                    }
                }
                return factor.Value;
            }
        }

        public static int S(int px) => (int)Math.Round(px * Factor);

        public static float S(float px) => px * Factor;
    }

    /// <summary>
    /// 모던 테마 색상 팔레트 인터페이스 및 데이터 모델
    /// 다크 모드와 라이트(화이트) 모드의 모든 UI 색상 토큰을 일관성 있게 관리합니다.
    /// </summary>
    public class ThemePalette
    {
        public Color Background { get; set; }           // 폼 전체 메인 배경
        public Color CardBackground { get; set; }       // 카드/패널 배경
        public Color CardBorder { get; set; }           // 카드/패널 테두리
        public Color InputBackground { get; set; }      // 텍스트박스/리스트 배경
        public Color InputBorder { get; set; }          // 텍스트박스/리스트 테두리

        public Color TextPrimary { get; set; }          // 메인 텍스트
        public Color TextSecondary { get; set; }        // 보조 텍스트
        public Color TextMuted { get; set; }            // 비활성 텍스트

        public Color Accent { get; set; }               // 브랜드 액센트 (Blue-600)
        public Color AccentHover { get; set; }          // 액센트 호버
        public Color AccentPressed { get; set; }        // 액센트 클릭

        public Color SecondaryBtn { get; set; }         // 보조 버튼 기본
        public Color SecondaryBtnHover { get; set; }    // 보조 버튼 호버
        public Color SecondaryBtnPressed { get; set; }  // 보조 버튼 클릭
        public Color SecondaryBtnBorder { get; set; }   // 보조 버튼 테두리

        public Color Danger { get; set; }               // 경고/삭제 기본
        public Color DangerHover { get; set; }          // 경고/삭제 호버
        public Color DangerPressed { get; set; }        // 경고/삭제 클릭
        public Color DangerText { get; set; }           // 경고 버튼 평상시 텍스트

        public Color DisabledBackground { get; set; }   // 비활성 버튼 배경

        public Color TabIndicator { get; set; }         // 활성 탭 하단 액센트 바
        public Color FocusRing { get; set; }            // 키보드 포커스 링
    }

    /// <summary>
    /// 윈도우 시스템 테마 감지 및 다크/라이트 모드 자동 전환 관리자
    /// </summary>
    public static class ThemeManager
    {
        // 1. 다크 테마 색상 정의 (Zinc/Slate Deep Dark)
        public static readonly ThemePalette Dark = new ThemePalette
        {
            Background = Color.FromArgb(20, 20, 23),
            CardBackground = Color.FromArgb(28, 28, 32),
            CardBorder = Color.FromArgb(46, 46, 54),
            InputBackground = Color.FromArgb(15, 15, 17),
            InputBorder = Color.FromArgb(52, 52, 60),

            TextPrimary = Color.FromArgb(244, 244, 245),
            TextSecondary = Color.FromArgb(161, 161, 170),
            TextMuted = Color.FromArgb(113, 113, 122),

            Accent = Color.FromArgb(41, 103, 195),             // 차분하고 세련된 슬레이트 사파이어 (과도한 쨍함 제거)
            AccentHover = Color.FromArgb(56, 125, 225),        // 부드러운 액센트 호버
            AccentPressed = Color.FromArgb(30, 80, 160),

            SecondaryBtn = Color.FromArgb(36, 36, 42),
            SecondaryBtnHover = Color.FromArgb(50, 50, 58),
            SecondaryBtnPressed = Color.FromArgb(28, 28, 33),
            SecondaryBtnBorder = Color.FromArgb(46, 46, 54),

            Danger = Color.FromArgb(185, 45, 45),              // 절제된 크림슨
            DangerHover = Color.FromArgb(215, 55, 55),         // 호버 시 경고 레드
            DangerPressed = Color.FromArgb(160, 30, 30),
            DangerText = Color.FromArgb(248, 113, 113),

            DisabledBackground = Color.FromArgb(28, 28, 33),

            TabIndicator = Color.FromArgb(56, 125, 225),
            FocusRing = Color.FromArgb(96, 165, 250)
        };

        // 2. 라이트 테마 색상 정의 (Soft Clean White & Modern Slate)
        public static readonly ThemePalette Light = new ThemePalette
        {
            Background = Color.FromArgb(245, 246, 250),        // 부드러운 오프화이트 배경
            CardBackground = Color.FromArgb(255, 255, 255),    // 퓨어 화이트 카드
            CardBorder = Color.FromArgb(226, 232, 240),        // 은은한 라이트 테두리
            InputBackground = Color.FromArgb(248, 250, 252),   // 정갈한 입력 필드 배경
            InputBorder = Color.FromArgb(203, 213, 225),       // 입력창 연한 테두리

            TextPrimary = Color.FromArgb(15, 23, 42),          // 딥 슬레이트 블랙 (최고의 가독성)
            TextSecondary = Color.FromArgb(71, 85, 105),       // 부드러운 슬레이트 보조 텍스트
            TextMuted = Color.FromArgb(148, 163, 184),         // 비활성 텍스트

            Accent = Color.FromArgb(30, 41, 59),               // 모던 슬레이트 딥 네이비 (원색 블루 대신 최고급 프리미엄 톤)
            AccentHover = Color.FromArgb(51, 65, 85),          // 부드러운 슬레이트 700
            AccentPressed = Color.FromArgb(15, 23, 42),

            SecondaryBtn = Color.FromArgb(241, 245, 249),
            SecondaryBtnHover = Color.FromArgb(226, 232, 240),
            SecondaryBtnPressed = Color.FromArgb(203, 213, 225),
            SecondaryBtnBorder = Color.FromArgb(226, 232, 240),

            Danger = Color.FromArgb(210, 45, 45),              // 절제된 소프트 레드
            DangerHover = Color.FromArgb(225, 60, 60),
            DangerPressed = Color.FromArgb(180, 35, 35),
            DangerText = Color.FromArgb(185, 28, 28),

            DisabledBackground = Color.FromArgb(241, 245, 249),

            TabIndicator = Color.FromArgb(30, 41, 59),
            FocusRing = Color.FromArgb(37, 99, 235)
        };

        private static bool isLightTheme = false;

        public static bool IsLightTheme
        {
            get => isLightTheme;
            set
            {
                if (isLightTheme != value)
                {
                    isLightTheme = value;
                    ThemeChanged?.Invoke();
                }
            }
        }

        public static ThemePalette Colors => isLightTheme ? Light : Dark;

        public static event Action ThemeChanged;

        /// <summary>
        /// Windows 10/11 레지스트리를 조회하여 시스템 앱 테마가 라이트 모드인지 확인합니다.
        /// </summary>
        public static bool CheckWindowsLightTheme()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    if (key != null)
                    {
                        object value = key.GetValue("AppsUseLightTheme");
                        if (value is int intVal)
                        {
                            return intVal == 1;
                        }
                    }
                }
            }
            catch { }
            return false; // 기본값 다크
        }

        // DWM API를 통한 Windows 타이틀바 다크/라이트 테마 제어
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        private const int DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1 = 19;
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

        /// <summary>
        /// 윈도우 창의 타이틀바(제목 표시줄 및 닫기 버튼)를 현재 테마에 맞춰 변경합니다.
        /// </summary>
        public static void SetFormTitleBarTheme(IntPtr hWnd, bool isLight)
        {
            if (hWnd == IntPtr.Zero) return;

            try
            {
                int useDarkMode = isLight ? 0 : 1;
                // Windows 10 20H1 이상 및 Windows 11 (Attr 20)
                int result = DwmSetWindowAttribute(hWnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref useDarkMode, sizeof(int));
                if (result != 0)
                {
                    // 구버전 Windows 10 (Attr 19)
                    DwmSetWindowAttribute(hWnd, DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1, ref useDarkMode, sizeof(int));
                }
            }
            catch { }
        }
    }

    /// <summary>
    /// 기존 코드와의 완벽한 하위 호환성을 위한 DarkColors 프록시
    /// ThemeManager.Colors로 동적 매핑되어 실시간 테마 변경을 투명하게 반영합니다.
    /// </summary>
    public static class DarkColors
    {
        public static Color Background => ThemeManager.Colors.Background;
        public static Color CardBackground => ThemeManager.Colors.CardBackground;
        public static Color CardBorder => ThemeManager.Colors.CardBorder;
        public static Color InputBackground => ThemeManager.Colors.InputBackground;
        public static Color InputBorder => ThemeManager.Colors.InputBorder;

        public static Color TextPrimary => ThemeManager.Colors.TextPrimary;
        public static Color TextSecondary => ThemeManager.Colors.TextSecondary;
        public static Color TextMuted => ThemeManager.Colors.TextMuted;

        public static Color Accent => ThemeManager.Colors.Accent;
        public static Color AccentHover => ThemeManager.Colors.AccentHover;
        public static Color AccentPressed => ThemeManager.Colors.AccentPressed;

        public static Color SecondaryBtn => ThemeManager.Colors.SecondaryBtn;
        public static Color SecondaryBtnHover => ThemeManager.Colors.SecondaryBtnHover;
        public static Color SecondaryBtnPressed => ThemeManager.Colors.SecondaryBtnPressed;

        public static Color Danger => ThemeManager.Colors.Danger;
        public static Color DangerHover => ThemeManager.Colors.DangerHover;
        public static Color DangerPressed => ThemeManager.Colors.DangerPressed;
    }

    /// <summary>
    /// 모던 스타일 플랫 둥근 버튼 컨트롤
    /// </summary>
    public enum ModernButtonStyle
    {
        Primary,
        Secondary,
        Danger,
        Ghost,
        Segment
    }

    public class ModernButton : Button
    {
        private ModernButtonStyle style = ModernButtonStyle.Secondary;
        private int borderRadius = 6;
        private bool isHovered = false;
        private bool isPressed = false;
        private bool isSelected = false;

        public ModernButtonStyle Style
        {
            get => style;
            set { style = value; Invalidate(); }
        }

        public int BorderRadius
        {
            get => borderRadius;
            set { borderRadius = value; Invalidate(); }
        }

        public bool IsSelected
        {
            get => isSelected;
            set { isSelected = value; Invalidate(); }
        }

        public ModernButton()
        {
            SetStyle(ControlStyles.UserPaint | 
                     ControlStyles.AllPaintingInWmPaint | 
                     ControlStyles.OptimizedDoubleBuffer | 
                     ControlStyles.ResizeRedraw | 
                     ControlStyles.SupportsTransparentBackColor, true);

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            FlatAppearance.MouseDownBackColor = Color.Transparent;
            FlatAppearance.MouseOverBackColor = Color.Transparent;
            FlatAppearance.CheckedBackColor = Color.Transparent;
            UseVisualStyleBackColor = false;
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI", 9f, FontStyle.Regular);
            Size = new Size(80, 30);

            ThemeManager.ThemeChanged += OnThemeChanged;
        }

        private void OnThemeChanged()
        {
            if (IsDisposed) return;
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ThemeManager.ThemeChanged -= OnThemeChanged;
            }
            base.Dispose(disposing);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            isHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            isHovered = false;
            isPressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            if (mevent.Button == MouseButtons.Left)
            {
                isPressed = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);
            isPressed = false;
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        /// <summary>
        /// Minimum width (in 96-DPI pixels) the button will report, so short labels still give a comfortable target.
        /// </summary>
        public int MinimumWidth { get; set; } = 72;

        /// <summary>
        /// Width and height derived from the rendered label, so text never clips at any DPI or language.
        /// </summary>
        public override Size GetPreferredSize(Size proposedSize)
        {
            Size text = TextRenderer.MeasureText(Text ?? string.Empty, Font, Size.Empty,
                TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            int width = Math.Max(UiScale.S(MinimumWidth), text.Width + UiScale.S(28));
            int height = Math.Max(UiScale.S(30), text.Height + UiScale.S(12));
            return new Size(width, height);
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            // 기본 사각 배경 차단
        }

        private Color GetSolidParentBackColor()
        {
            Control c = Parent;
            while (c != null && (c.BackColor == Color.Transparent || c.BackColor.A < 255))
            {
                c = c.Parent;
            }
            return c != null ? c.BackColor : ThemeManager.Colors.Background;
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            var g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // 1. 부모 컨트롤 배경색으로 채우기
            using (var parentBrush = new SolidBrush(GetSolidParentBackColor()))
            {
                g.FillRectangle(parentBrush, ClientRectangle);
            }

            var colors = ThemeManager.Colors;
            Color bgColor;
            Color textColor = colors.TextPrimary;
            Color borderColor = Color.Transparent;

            switch (style)
            {
                case ModernButtonStyle.Primary:
                    bgColor = isPressed ? colors.AccentPressed : (isHovered ? colors.AccentHover : colors.Accent);
                    textColor = Color.White;
                    break;

                case ModernButtonStyle.Danger:
                    if (isPressed)
                    {
                        bgColor = colors.DangerPressed;
                        textColor = Color.White;
                    }
                    else if (isHovered)
                    {
                        bgColor = colors.DangerHover;
                        textColor = Color.White;
                    }
                    else
                    {
                        // 평상시에는 튀지 않고 주변과 조화로운 세컨더리 서피스 + 소프트 레드 텍스트
                        bgColor = colors.SecondaryBtn;
                        textColor = colors.DangerText;
                        borderColor = colors.SecondaryBtnBorder;
                    }
                    break;

                case ModernButtonStyle.Segment:
                    if (isSelected)
                    {
                        bgColor = colors.Accent;
                        textColor = Color.White;
                    }
                    else
                    {
                        bgColor = isHovered ? colors.SecondaryBtnHover : colors.SecondaryBtn;
                        textColor = isHovered ? colors.TextPrimary : colors.TextSecondary;
                        borderColor = colors.CardBorder;
                    }
                    break;

                case ModernButtonStyle.Ghost:
                    bgColor = isPressed ? colors.SecondaryBtnPressed : (isHovered ? colors.SecondaryBtnHover : Color.Transparent);
                    textColor = isHovered ? colors.TextPrimary : colors.TextSecondary;
                    borderColor = isHovered ? colors.CardBorder : Color.Transparent;
                    break;

                case ModernButtonStyle.Secondary:
                default:
                    bgColor = isPressed ? colors.SecondaryBtnPressed : (isHovered ? colors.SecondaryBtnHover : colors.SecondaryBtn);
                    borderColor = colors.CardBorder;
                    textColor = colors.TextPrimary;
                    break;
            }

            if (!Enabled)
            {
                bgColor = colors.DisabledBackground;
                textColor = colors.TextMuted;
                borderColor = style == ModernButtonStyle.Ghost ? Color.Transparent : colors.CardBorder;
            }

            float radius = UiScale.S((float)borderRadius);
            var rect = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using (var path = GetRoundedRectangleF(rect, radius))
            {
                using (var brush = new SolidBrush(bgColor))
                {
                    g.FillPath(brush, path);
                }

                if (borderColor != Color.Transparent)
                {
                    using (var pen = new Pen(borderColor, 1f))
                    {
                        g.DrawPath(pen, path);
                    }
                }
            }

            // Keyboard focus ring (only when navigating with the keyboard, per Windows convention)
            if (Focused && ShowFocusCues && Enabled)
            {
                float inset = UiScale.S(2f);
                var focusRect = new RectangleF(inset, inset, Width - 1f - inset * 2, Height - 1f - inset * 2);
                using (var focusPath = GetRoundedRectangleF(focusRect, Math.Max(1f, radius - inset)))
                using (var focusPen = new Pen(style == ModernButtonStyle.Primary || (style == ModernButtonStyle.Segment && isSelected)
                    ? Color.White : colors.FocusRing, Math.Max(1.5f, UiScale.S(1.5f))))
                {
                    g.DrawPath(focusPen, focusPath);
                }
            }

            // 텍스트 출력 (남는 폭이 부족하면 말줄임표로 잘라 절대 겹치거나 사라지지 않게 처리)
            int padX = UiScale.S(8);
            var textRect = new Rectangle(padX, 0, Math.Max(0, Width - padX * 2), Height);
            TextRenderer.DrawText(g, Text, Font, textRect, textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        }

        public static GraphicsPath GetRoundedRectangleF(RectangleF rect, float radius)
        {
            var path = new GraphicsPath();
            float diameter = radius * 2f;

            if (radius <= 0f || diameter >= rect.Width || diameter >= rect.Height)
            {
                path.AddRectangle(rect);
                return path;
            }

            var arc = new RectangleF(rect.Location, new SizeF(diameter, diameter));

            // Top-left
            path.AddArc(arc, 180, 90);

            // Top-right
            arc.X = rect.Right - diameter;
            path.AddArc(arc, 270, 90);

            // Bottom-right
            arc.Y = rect.Bottom - diameter;
            path.AddArc(arc, 0, 90);

            // Bottom-left
            arc.X = rect.Left;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }
    }

    /// <summary>
    /// 모던 카드형 컨테이너 패널
    /// </summary>
    public class ModernCard : Panel
    {
        private int borderRadius = 8;
        public Color BorderColor { get; set; }

        public int BorderRadius
        {
            get => borderRadius;
            set { borderRadius = value; Invalidate(); }
        }

        public ModernCard()
        {
            BorderColor = ThemeManager.Colors.CardBorder;
            SetStyle(ControlStyles.UserPaint | 
                     ControlStyles.AllPaintingInWmPaint | 
                     ControlStyles.OptimizedDoubleBuffer | 
                     ControlStyles.ResizeRedraw | 
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = ThemeManager.Colors.CardBackground;
            Padding = new Padding(12);

            ThemeManager.ThemeChanged += OnThemeChanged;
        }

        private void OnThemeChanged()
        {
            if (IsDisposed) return;
            BorderColor = ThemeManager.Colors.CardBorder;
            BackColor = ThemeManager.Colors.CardBackground;
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ThemeManager.ThemeChanged -= OnThemeChanged;
            }
            base.Dispose(disposing);
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            // 기본 사각 배경 차단
        }

        private Color GetSolidParentBackColor()
        {
            Control c = Parent;
            while (c != null && (c.BackColor == Color.Transparent || c.BackColor.A < 255))
            {
                c = c.Parent;
            }
            return c != null ? c.BackColor : ThemeManager.Colors.Background;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            using (var parentBrush = new SolidBrush(GetSolidParentBackColor()))
            {
                g.FillRectangle(parentBrush, ClientRectangle);
            }

            var rect = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using (var path = ModernButton.GetRoundedRectangleF(rect, UiScale.S((float)borderRadius)))
            {
                using (var brush = new SolidBrush(BackColor))
                {
                    g.FillPath(brush, path);
                }

                if (BorderColor != Color.Transparent)
                {
                    using (var pen = new Pen(BorderColor, 1f))
                    {
                        g.DrawPath(pen, path);
                    }
                }
            }
        }
    }

    /// <summary>
    /// 모던 플랫 탭 컨트롤
    /// </summary>
    public class ModernTabControl : TabControl
    {
        private Font boldFont;

        public ModernTabControl()
        {
            SetStyle(ControlStyles.UserPaint | 
                     ControlStyles.AllPaintingInWmPaint | 
                     ControlStyles.OptimizedDoubleBuffer | 
                     ControlStyles.ResizeRedraw, true);
            DrawMode = TabDrawMode.OwnerDrawFixed;
            SizeMode = TabSizeMode.Normal;
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            ApplyScaledMetrics();

            ThemeManager.ThemeChanged += OnThemeChanged;
        }

        /// <summary>
        /// Tab height and horizontal padding in device pixels; widths come from the tab text.
        /// </summary>
        public void ApplyScaledMetrics()
        {
            ItemSize = new Size(UiScale.S(120), Math.Max(UiScale.S(36), TextRenderer.MeasureText("Ag", Font).Height + UiScale.S(16)));
            Padding = new Point(UiScale.S(22), UiScale.S(4));
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            boldFont?.Dispose();
            boldFont = null;
            ApplyScaledMetrics();
        }

        private Font BoldFont => boldFont ?? (boldFont = new Font(Font, FontStyle.Bold));

        private void OnThemeChanged()
        {
            if (IsDisposed) return;
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ThemeManager.ThemeChanged -= OnThemeChanged;
                boldFont?.Dispose();
                boldFont = null;
            }
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var colors = ThemeManager.Colors;

            // 전체 배경 지우기
            using (var bgBrush = new SolidBrush(colors.Background))
            {
                g.FillRectangle(bgBrush, ClientRectangle);
            }

            // 탭 헤더 하단 라인
            using (var linePen = new Pen(colors.CardBorder, 1f))
            {
                g.DrawLine(linePen, 0, ItemSize.Height + 2, Width, ItemSize.Height + 2);
            }

            for (int i = 0; i < TabCount; i++)
            {
                var tabRect = GetTabRect(i);
                bool isSelected = (SelectedIndex == i);

                // 선택된 탭 배경 및 활성 인디케이터
                if (isSelected)
                {
                    using (var tabBg = new SolidBrush(colors.CardBackground))
                    {
                        g.FillRectangle(tabBg, tabRect.X, tabRect.Y, tabRect.Width, tabRect.Height + 2);
                    }

                    // 상단/좌우 얇은 테두리
                    using (var borderPen = new Pen(colors.CardBorder, 1f))
                    {
                        g.DrawLine(borderPen, tabRect.X, tabRect.Y, tabRect.X, tabRect.Bottom + 1);
                        g.DrawLine(borderPen, tabRect.Right, tabRect.Y, tabRect.Right, tabRect.Bottom + 1);
                    }

                    // 하단 액센트 바
                    using (var accentBrush = new SolidBrush(colors.TabIndicator))
                    {
                        g.FillRectangle(accentBrush, tabRect.X, tabRect.Bottom, tabRect.Width, UiScale.S(3));
                    }
                }

                Color textColor = isSelected ? colors.TextPrimary : colors.TextSecondary;
                var font = isSelected ? BoldFont : Font;

                TextRenderer.DrawText(g, TabPages[i].Text, font, tabRect, textColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                    TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);

                if (isSelected && Focused && ShowFocusCues)
                {
                    var focusRect = Rectangle.Inflate(tabRect, -UiScale.S(4), -UiScale.S(5));
                    using (var focusPen = new Pen(colors.FocusRing, Math.Max(1f, UiScale.S(1.5f))))
                    {
                        g.DrawRectangle(focusPen, focusRect);
                    }
                }
            }
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }
    }

    /// <summary>
    /// 모던 스타일 라디오 버튼 (테마 연동)
    /// </summary>
    public class ModernRadioButton : RadioButton
    {
        private bool isHovered = false;

        public ModernRadioButton()
        {
            SetStyle(ControlStyles.UserPaint | 
                     ControlStyles.AllPaintingInWmPaint | 
                     ControlStyles.OptimizedDoubleBuffer | 
                     ControlStyles.ResizeRedraw | 
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI", 9f);
            ForeColor = ThemeManager.Colors.TextPrimary;

            ThemeManager.ThemeChanged += OnThemeChanged;
        }

        private void OnThemeChanged()
        {
            if (IsDisposed) return;
            ForeColor = ThemeManager.Colors.TextPrimary;
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ThemeManager.ThemeChanged -= OnThemeChanged;
            }
            base.Dispose(disposing);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            isHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            isHovered = false;
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            // 기본 사각 배경 차단
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        private Color GetParentBackColor()
        {
            Control c = Parent;
            while (c != null && (c.BackColor == Color.Transparent || c.BackColor.A < 255))
            {
                c = c.Parent;
            }
            return c != null ? c.BackColor : ThemeManager.Colors.Background;
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            Size textSize = TextRenderer.MeasureText(Text, Font);
            return new Size(textSize.Width + UiScale.S(30), Math.Max(textSize.Height + UiScale.S(6), UiScale.S(26)));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var colors = ThemeManager.Colors;

            using (var parentBrush = new SolidBrush(GetParentBackColor()))
            {
                g.FillRectangle(parentBrush, ClientRectangle);
            }

            float circleSize = UiScale.S(16f);
            float cy = (Height - circleSize) / 2f;
            var circleRect = new RectangleF(UiScale.S(2f), cy, circleSize, circleSize);

            // 원형 배경
            using (var bgBrush = new SolidBrush(colors.InputBackground))
            {
                g.FillEllipse(bgBrush, circleRect);
            }

            // 원형 테두리
            Color circleBorder = Checked ? colors.Accent : (isHovered ? colors.AccentHover : colors.CardBorder);
            using (var pen = new Pen(circleBorder, 1.2f))
            {
                g.DrawEllipse(pen, circleRect);
            }

            // 체크 시 내부 도트
            if (Checked)
            {
                float dotSize = UiScale.S(8f);
                float dxy = (circleSize - dotSize) / 2f;
                var dotRect = new RectangleF(circleRect.X + dxy, circleRect.Y + dxy, dotSize, dotSize);

                using (var dotBrush = new SolidBrush(colors.Accent))
                {
                    g.FillEllipse(dotBrush, dotRect);
                }
            }

            // 텍스트 출력
            Color textColor = Enabled ? (isHovered ? colors.AccentHover : colors.TextPrimary) : colors.TextMuted;
            int textLeft = (int)(circleSize + UiScale.S(10f));
            var textRect = new Rectangle(textLeft, 0, Math.Max(0, Width - textLeft), Height);
            TextRenderer.DrawText(g, Text, Font, textRect, textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);

            if (Focused && ShowFocusCues)
            {
                Size measured = TextRenderer.MeasureText(g, Text, Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
                var focusRect = new Rectangle(textLeft - UiScale.S(3), (Height - measured.Height) / 2 - 1,
                    Math.Min(measured.Width + UiScale.S(4), Width - textLeft + UiScale.S(2)), measured.Height + 2);
                ControlPaint.DrawFocusRectangle(g, focusRect, colors.TextPrimary, GetParentBackColor());
            }
        }
    }

    /// <summary>
    /// 모던 스타일 체크박스 (테마 연동)
    /// </summary>
    public class ModernCheckBox : CheckBox
    {
        private bool isHovered = false;

        public ModernCheckBox()
        {
            SetStyle(ControlStyles.UserPaint | 
                     ControlStyles.AllPaintingInWmPaint | 
                     ControlStyles.OptimizedDoubleBuffer | 
                     ControlStyles.ResizeRedraw | 
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI", 9f);
            ForeColor = ThemeManager.Colors.TextPrimary;

            ThemeManager.ThemeChanged += OnThemeChanged;
        }

        private void OnThemeChanged()
        {
            if (IsDisposed) return;
            ForeColor = ThemeManager.Colors.TextPrimary;
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ThemeManager.ThemeChanged -= OnThemeChanged;
            }
            base.Dispose(disposing);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            isHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            isHovered = false;
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            // 기본 사각 배경 차단
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        private Color GetParentBackColor()
        {
            Control c = Parent;
            while (c != null && (c.BackColor == Color.Transparent || c.BackColor.A < 255))
            {
                c = c.Parent;
            }
            return c != null ? c.BackColor : ThemeManager.Colors.Background;
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            Size textSize = TextRenderer.MeasureText(Text, Font);
            return new Size(textSize.Width + UiScale.S(30), Math.Max(textSize.Height + UiScale.S(6), UiScale.S(26)));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var colors = ThemeManager.Colors;

            using (var parentBrush = new SolidBrush(GetParentBackColor()))
            {
                g.FillRectangle(parentBrush, ClientRectangle);
            }

            float boxSize = UiScale.S(16f);
            float by = (Height - boxSize) / 2f;
            var boxRect = new RectangleF(UiScale.S(2f), by, boxSize, boxSize);
            float r = UiScale.S(4f);

            using (var path = ModernButton.GetRoundedRectangleF(boxRect, r))
            {
                if (Checked)
                {
                    // 체크 상태: 액센트 배경 + 흰색 체크 마크
                    using (var fillBrush = new SolidBrush(colors.Accent))
                    {
                        g.FillPath(fillBrush, path);
                    }

                    using (var checkPen = new Pen(Color.White, UiScale.S(2.0f)))
                    {
                        checkPen.StartCap = LineCap.Round;
                        checkPen.EndCap = LineCap.Round;
                        checkPen.LineJoin = LineJoin.Round;

                        var pt1 = new PointF(boxRect.X + boxSize * 0.2375f, boxRect.Y + boxSize * 0.5125f);
                        var pt2 = new PointF(boxRect.X + boxSize * 0.425f, boxRect.Y + boxSize * 0.71875f);
                        var pt3 = new PointF(boxRect.X + boxSize * 0.7625f, boxRect.Y + boxSize * 0.3f);

                        g.DrawLines(checkPen, new PointF[] { pt1, pt2, pt3 });
                    }
                }
                else
                {
                    // 미체크 상태: 입력 필드 배경 + 카드 테두리
                    using (var bgBrush = new SolidBrush(colors.InputBackground))
                    {
                        g.FillPath(bgBrush, path);
                    }

                    Color boxBorder = isHovered ? colors.AccentHover : colors.CardBorder;
                    using (var pen = new Pen(boxBorder, 1.2f))
                    {
                        g.DrawPath(pen, path);
                    }
                }
            }

            // 텍스트 출력
            Color textColor = Enabled ? (isHovered ? colors.AccentHover : colors.TextPrimary) : colors.TextMuted;
            int textLeft = (int)(boxSize + UiScale.S(10f));
            var textRect = new Rectangle(textLeft, 0, Math.Max(0, Width - textLeft), Height);
            TextRenderer.DrawText(g, Text, Font, textRect, textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);

            if (Focused && ShowFocusCues)
            {
                Size measured = TextRenderer.MeasureText(g, Text, Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
                var focusRect = new Rectangle(textLeft - UiScale.S(3), (Height - measured.Height) / 2 - 1,
                    Math.Min(measured.Width + UiScale.S(4), Width - textLeft + UiScale.S(2)), measured.Height + 2);
                ControlPaint.DrawFocusRectangle(g, focusRect, colors.TextPrimary, GetParentBackColor());
            }
        }
    }

    /// <summary>
    /// Theme-aware drop-down list. The stock ComboBox ignores dark mode, so items are owner-drawn
    /// with palette colors and the control reports a width that fits its longest item.
    /// </summary>
    public class ModernComboBox : ComboBox
    {
        public ModernComboBox()
        {
            DropDownStyle = ComboBoxStyle.DropDownList;
            FlatStyle = FlatStyle.Flat;
            DrawMode = DrawMode.OwnerDrawFixed;
            Font = new Font("Segoe UI", 9f);
            ApplyTheme();
            UpdateItemHeight();
            ThemeManager.ThemeChanged += OnThemeChanged;
        }

        private void OnThemeChanged()
        {
            if (IsDisposed) return;
            ApplyTheme();
            Invalidate();
        }

        private void ApplyTheme()
        {
            BackColor = ThemeManager.Colors.InputBackground;
            ForeColor = ThemeManager.Colors.TextPrimary;
        }

        private void UpdateItemHeight()
        {
            ItemHeight = TextRenderer.MeasureText("Ag", Font).Height + UiScale.S(6);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            UpdateItemHeight();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ThemeManager.ThemeChanged -= OnThemeChanged;
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// Width that shows the longest item plus the drop-down arrow without clipping.
        /// </summary>
        public int PreferredItemWidth
        {
            get
            {
                int widest = 0;
                foreach (var item in Items)
                {
                    widest = Math.Max(widest, TextRenderer.MeasureText(GetItemText(item), Font).Width);
                }
                return widest + SystemInformation.VerticalScrollBarWidth + UiScale.S(20);
            }
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            var colors = ThemeManager.Colors;
            bool isEditPortion = (e.State & DrawItemState.ComboBoxEdit) == DrawItemState.ComboBoxEdit;
            bool highlighted = !isEditPortion && (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            Color back = highlighted ? colors.Accent : colors.InputBackground;
            Color fore = !Enabled ? colors.TextMuted : (highlighted ? Color.White : colors.TextPrimary);

            using (var brush = new SolidBrush(back))
            {
                e.Graphics.FillRectangle(brush, e.Bounds);
            }

            var textRect = new Rectangle(e.Bounds.X + UiScale.S(6), e.Bounds.Y, Math.Max(0, e.Bounds.Width - UiScale.S(8)), e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, GetItemText(Items[e.Index]), Font, textRect, fore,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);

            if (isEditPortion && Focused && ShowFocusCues)
            {
                e.DrawFocusRectangle();
            }
        }
    }

    /// <summary>
    /// 모던 웹 화면보호기 앱 로고 및 타이틀바 아이콘 생성기
    /// 웹(지구본) + 모니터(화면보호기) + 별빛 스파클을 결합한 세련된 모던 Fluent 스타일의 아이콘을 렌더링합니다.
    /// </summary>
    public static class ModernAppIcon
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool DestroyIcon(IntPtr handle);

        public static Icon CreateAppIcon(int size = 32)
        {
            using (var bmp = CreateAppBitmap(size))
            {
                IntPtr hIcon = bmp.GetHicon();
                Icon temp = Icon.FromHandle(hIcon);
                Icon cloned = (Icon)temp.Clone();
                DestroyIcon(hIcon);
                return cloned;
            }
        }

        public static Bitmap CreateAppBitmap(int size)
        {
            var bmp = new Bitmap(size, size, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.Clear(Color.Transparent);

                float s = size / 256.0f;

                // 1. 라운디드 앱 타일 베이스
                float margin = 8f * s;
                float w = size - (margin * 2);
                var tileRect = new RectangleF(margin, margin, w, w);
                float radius = 54f * s;

                using (var path = ModernButton.GetRoundedRectangleF(tileRect, radius))
                {
                    // 딥 인디고 & 사파이어 그라디언트
                    using (var brush = new LinearGradientBrush(
                        new PointF(margin, margin),
                        new PointF(size - margin, size - margin),
                        Color.FromArgb(41, 112, 226),
                        Color.FromArgb(15, 23, 42)))
                    {
                        g.FillPath(brush, path);
                    }

                    // 은은한 외곽선
                    using (var borderPen = new Pen(Color.FromArgb(110, 255, 255, 255), Math.Max(1f, 3f * s)))
                    {
                        g.DrawPath(borderPen, path);
                    }
                }

                // 2. 브라우저 창 프레임 (다크 글래스 느낌)
                float winX = 32f * s;
                float winY = 32f * s;
                float winW = 192f * s;
                float winH = 192f * s;
                var winRect = new RectangleF(winX, winY, winW, winH);

                using (var winPath = ModernButton.GetRoundedRectangleF(winRect, 30f * s))
                {
                    using (var winBg = new SolidBrush(Color.FromArgb(140, 10, 16, 32)))
                    {
                        g.FillPath(winBg, winPath);
                    }
                    using (var winPen = new Pen(Color.FromArgb(100, 255, 255, 255), Math.Max(1f, 2.5f * s)))
                    {
                        g.DrawPath(winPen, winPath);
                    }
                }

                // 3. 브라우저 헤더 바 & 신호등 도트
                float dotY = 52f * s;
                float dotSize = 11f * s;
                using (var d1 = new SolidBrush(Color.FromArgb(245, 108, 108)))
                using (var d2 = new SolidBrush(Color.FromArgb(230, 162, 60)))
                using (var d3 = new SolidBrush(Color.FromArgb(103, 194, 58)))
                {
                    g.FillEllipse(d1, 50f * s, dotY, dotSize, dotSize);
                    g.FillEllipse(d2, 70f * s, dotY, dotSize, dotSize);
                    g.FillEllipse(d3, 90f * s, dotY, dotSize, dotSize);
                }

                // 헤더 구분선
                using (var linePen = new Pen(Color.FromArgb(60, 255, 255, 255), Math.Max(1f, 2f * s)))
                {
                    g.DrawLine(linePen, winX + 10f * s, 76f * s, winX + winW - 10f * s, 76f * s);
                }

                // 4. 중앙: 세련된 웹 글로브 (지구본)
                float cx = 128f * s;
                float cy = 144f * s;
                float r = 46f * s;

                // 지구본 외곽 원
                using (var globePen = new Pen(Color.FromArgb(250, 255, 255, 255), Math.Max(1.4f, 5f * s)))
                {
                    g.DrawEllipse(globePen, cx - r, cy - r, r * 2, r * 2);
                }

                // 지구본 내부 경/위도선
                using (var gridPen = new Pen(Color.FromArgb(180, 180, 220, 255), Math.Max(1f, 3f * s)))
                {
                    g.DrawLine(gridPen, cx - r, cy, cx + r, cy);
                    g.DrawEllipse(gridPen, cx - (r * 0.5f), cy - r, r, r * 2);
                }

                // 5. 화면보호기를 상징하는 빛나는 별빛 스파클
                float spX = 180f * s;
                float spY = 96f * s;
                float spSize = 16f * s;
                using (var spBrush = new SolidBrush(Color.FromArgb(255, 255, 255, 255)))
                {
                    using (var path = new GraphicsPath())
                    {
                        float inR = spSize * 0.32f;
                        path.AddLines(new PointF[] {
                            new PointF(spX, spY - spSize),
                            new PointF(spX + inR, spY - inR),
                            new PointF(spX + spSize, spY),
                            new PointF(spX + inR, spY + inR),
                            new PointF(spX, spY + spSize),
                            new PointF(spX - inR, spY + inR),
                            new PointF(spX - spSize, spY),
                            new PointF(spX - inR, spY - inR)
                        });
                        path.CloseFigure();
                        g.FillPath(spBrush, path);
                    }
                }
            }
            return bmp;
        }

        /// <summary>
        /// 윈도우 표준 다중 해상도 .ico 파일로 저장
        /// </summary>
        public static void SaveIco(string outputPath, int[] sizes)
        {
            using (var fs = new System.IO.FileStream(outputPath, System.IO.FileMode.Create, System.IO.FileAccess.Write))
            using (var bw = new System.IO.BinaryWriter(fs))
            {
                var pngDatas = new byte[sizes.Length][];
                for (int i = 0; i < sizes.Length; i++)
                {
                    using (var bmp = CreateAppBitmap(sizes[i]))
                    using (var ms = new System.IO.MemoryStream())
                    {
                        bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                        pngDatas[i] = ms.ToArray();
                    }
                }

                // 1. ICONDIR (6 bytes)
                bw.Write((ushort)0);
                bw.Write((ushort)1);
                bw.Write((ushort)sizes.Length);

                // 2. ICONDIRENTRY (16 bytes per image)
                int offset = 6 + (sizes.Length * 16);
                for (int i = 0; i < sizes.Length; i++)
                {
                    int sz = sizes[i];
                    bw.Write((byte)(sz >= 256 ? 0 : sz));
                    bw.Write((byte)(sz >= 256 ? 0 : sz));
                    bw.Write((byte)0);
                    bw.Write((byte)0);
                    bw.Write((ushort)1);
                    bw.Write((ushort)32);
                    bw.Write((uint)pngDatas[i].Length);
                    bw.Write((uint)offset);
                    offset += pngDatas[i].Length;
                }

                // 3. PNG Image Data
                for (int i = 0; i < sizes.Length; i++)
                {
                    bw.Write(pngDatas[i]);
                }
            }
        }
    }
}
