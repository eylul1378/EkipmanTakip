using DevExpress.Dialogs.Core.Localization;
using DevExpress.Utils.Filtering.Internal;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;
using DevExpress.XtraPrinting.Localization;
using DevExpress.XtraScheduler.Localization;

namespace EkipmanTakip.WinUI.Altyapi;

/// <summary>
/// DevExpress kontrollerinin kendi yazılarını (mesaj kutusu düğmeleri, tablo menüleri, filtre penceresi,
/// dosya kaydetme penceresi, takvim, rapor önizlemesi) Türkçeye çevirir.
/// Her bölüm için DevExpress'in Localizer sınıfından türeyen bir sınıf yazılır; listede olmayan yazılar
/// DevExpress'in varsayılan (İngilizce) metniyle kalır.
/// </summary>
internal static class TurkceYerellestirme
{
    /// <summary>Program açılırken, hiçbir form oluşturulmadan önce çağrılır.</summary>
    public static void Uygula()
    {
        Localizer.Active = new DuzenleyiciYazilari();
        GridLocalizer.Active = new TabloYazilari();
        DialogsLocalizer.Active = new PencereYazilari();
        FilteringLocalizer.Active = new FiltreYazilari();
        FilterPanelLocalizer.Active = new FiltrePaneliYazilari();
        SchedulerLocalizer.Active = new TakvimYazilari();
        PreviewLocalizer.Active = new OnizlemeYazilari();
    }

    // ---- Düzenleyiciler ve mesaj kutuları ----

    private sealed class DuzenleyiciYazilari : Localizer
    {
        private static readonly Dictionary<StringId, string> Ceviri = new()
        {
            [StringId.XtraMessageBoxOkButtonText] = "&Tamam",
            [StringId.XtraMessageBoxCancelButtonText] = "İ&ptal",
            [StringId.XtraMessageBoxYesButtonText] = "&Evet",
            [StringId.XtraMessageBoxNoButtonText] = "&Hayır",
            [StringId.XtraMessageBoxAbortButtonText] = "&Durdur",
            [StringId.XtraMessageBoxRetryButtonText] = "&Yeniden Dene",
            [StringId.XtraMessageBoxIgnoreButtonText] = "&Yoksay",
            [StringId.XtraMessageBoxDoNotShowThisMessageAgain] = "Bu mesajı bir daha gösterme",
            [StringId.OK] = "Tamam",
            [StringId.Cancel] = "İptal",
            [StringId.Apply] = "Uygula",
            [StringId.CaptionError] = "Hata",
            [StringId.InvalidValueText] = "Geçersiz değer",
            [StringId.CheckChecked] = "Seçili",
            [StringId.DateEditToday] = "Bugün",
            [StringId.DateEditClear] = "Temizle",
            [StringId.ImagePopupEmpty] = "(Boş)",
            [StringId.LookUpColumnDefaultName] = "Ad",
            [StringId.SearchControlNullValuePrompt] = "Aramak için yazın...",
            [StringId.SearchControlSearchByMemberAny] = "Tümü",
            [StringId.SearchForColumn] = "Sütun ara...",
            [StringId.SearchForField] = "Alan ara...",
            [StringId.ProgressLoadingData] = "Veriler yükleniyor",
            [StringId.ProgressPanelDefaultDescription] = "Yükleniyor...",
            [StringId.TextEditMenuUndo] = "&Geri Al",
            [StringId.TextEditMenuCut] = "&Kes",
            [StringId.TextEditMenuCopy] = "K&opyala",
            [StringId.TextEditMenuPaste] = "&Yapıştır",
            [StringId.TextEditMenuDelete] = "&Sil",
            [StringId.TextEditMenuSelectAll] = "&Tümünü Seç",
            [StringId.FilterEditorTabText] = "Metin",
            [StringId.FilterEditorTabVisual] = "Görsel",
            [StringId.FilterGroupAnd] = "Ve",
            [StringId.FilterGroupOr] = "Veya",
            [StringId.FilterGroupNotAnd] = "Ve Değil",
            [StringId.FilterGroupNotOr] = "Veya Değil",
            [StringId.FilterClauseEquals] = "Eşittir",
            [StringId.FilterClauseDoesNotEqual] = "Eşit değildir",
            [StringId.FilterClauseContains] = "İçerir",
            [StringId.FilterClauseDoesNotContain] = "İçermez",
            [StringId.FilterClauseBeginsWith] = "İle başlar",
            [StringId.FilterClauseEndsWith] = "İle biter",
            [StringId.FilterClauseGreater] = "Büyüktür",
            [StringId.FilterClauseGreaterOrEqual] = "Büyük veya eşittir",
            [StringId.FilterClauseLess] = "Küçüktür",
            [StringId.FilterClauseLessOrEqual] = "Küçük veya eşittir",
            [StringId.FilterClauseBetween] = "Arasındadır",
            [StringId.FilterClauseNotBetween] = "Arasında değildir",
            [StringId.FilterClauseBetweenAnd] = "ve",
            [StringId.FilterClauseAnyOf] = "Şunlardan biri",
            [StringId.FilterClauseNoneOf] = "Şunlardan hiçbiri",
            [StringId.FilterClauseIsNull] = "Boştur",
            [StringId.FilterClauseIsNotNull] = "Boş değildir",
            [StringId.FilterClauseIsNullOrEmpty] = "Boştur",
            [StringId.FilterClauseIsNotNullOrEmpty] = "Boş değildir",
            [StringId.FilterClauseLike] = "Benzer",
            [StringId.FilterClauseNotLike] = "Benzer değil",
            [StringId.FilterClauseInRange] = "Aralıktadır",
            [StringId.FilterClauseNotInRange] = "Aralıkta değildir",
            [StringId.FilterClauseInRangeFrom] = "başlangıç",
            [StringId.FilterClauseInRangeTo] = "bitiş",
            [StringId.FilterCriteriaToStringGroupOperatorAnd] = "Ve",
            [StringId.FilterCriteriaToStringGroupOperatorOr] = "Veya",
            [StringId.FilterCriteriaToStringUnaryOperatorNot] = "Değil",
            [StringId.FilterCriteriaToStringUnaryOperatorIsNull] = "Boş",
            [StringId.FilterCriteriaToStringIsNotNull] = "Boş Değil",
            [StringId.FilterCriteriaToStringBetween] = "Arasında",
            [StringId.FilterCriteriaToStringIn] = "İçinde",
            [StringId.FilterCriteriaToStringBinaryOperatorLike] = "Benzer",
            [StringId.FilterCriteriaToStringNotLike] = "Benzer Değil",
            [StringId.FilterCriteriaToStringFunctionLocalDateTimeToday] = "Bugün",
            [StringId.FilterCriteriaToStringFunctionLocalDateTimeYesterday] = "Dün",
            [StringId.FilterCriteriaToStringFunctionLocalDateTimeTomorrow] = "Yarın",
            [StringId.FilterCriteriaToStringFunctionLocalDateTimeThisWeek] = "Bu hafta",
            [StringId.FilterCriteriaToStringFunctionLocalDateTimeThisMonth] = "Bu ay",
            [StringId.FilterCriteriaToStringFunctionLocalDateTimeThisYear] = "Bu yıl",
            [StringId.FilterCriteriaToStringFunctionLocalDateTimeLastWeek] = "Geçen hafta",
            [StringId.FilterCriteriaToStringFunctionLocalDateTimeNextWeek] = "Gelecek hafta",
            [StringId.FilterCriteriaToStringFunctionLocalDateTimeNextMonth] = "Gelecek ay",
            [StringId.FilterCriteriaToStringFunctionLocalDateTimeNextYear] = "Gelecek yıl",
            [StringId.FilterCriteriaToStringFunctionLocalDateTimeNow] = "Şimdi",
            [StringId.FilterCriteriaToStringFunctionIsThisWeek] = "Bu haftadır",
            [StringId.FilterCriteriaToStringFunctionIsThisMonth] = "Bu aydır",
            [StringId.FilterCriteriaToStringFunctionIsThisYear] = "Bu yıldır",
            [StringId.FilterCriteriaToStringFunctionIsOutlookIntervalToday] = "Bugündür",
            [StringId.FilterCriteriaToStringFunctionIsOutlookIntervalYesterday] = "Dündür",
            [StringId.FilterCriteriaToStringFunctionIsOutlookIntervalTomorrow] = "Yarındır",
        };

        public override string GetLocalizedString(StringId id)
            => Ceviri.TryGetValue(id, out var metin) ? metin : base.GetLocalizedString(id);
    }

    // ---- Tablo (GridControl) ----

    private sealed class TabloYazilari : GridLocalizer
    {
        private static readonly Dictionary<GridStringId, string> Ceviri = new()
        {
            [GridStringId.FilterPanelCustomizeButton] = "Filtreyi Düzenle",
            [GridStringId.FilterBuilderCaption] = "Filtre Düzenleyici",
            [GridStringId.FilterBuilderOkButton] = "&Tamam",
            [GridStringId.FilterBuilderCancelButton] = "İ&ptal",
            [GridStringId.FilterBuilderApplyButton] = "&Uygula",
            [GridStringId.PopupFilterAll] = "(Tümü)",
            [GridStringId.PopupFilterCustom] = "(Özel)",
            [GridStringId.PopupFilterBlanks] = "(Boş olanlar)",
            [GridStringId.PopupFilterNonBlanks] = "(Dolu olanlar)",
            [GridStringId.CustomFilterDialogFormCaption] = "Özel Filtre",
            [GridStringId.CustomFilterDialogCaption] = "Şu satırları göster:",
            [GridStringId.CustomFilterDialogRadioAnd] = "&Ve",
            [GridStringId.CustomFilterDialogRadioOr] = "V&eya",
            [GridStringId.CustomFilterDialogOkButton] = "&Tamam",
            [GridStringId.CustomFilterDialogCancelButton] = "İ&ptal",
            [GridStringId.CustomFilterDialogClearFilter] = "Filtreyi &Temizle",
            [GridStringId.CustomFilterDialogEmptyValue] = "(Değer girin)",
            [GridStringId.CustomFilterDialogEmptyOperator] = "(İşlem seçin)",
            [GridStringId.WindowErrorCaption] = "Hata",
            [GridStringId.WindowWarningCaption] = "Uyarı",
            [GridStringId.ColumnViewExceptionMessage] = "Değeri düzeltmek ister misiniz?",
            [GridStringId.MenuColumnSortAscending] = "Artan Sırala",
            [GridStringId.MenuColumnSortDescending] = "Azalan Sırala",
            [GridStringId.MenuColumnClearSorting] = "Sıralamayı Kaldır",
            [GridStringId.MenuColumnClearAllSorting] = "Tüm Sıralamaları Kaldır",
            [GridStringId.MenuColumnGroup] = "Bu Sütuna Göre Grupla",
            [GridStringId.MenuColumnUnGroup] = "Gruplamayı Kaldır",
            [GridStringId.MenuColumnShowColumn] = "Bu Sütunu Göster",
            [GridStringId.MenuColumnRemoveColumn] = "Bu Sütunu Gizle",
            [GridStringId.MenuColumnColumnCustomization] = "Sütun Seçici",
            [GridStringId.MenuColumnBestFit] = "En Uygun Genişlik",
            [GridStringId.MenuColumnBestFitAllColumns] = "En Uygun Genişlik (tüm sütunlar)",
            [GridStringId.MenuColumnFilterEditor] = "Filtre Düzenleyici...",
            [GridStringId.MenuColumnClearFilter] = "Filtreyi Temizle",
            [GridStringId.MenuColumnShowAutoFilter] = "Sütun Filtresini Göster",
            [GridStringId.MenuColumnAutoFilterRowShow] = "Filtre Satırını Göster",
            [GridStringId.MenuColumnAutoFilterRowHide] = "Filtre Satırını Gizle",
            [GridStringId.MenuColumnFindFilterShow] = "Arama Panelini Göster",
            [GridStringId.MenuColumnFindFilterHide] = "Arama Panelini Gizle",
            [GridStringId.MenuColumnGroupBox] = "Gruplama Alanı",
            [GridStringId.MenuColumnConditionalFormatting] = "Koşullu Biçimlendirme",
            [GridStringId.MenuColumnExpressionEditor] = "İfade Düzenleyici...",
            [GridStringId.MenuGroupPanelShow] = "Gruplama Alanını Göster",
            [GridStringId.MenuGroupPanelHide] = "Gruplama Alanını Gizle",
            [GridStringId.MenuGroupPanelFullExpand] = "Tümünü Aç",
            [GridStringId.MenuGroupPanelFullCollapse] = "Tümünü Kapat",
            [GridStringId.MenuGroupPanelClearGrouping] = "Gruplamayı Temizle",
            [GridStringId.MenuGroupRowExpand] = "Aç",
            [GridStringId.MenuGroupRowCollapse] = "Kapat",
            [GridStringId.MenuFooterSum] = "Toplam",
            [GridStringId.MenuFooterMin] = "En Küçük",
            [GridStringId.MenuFooterMax] = "En Büyük",
            [GridStringId.MenuFooterCount] = "Sayı",
            [GridStringId.MenuFooterAverage] = "Ortalama",
            [GridStringId.MenuFooterNone] = "Yok",
            [GridStringId.MenuFooterSumFormat] = "Toplam={0:0.##}",
            [GridStringId.MenuFooterAverageFormat] = "Ort.={0:0.##}",
            [GridStringId.MenuFooterMinFormat] = "En az={0}",
            [GridStringId.MenuFooterMaxFormat] = "En çok={0}",
            [GridStringId.GridGroupPanelText] = "Gruplamak için bir sütun başlığını buraya sürükleyin",
            [GridStringId.FindControlFindButton] = "Bul",
            [GridStringId.FindControlClearButton] = "Temizle",
            [GridStringId.FindControlNextButton] = "Sonraki",
            [GridStringId.FindControlPrevButton] = "Önceki",
            [GridStringId.FindNullPrompt] = "Aramak için yazın...",
            [GridStringId.NoSearchResults] = "Sonuç bulunamadı.",
            [GridStringId.SearchLookUpMissingRows] = "Tüm satırları görmek için ENTER'a basın veya Bul'a tıklayın.\nAramak için yazıp ENTER'a basın.",
            [GridStringId.SearchLookUpAddNewButton] = "Yeni Ekle",
            [GridStringId.CustomizationCaption] = "Özelleştirme",
            [GridStringId.CustomizationColumns] = "Sütunlar",
            [GridStringId.CustomizationFormColumnHint] = "Sütunları buraya sürükleyip bırakın",
            [GridStringId.CheckboxSelectorColumnCaption] = "Seçim",
            [GridStringId.EditFormUpdateButton] = "Güncelle",
            [GridStringId.EditFormCancelButton] = "İptal",
        };

        public override string GetLocalizedString(GridStringId id)
            => Ceviri.TryGetValue(id, out var metin) ? metin : base.GetLocalizedString(id);
    }

    // ---- Dosya kaydetme / açma pencereleri (XtraSaveFileDialog) ----

    private sealed class PencereYazilari : DialogsLocalizer
    {
        private static readonly Dictionary<DialogsStringId, string> Ceviri = new()
        {
            [DialogsStringId.SaveFileDialogDefaultTitle] = "Farklı Kaydet",
            [DialogsStringId.OpenFileDialogDefaultTitle] = "Aç",
            [DialogsStringId.SaveFileDialogOkButtonText] = "Kaydet",
            [DialogsStringId.OpenFileDialogOkButtonText] = "Aç",
            [DialogsStringId.OkButtonText] = "Tamam",
            [DialogsStringId.CancelButtonText] = "İptal",
            [DialogsStringId.FileNameLabelText] = "Dosya adı:",
            [DialogsStringId.NewFolderButtonText] = "Yeni Klasör",
            [DialogsStringId.NewFolderText] = "Yeni Klasör",
            [DialogsStringId.MakeNewFolderButtonText] = "Yeni Klasör Oluştur",
            [DialogsStringId.FolderBrowserDialogDefaultTitle] = "Klasör Seç",
            [DialogsStringId.OverwritePromptMessage] = "{0} zaten var.\nÜzerine yazılsın mı?",
            [DialogsStringId.CreatePromptMessage] = "{0} yok.\nOluşturulsun mu?",
            [DialogsStringId.PromptMessagesCaption] = "Kaydetmeyi Onayla",
            [DialogsStringId.MessageBoxCaption] = "Hata",
            [DialogsStringId.PathNotExistsMessage] = "Bu konum bulunamadı.\nYolu kontrol edip tekrar deneyin.",
            [DialogsStringId.FileNotFoundMessage] = "Dosya bulunamadı.\nDosya adını kontrol edip tekrar deneyin.",
            [DialogsStringId.InvalidFileNameMessage] = "Dosya adı geçersiz.",
            [DialogsStringId.InvalidFolderNameMessage] = "Klasör adı geçersiz.",
            [DialogsStringId.FileIsReadOnlyMessage] = "Bu dosya salt okunur.\nFarklı bir dosya adıyla tekrar deneyin.",
            [DialogsStringId.DetailsView_NameColumnCaption] = "Ad",
            [DialogsStringId.DetailsView_DateModifiedColumnCaption] = "Değiştirilme tarihi",
            [DialogsStringId.DetailsView_TypeColumnCaption] = "Tür",
            [DialogsStringId.DetailsView_SizeColumnCaption] = "Boyut",
            [DialogsStringId.ExtraLargeViewMode] = "Çok büyük simgeler",
            [DialogsStringId.LargeViewMode] = "Büyük simgeler",
            [DialogsStringId.MediumViewMode] = "Orta boy simgeler",
            [DialogsStringId.SmallViewMode] = "Küçük simgeler",
            [DialogsStringId.ListViewMode] = "Liste",
            [DialogsStringId.DetailsViewMode] = "Ayrıntılar",
            [DialogsStringId.TilesViewMode] = "Döşemeler",
            [DialogsStringId.ContentViewMode] = "İçerik",
            [DialogsStringId.ItemsEnumerationViewText] = "Yükleniyor...",
            [DialogsStringId.EmptyViewText] = "Bu klasör boş.",
            [DialogsStringId.FileNotSelectedText] = "Önizleme için bir dosya seçin.",
            [DialogsStringId.NoPreviewAvailableText] = "Önizleme yok.",
            [DialogsStringId.ContextMenuOpenCommandText] = "&Aç",
            [DialogsStringId.ContextMenuCutCommandText] = "&Kes",
            [DialogsStringId.ContextMenuCopyCommandText] = "K&opyala",
            [DialogsStringId.ContextMenuPasteCommandText] = "&Yapıştır",
            [DialogsStringId.ContextMenuRenameCommandText] = "&Yeniden Adlandır",
            [DialogsStringId.ContextMenuDeleteCommandText] = "&Sil",
            [DialogsStringId.ContextMenuPropertiesCommandText] = "Ö&zellikler",
            [DialogsStringId.UserCustomWildcard] = "Özel",
        };

        public override string GetLocalizedString(DialogsStringId id)
            => Ceviri.TryGetValue(id, out var metin) ? metin : base.GetLocalizedString(id);
    }

    // ---- Sütun filtresi açılır listesi ----

    private sealed class FiltreYazilari : FilteringLocalizer
    {
        private static readonly Dictionary<FilteringLocalizerStringId, string> Ceviri = new()
        {
            [FilteringLocalizerStringId.FromName] = "Başlangıç",
            [FilteringLocalizerStringId.ToName] = "Bitiş",
            [FilteringLocalizerStringId.TrueName] = "Evet",
            [FilteringLocalizerStringId.FalseName] = "Hayır",
            [FilteringLocalizerStringId.DefaultName] = "Varsayılan",
            [FilteringLocalizerStringId.SelectAllName] = "(Tümü)",
            [FilteringLocalizerStringId.NullName] = "(Boş)",
            [FilteringLocalizerStringId.EmptyName] = "(Boş)",
            [FilteringLocalizerStringId.BlanksName] = "(Boş olanlar)",
            [FilteringLocalizerStringId.NonBlanksName] = "(Dolu olanlar)",
            [FilteringLocalizerStringId.MenuSelectAllName] = "Tümünü Seç",
            [FilteringLocalizerStringId.MenuClearSelectionName] = "Seçimi Temizle",
            [FilteringLocalizerStringId.MenuInvertSelectionName] = "Seçimi Tersine Çevir",
            [FilteringLocalizerStringId.MenuResetFilter] = "Filtreyi Sıfırla",
            [FilteringLocalizerStringId.MenuResetAllFilters] = "Tüm Filtreleri Sıfırla",
        };

        public override string GetLocalizedString(FilteringLocalizerStringId id)
            => Ceviri.TryGetValue(id, out var metin) ? metin : base.GetLocalizedString(id);
    }

    private sealed class FiltrePaneliYazilari : FilterPanelLocalizer
    {
        private static readonly Dictionary<FilterPanelLocalizerStringId, string> Ceviri = new()
        {
            [FilterPanelLocalizerStringId.FromSeparator] = "başlangıç",
            [FilterPanelLocalizerStringId.ToSeparator] = "bitiş",
            [FilterPanelLocalizerStringId.AndSeparator] = "ve",
            [FilterPanelLocalizerStringId.EmptyFilterText] = "Filtre uygulanmadı",
        };

        public override string GetLocalizedString(FilterPanelLocalizerStringId id)
            => Ceviri.TryGetValue(id, out var metin) ? metin : base.GetLocalizedString(id);
    }

    // ---- Bakım takvimi (SchedulerControl) ----

    private sealed class TakvimYazilari : SchedulerLocalizer
    {
        private static readonly Dictionary<SchedulerStringId, string> Ceviri = new()
        {
            [SchedulerStringId.Caption_AllDay] = "Tüm gün",
            [SchedulerStringId.Caption_UntitledAppointment] = "Adsız",
            [SchedulerStringId.Caption_ResourceNone] = "(Yok)",
            [SchedulerStringId.Caption_ResourceAll] = "(Tümü)",
            [SchedulerStringId.MenuCmd_GotoToday] = "&Bugüne Git",
            [SchedulerStringId.MenuCmd_GotoThisDay] = "Bu &Güne Git",
            [SchedulerStringId.MenuCmd_GotoDate] = "&Tarihe Git...",
            [SchedulerStringId.MenuCmd_SwitchToDayView] = "&Gün Görünümü",
            [SchedulerStringId.MenuCmd_SwitchToWorkWeekView] = "&İş Haftası Görünümü",
            [SchedulerStringId.MenuCmd_SwitchToWeekView] = "&Hafta Görünümü",
            [SchedulerStringId.MenuCmd_SwitchToMonthView] = "&Ay Görünümü",
            [SchedulerStringId.MenuCmd_SwitchToAgendaView] = "A&janda Görünümü",
            [SchedulerStringId.Abbr_Day] = "gün",
            [SchedulerStringId.Abbr_Days] = "gün",
            [SchedulerStringId.Abbr_Week] = "hafta",
            [SchedulerStringId.Abbr_Weeks] = "hafta",
            [SchedulerStringId.Abbr_Month] = "ay",
            [SchedulerStringId.Abbr_Months] = "ay",
            [SchedulerStringId.Caption_StartTime] = "Başlangıç: {0}",
        };

        public override string GetLocalizedString(SchedulerStringId id)
            => Ceviri.TryGetValue(id, out var metin) ? metin : base.GetLocalizedString(id);
    }

    // ---- Rapor önizlemesi ve dışa aktarma ----

    private sealed class OnizlemeYazilari : PreviewLocalizer
    {
        private static readonly Dictionary<PreviewStringId, string> Ceviri = new()
        {
            [PreviewStringId.Msg_CreatingDocument] = "Rapor hazırlanıyor...",
            [PreviewStringId.Msg_ExportingDocument] = "Dışa aktarılıyor...",
            [PreviewStringId.Msg_EmptyDocument] = "Raporda gösterilecek sayfa yok.",
            [PreviewStringId.Msg_ErrorTitle] = "Hata",
            [PreviewStringId.Msg_Progress_Creating] = "Hazırlanıyor",
            [PreviewStringId.Msg_Progress_Printing] = "Yazdırılıyor",
            [PreviewStringId.Msg_Progress_Exporting] = "Dışa aktarılıyor",
            [PreviewStringId.Msg_NeedPrinter] = "Bilgisayarda yüklü yazıcı yok.",
            [PreviewStringId.Msg_WrongPrinting] = "Yazdırılırken bir hata oluştu.",
            [PreviewStringId.Msg_CannotAccessFile] = "\"{0}\" dosyası başka bir programda açık olduğu için yazılamıyor.",
            [PreviewStringId.Msg_FileReadOnly] = "\"{0}\" dosyası salt okunur; farklı bir dosya adıyla tekrar deneyin.",
            [PreviewStringId.Msg_OpenFileQuestion] = "Dosya açılsın mı?",
            [PreviewStringId.Msg_OpenFileQuestionCaption] = "Dışa Aktar",
            [PreviewStringId.SB_PageOfPages] = "Sayfa {0} / {1}",
            [PreviewStringId.SB_PageInfo] = "{0} / {1}",
            [PreviewStringId.SB_PageNone] = "Yok",
            [PreviewStringId.SB_ZoomFactor] = "Yakınlaştırma: ",
            [PreviewStringId.SB_TTip_Stop] = "Durdur",
            [PreviewStringId.TB_TTip_Print] = "Yazdır",
            [PreviewStringId.TB_TTip_PrintDirect] = "Hızlı Yazdır",
            [PreviewStringId.TB_TTip_PageSetup] = "Sayfa Yapısı",
            [PreviewStringId.TB_TTip_ZoomIn] = "Yakınlaştır",
            [PreviewStringId.TB_TTip_ZoomOut] = "Uzaklaştır",
            [PreviewStringId.TB_TTip_Zoom] = "Yakınlaştırma",
            [PreviewStringId.TB_TTip_Search] = "Ara",
            [PreviewStringId.TB_TTip_FirstPage] = "İlk Sayfa",
            [PreviewStringId.TB_TTip_PreviousPage] = "Önceki Sayfa",
            [PreviewStringId.TB_TTip_NextPage] = "Sonraki Sayfa",
            [PreviewStringId.TB_TTip_LastPage] = "Son Sayfa",
            [PreviewStringId.TB_TTip_MultiplePages] = "Çoklu Sayfa",
            [PreviewStringId.TB_TTip_Export] = "Dışa Aktar...",
            [PreviewStringId.MenuItem_PdfDocument] = "PDF Dosyası",
            [PreviewStringId.MenuItem_XlsxDocument] = "Excel Dosyası (XLSX)",
            [PreviewStringId.MenuItem_DocxDocument] = "Word Dosyası (DOCX)",
            [PreviewStringId.MenuItem_GraphicDocument] = "Resim Dosyası",
        };

        public override string GetLocalizedString(PreviewStringId id)
            => Ceviri.TryGetValue(id, out var metin) ? metin : base.GetLocalizedString(id);
    }
}
