using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace Web_Page_Screensaver
{
    /// <summary>
    /// 화면보호기 전체 설정을 담는 직렬화용 데이터 모델 DTO
    /// </summary>
    public class ScreensaverConfigDto
    {
        public string Version { get; set; } = UpdateChecker.CurrentVersionString;
        public DateTime ExportedAt { get; set; } = DateTime.Now;
        public string Language { get; set; }
        public string MultiScreenMode { get; set; }
        // 누락된 항목과 사용자가 명시적으로 끈 옵션을 구분한다.
        public bool? CloseOnActivity { get; set; }
        public bool? MuteAudio { get; set; }
        public bool? InPrivate { get; set; }
        public bool? ShowClockOverlay { get; set; }
        public string ClockPosition { get; set; }
        public List<List<string>> UrlsByScreen { get; set; }
        public List<int> RotationIntervalsByScreen { get; set; }
        public List<bool> RandomizeFlagByScreen { get; set; }
        public List<int> ZoomFactorsByScreen { get; set; }

        internal bool HasSettings()
        {
            return !string.IsNullOrWhiteSpace(Language) || !string.IsNullOrWhiteSpace(MultiScreenMode)
                || !string.IsNullOrWhiteSpace(ClockPosition) || CloseOnActivity.HasValue
                || MuteAudio.HasValue || InPrivate.HasValue || ShowClockOverlay.HasValue
                || UrlsByScreen?.Count > 0 || RotationIntervalsByScreen?.Count > 0
                || RandomizeFlagByScreen?.Count > 0 || ZoomFactorsByScreen?.Count > 0;
        }
    }

    /// <summary>
    /// 설정 내보내기(Export) 및 가져오기(Import) 로직을 전담하는 클래스
    /// </summary>
    public static class ConfigExportImport
    {
        private static readonly JavaScriptSerializer Serializer = new JavaScriptSerializer();

        /// <summary>
        /// 현재 설정을 JSON 파일로 대화상자를 통해 저장합니다.
        /// </summary>
        public static bool ExportToFile(PreferencesManager prefs, IWin32Window owner, string language)
        {
            bool isKo = (language == "ko");
            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = isKo ? "설정 파일 내보내기 (JSON)" : "Export Settings to JSON";
                sfd.Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*";
                sfd.FileName = $"WebScreensaver_Backup_{DateTime.Now:yyyyMMdd}.json";

                if (sfd.ShowDialog(owner) == DialogResult.OK)
                {
                    try
                    {
                        var dto = new ScreensaverConfigDto
                        {
                            Language = prefs.LanguageOverride ?? "auto",
                            MultiScreenMode = prefs.MultiScreenMode.ToString(),
                            CloseOnActivity = prefs.CloseOnActivity,
                            MuteAudio = prefs.MuteAudio,
                            InPrivate = prefs.InPrivate,
                            ShowClockOverlay = prefs.ShowClockOverlay,
                            ClockPosition = prefs.ClockPositionPref.ToString(),
                            UrlsByScreen = prefs.GetAllUrlsByScreenDirect(),
                            RotationIntervalsByScreen = prefs.GetAllIntervalsDirect(),
                            RandomizeFlagByScreen = prefs.GetAllRandomizeDirect(),
                            ZoomFactorsByScreen = prefs.GetAllZoomFactorsDirect()
                        };

                        string json = Serializer.Serialize(dto);
                        File.WriteAllText(sfd.FileName, json, System.Text.Encoding.UTF8);

                        MessageBox.Show(
                            isKo ? "설정 파일이 성공적으로 저장되었습니다." : "Settings exported successfully.",
                            isKo ? "성공" : "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        return true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            (isKo ? "설정 저장 중 오류가 발생했습니다: " : "Error exporting settings: ") + ex.Message,
                            isKo ? "오류" : "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// JSON 파일로부터 설정을 읽어들여 PreferencesManager에 적용합니다.
        /// </summary>
        public static bool ImportFromFile(PreferencesManager prefs, IWin32Window owner, string language)
        {
            bool isKo = (language == "ko");
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = isKo ? "설정 파일 가져오기 (JSON)" : "Import Settings from JSON";
                ofd.Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*";

                if (ofd.ShowDialog(owner) == DialogResult.OK)
                {
                    try
                    {
                        string json = File.ReadAllText(ofd.FileName, System.Text.Encoding.UTF8);
                        var dto = Serializer.Deserialize<ScreensaverConfigDto>(json);
                        // 메타데이터뿐인 파일이나 비어 있는 목록으로 기존 설정을 지우지 않는다.
                        if (dto == null || !dto.HasSettings() ||
                            dto.UrlsByScreen?.Count == 0 || dto.UrlsByScreen?.Any(list => list == null) == true ||
                            dto.RotationIntervalsByScreen?.Count == 0 || dto.RandomizeFlagByScreen?.Count == 0 ||
                            dto.ZoomFactorsByScreen?.Count == 0 ||
                            (dto.Language != null && !dto.Language.Equals("auto", StringComparison.OrdinalIgnoreCase)
                                && !PreferencesManager.SupportedLanguages.Contains(dto.Language, StringComparer.OrdinalIgnoreCase)))
                        {
                            throw new Exception(isKo ? "설정 파일 형식이 올바르지 않습니다." : "This isn't a valid settings file.");
                        }

                        // Validate everything before touching prefs so a bad file leaves current settings intact.
                        PreferencesManager.MultiScreenModeItem? mode = null;
                        if (!string.IsNullOrEmpty(dto.MultiScreenMode))
                        {
                            if (!Enum.TryParse(dto.MultiScreenMode, true, out PreferencesManager.MultiScreenModeItem parsedMode) ||
                                !Enum.IsDefined(typeof(PreferencesManager.MultiScreenModeItem), parsedMode))
                            {
                                throw new Exception((isKo ? "알 수 없는 다중 모니터 모드: " : "Unknown display mode: ") + dto.MultiScreenMode);
                            }
                            mode = parsedMode;
                        }

                        PreferencesManager.ClockPosition? clockPosition = null;
                        if (!string.IsNullOrEmpty(dto.ClockPosition))
                        {
                            if (!Enum.TryParse(dto.ClockPosition, true, out PreferencesManager.ClockPosition parsedPosition) ||
                                !Enum.IsDefined(typeof(PreferencesManager.ClockPosition), parsedPosition))
                            {
                                throw new Exception((isKo ? "알 수 없는 시계 위치: " : "Unknown clock position: ") + dto.ClockPosition);
                            }
                            clockPosition = parsedPosition;
                        }

                        if (dto.RotationIntervalsByScreen != null && dto.RotationIntervalsByScreen.Any(v => v < PreferencesManager.MinIntervalSeconds || v > PreferencesManager.MaxIntervalSeconds))
                        {
                            throw new Exception(isKo
                                ? $"페이지 전환 간격은 {PreferencesManager.MinIntervalSeconds}~{PreferencesManager.MaxIntervalSeconds}초여야 합니다."
                                : $"Page intervals must be between {PreferencesManager.MinIntervalSeconds} and {PreferencesManager.MaxIntervalSeconds} seconds.");
                        }

                        if (dto.ZoomFactorsByScreen != null && dto.ZoomFactorsByScreen.Any(v => v < PreferencesManager.MinZoomPercent || v > PreferencesManager.MaxZoomPercent))
                        {
                            throw new Exception(isKo
                                ? $"페이지 배율은 {PreferencesManager.MinZoomPercent}~{PreferencesManager.MaxZoomPercent}%여야 합니다."
                                : $"Page zoom must be between {PreferencesManager.MinZoomPercent}% and {PreferencesManager.MaxZoomPercent}%.");
                        }

                        // Apply in memory only; the settings window persists on Save & Apply and discards on Cancel.
                        if (dto.Language != null) prefs.Language = dto.Language;
                        if (mode.HasValue)
                        {
                            prefs.MultiScreenMode = mode.Value;
                            prefs.ResetEffectiveScreensList();
                        }
                        if (clockPosition.HasValue) prefs.ClockPositionPref = clockPosition.Value;

                        prefs.CloseOnActivity = dto.CloseOnActivity ?? prefs.CloseOnActivity;
                        prefs.MuteAudio = dto.MuteAudio ?? prefs.MuteAudio;
                        prefs.InPrivate = dto.InPrivate ?? prefs.InPrivate;
                        prefs.ShowClockOverlay = dto.ShowClockOverlay ?? prefs.ShowClockOverlay;

                        prefs.ReplacePerScreenValues(dto.UrlsByScreen, dto.RotationIntervalsByScreen, dto.RandomizeFlagByScreen, dto.ZoomFactorsByScreen);

                        MessageBox.Show(
                            isKo ? "설정을 불러왔습니다. 저장하려면 '저장 및 적용'을 누르세요." : "Settings imported. Choose Save & Apply to keep them, or Cancel to discard.",
                            isKo ? "성공" : "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        return true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            (isKo ? "설정 불러오기 중 오류가 발생했습니다: " : "Error importing settings: ") + ex.Message,
                            isKo ? "오류" : "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
            return false;
        }
    }
}
