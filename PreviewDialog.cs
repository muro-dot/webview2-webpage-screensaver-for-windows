using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace Web_Page_Screensaver
{
    /// <summary>
    /// 선택한 URL의 실제 웹 화면보호기 렌더링을 미리 확인해볼 수 있는 미니 웹 미리보기 팝업 창
    /// </summary>
    public class PreviewDialog : Form
    {
        private WebView2 webView;
        private Label lblStatus;
        private ModernButton btnClose;
        private string targetUrl;
        private double zoomFactor;
        private bool isMuted;
        private bool isKo;
        private readonly bool inPrivate;
        private string temporaryProfileFolder;

        public PreviewDialog(string url, double zoom, bool mute, string language, bool inPrivate = false)
        {
            targetUrl = url;
            zoomFactor = zoom > 0 ? zoom : 1.0;
            isMuted = mute;
            this.inPrivate = inPrivate;

            isKo = (language == "ko");
            Text = (isKo ? "웹 화면보호기 실시간 미리보기 - " : "Live Web Screensaver Preview - ") + url;
            Rectangle workArea = Screen.FromPoint(Cursor.Position).WorkingArea;
            Size = new Size(Math.Min(UiScale.S(1024), workArea.Width), Math.Min(UiScale.S(640), workArea.Height));
            MinimumSize = new Size(Math.Min(UiScale.S(480), workArea.Width), Math.Min(UiScale.S(320), workArea.Height));
            StartPosition = FormStartPosition.CenterParent;
            KeyPreview = true;

            try
            {
                Icon = ModernAppIcon.CreateAppIcon(32);
            }
            catch { }

            InitializeUI(isKo);
            InitializeWebViewAsync();

            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape) Close();
            };
        }

        private void InitializeUI(bool isKo)
        {
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Padding = new Padding(UiScale.S(14), UiScale.S(7), UiScale.S(12), UiScale.S(7)),
                BackColor = ThemeManager.Colors.CardBackground
            };

            lblStatus = new Label
            {
                Text = (isKo ? "페이지 로딩 중… " : "Loading page… ") + targetUrl,
                Font = new Font("Segoe UI", 9f),
                ForeColor = ThemeManager.Colors.TextSecondary,
                AutoSize = false,
                AutoEllipsis = true,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            btnClose = new ModernButton
            {
                Text = isKo ? "닫기 (Esc)" : "Close (Esc)",
                Style = ModernButtonStyle.Secondary,
                Dock = DockStyle.Right,
                Cursor = Cursors.Hand
            };
            Size closeSize = btnClose.GetPreferredSize(Size.Empty);
            btnClose.Width = closeSize.Width;
            header.Height = closeSize.Height + header.Padding.Vertical;
            btnClose.Click += (s, e) => Close();

            header.Controls.Add(lblStatus);
            header.Controls.Add(btnClose);
            lblStatus.BringToFront();
            Controls.Add(header);

            ThemeManager.SetFormTitleBarTheme(Handle, ThemeManager.IsLightTheme);
        }

        private async void InitializeWebViewAsync()
        {
            webView = new WebView2
            {
                Dock = DockStyle.Fill
            };
            Controls.Add(webView);
            webView.BringToFront();

            try
            {
                // InPrivate previews use a throwaway profile so they never write to the persistent cookie store.
                string userDataFolder;
                if (inPrivate)
                {
                    temporaryProfileFolder = InPrivateSessionManager.CreateTemporaryFolder();
                    userDataFolder = temporaryProfileFolder;
                }
                else
                {
                    userDataFolder = InPrivateSessionManager.GetUserDataFolder(false);
                }
                var env = await CoreWebView2Environment.CreateAsync(null, userDataFolder, InPrivateSessionManager.GetEnvironmentOptions(inPrivate));
                await webView.EnsureCoreWebView2Async(env);

                if (webView.CoreWebView2 != null)
                {
                    webView.CoreWebView2.IsMuted = isMuted;

                    webView.NavigationCompleted += (s, e) =>
                    {
                        try
                        {
                            webView.ZoomFactor = zoomFactor;
                            lblStatus.Text = e.IsSuccess 
                                ? $"✔ {targetUrl} · {(isKo ? "배율" : "zoom")} {(int)(zoomFactor * 100)}%"
                                : $"⚠ {(isKo ? "로드 실패" : "Couldn't load page")}: {e.WebErrorStatus}";
                        }
                        catch { }
                    };

                    webView.CoreWebView2.Navigate(targetUrl);
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = (isKo ? "WebView2 초기화 실패: " : "Couldn't start the WebView2 runtime: ") + ex.Message;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && webView != null)
            {
                webView.Dispose();
                webView = null;
            }
            base.Dispose(disposing);

            if (disposing && temporaryProfileFolder != null)
            {
                // The browser process takes a moment to release the profile after the control is disposed.
                string folder = temporaryProfileFolder;
                temporaryProfileFolder = null;
                System.Threading.Tasks.Task.Run(() => InPrivateSessionManager.DeleteFolder(folder, TimeSpan.FromSeconds(10)));
            }
        }
    }
}
