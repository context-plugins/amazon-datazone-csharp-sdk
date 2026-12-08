using System;
using System.Text.Json.Serialization;
using AmazonDatazone.Core.Enum;

namespace AmazonDatazone.Models.Enums;

/// <summary>
/// The timezone of the data source run.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TimezoneAmazonDataZoneDataSourcesApi>))]
public sealed class TimezoneAmazonDataZoneDataSourcesApi : OpenStringEnum<TimezoneAmazonDataZoneDataSourcesApi>
{
    private TimezoneAmazonDataZoneDataSourcesApi(string value) : base(value)
    {
    }

    public static readonly TimezoneAmazonDataZoneDataSourcesApi Utc = new("UTC");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi AfricaJohannesburg = new("AFRICA_JOHANNESBURG");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi AmericaMontreal = new("AMERICA_MONTREAL");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi AmericaSaoPaulo = new("AMERICA_SAO_PAULO");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi AsiaBahrain = new("ASIA_BAHRAIN");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi AsiaBangkok = new("ASIA_BANGKOK");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi AsiaCalcutta = new("ASIA_CALCUTTA");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi AsiaDubai = new("ASIA_DUBAI");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi AsiaHongKong = new("ASIA_HONG_KONG");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi AsiaJakarta = new("ASIA_JAKARTA");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi AsiaKualaLumpur = new("ASIA_KUALA_LUMPUR");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi AsiaSeoul = new("ASIA_SEOUL");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi AsiaShanghai = new("ASIA_SHANGHAI");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi AsiaSingapore = new("ASIA_SINGAPORE");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi AsiaTaipei = new("ASIA_TAIPEI");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi AsiaTokyo = new("ASIA_TOKYO");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi AustraliaMelbourne = new("AUSTRALIA_MELBOURNE");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi AustraliaSydney = new("AUSTRALIA_SYDNEY");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi CanadaCentral = new("CANADA_CENTRAL");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi Cet = new("CET");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi Cst6Cdt = new("CST6CDT");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmt = new("ETC_GMT");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmt0 = new("ETC_GMT0");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtAdd0 = new("ETC_GMT_ADD_0");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtAdd1 = new("ETC_GMT_ADD_1");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtAdd10 = new("ETC_GMT_ADD_10");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtAdd11 = new("ETC_GMT_ADD_11");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtAdd12 = new("ETC_GMT_ADD_12");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtAdd2 = new("ETC_GMT_ADD_2");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtAdd3 = new("ETC_GMT_ADD_3");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtAdd4 = new("ETC_GMT_ADD_4");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtAdd5 = new("ETC_GMT_ADD_5");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtAdd6 = new("ETC_GMT_ADD_6");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtAdd7 = new("ETC_GMT_ADD_7");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtAdd8 = new("ETC_GMT_ADD_8");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtAdd9 = new("ETC_GMT_ADD_9");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtNeg0 = new("ETC_GMT_NEG_0");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtNeg1 = new("ETC_GMT_NEG_1");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtNeg10 = new("ETC_GMT_NEG_10");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtNeg11 = new("ETC_GMT_NEG_11");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtNeg12 = new("ETC_GMT_NEG_12");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtNeg13 = new("ETC_GMT_NEG_13");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtNeg14 = new("ETC_GMT_NEG_14");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtNeg2 = new("ETC_GMT_NEG_2");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtNeg3 = new("ETC_GMT_NEG_3");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtNeg4 = new("ETC_GMT_NEG_4");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtNeg5 = new("ETC_GMT_NEG_5");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtNeg6 = new("ETC_GMT_NEG_6");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtNeg7 = new("ETC_GMT_NEG_7");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtNeg8 = new("ETC_GMT_NEG_8");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EtcGmtNeg9 = new("ETC_GMT_NEG_9");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EuropeDublin = new("EUROPE_DUBLIN");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EuropeLondon = new("EUROPE_LONDON");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EuropeParis = new("EUROPE_PARIS");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EuropeStockholm = new("EUROPE_STOCKHOLM");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi EuropeZurich = new("EUROPE_ZURICH");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi Israel = new("ISRAEL");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi MexicoGeneral = new("MEXICO_GENERAL");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi Mst7Mdt = new("MST7MDT");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi PacificAuckland = new("PACIFIC_AUCKLAND");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi UsCentral = new("US_CENTRAL");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi UsEastern = new("US_EASTERN");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi UsMountain = new("US_MOUNTAIN");

    public static readonly TimezoneAmazonDataZoneDataSourcesApi UsPacific = new("US_PACIFIC");

    public TResult Match<TResult>(Func<TResult> onUtc,
        Func<TResult> onAfricaJohannesburg,
        Func<TResult> onAmericaMontreal,
        Func<TResult> onAmericaSaoPaulo,
        Func<TResult> onAsiaBahrain,
        Func<TResult> onAsiaBangkok,
        Func<TResult> onAsiaCalcutta,
        Func<TResult> onAsiaDubai,
        Func<TResult> onAsiaHongKong,
        Func<TResult> onAsiaJakarta,
        Func<TResult> onAsiaKualaLumpur,
        Func<TResult> onAsiaSeoul,
        Func<TResult> onAsiaShanghai,
        Func<TResult> onAsiaSingapore,
        Func<TResult> onAsiaTaipei,
        Func<TResult> onAsiaTokyo,
        Func<TResult> onAustraliaMelbourne,
        Func<TResult> onAustraliaSydney,
        Func<TResult> onCanadaCentral,
        Func<TResult> onCet,
        Func<TResult> onCst6Cdt,
        Func<TResult> onEtcGmt,
        Func<TResult> onEtcGmt0,
        Func<TResult> onEtcGmtAdd0,
        Func<TResult> onEtcGmtAdd1,
        Func<TResult> onEtcGmtAdd10,
        Func<TResult> onEtcGmtAdd11,
        Func<TResult> onEtcGmtAdd12,
        Func<TResult> onEtcGmtAdd2,
        Func<TResult> onEtcGmtAdd3,
        Func<TResult> onEtcGmtAdd4,
        Func<TResult> onEtcGmtAdd5,
        Func<TResult> onEtcGmtAdd6,
        Func<TResult> onEtcGmtAdd7,
        Func<TResult> onEtcGmtAdd8,
        Func<TResult> onEtcGmtAdd9,
        Func<TResult> onEtcGmtNeg0,
        Func<TResult> onEtcGmtNeg1,
        Func<TResult> onEtcGmtNeg10,
        Func<TResult> onEtcGmtNeg11,
        Func<TResult> onEtcGmtNeg12,
        Func<TResult> onEtcGmtNeg13,
        Func<TResult> onEtcGmtNeg14,
        Func<TResult> onEtcGmtNeg2,
        Func<TResult> onEtcGmtNeg3,
        Func<TResult> onEtcGmtNeg4,
        Func<TResult> onEtcGmtNeg5,
        Func<TResult> onEtcGmtNeg6,
        Func<TResult> onEtcGmtNeg7,
        Func<TResult> onEtcGmtNeg8,
        Func<TResult> onEtcGmtNeg9,
        Func<TResult> onEuropeDublin,
        Func<TResult> onEuropeLondon,
        Func<TResult> onEuropeParis,
        Func<TResult> onEuropeStockholm,
        Func<TResult> onEuropeZurich,
        Func<TResult> onIsrael,
        Func<TResult> onMexicoGeneral,
        Func<TResult> onMst7Mdt,
        Func<TResult> onPacificAuckland,
        Func<TResult> onUsCentral,
        Func<TResult> onUsEastern,
        Func<TResult> onUsMountain,
        Func<TResult> onUsPacific,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Utc => onUtc(),
            _ when this == AfricaJohannesburg => onAfricaJohannesburg(),
            _ when this == AmericaMontreal => onAmericaMontreal(),
            _ when this == AmericaSaoPaulo => onAmericaSaoPaulo(),
            _ when this == AsiaBahrain => onAsiaBahrain(),
            _ when this == AsiaBangkok => onAsiaBangkok(),
            _ when this == AsiaCalcutta => onAsiaCalcutta(),
            _ when this == AsiaDubai => onAsiaDubai(),
            _ when this == AsiaHongKong => onAsiaHongKong(),
            _ when this == AsiaJakarta => onAsiaJakarta(),
            _ when this == AsiaKualaLumpur => onAsiaKualaLumpur(),
            _ when this == AsiaSeoul => onAsiaSeoul(),
            _ when this == AsiaShanghai => onAsiaShanghai(),
            _ when this == AsiaSingapore => onAsiaSingapore(),
            _ when this == AsiaTaipei => onAsiaTaipei(),
            _ when this == AsiaTokyo => onAsiaTokyo(),
            _ when this == AustraliaMelbourne => onAustraliaMelbourne(),
            _ when this == AustraliaSydney => onAustraliaSydney(),
            _ when this == CanadaCentral => onCanadaCentral(),
            _ when this == Cet => onCet(),
            _ when this == Cst6Cdt => onCst6Cdt(),
            _ when this == EtcGmt => onEtcGmt(),
            _ when this == EtcGmt0 => onEtcGmt0(),
            _ when this == EtcGmtAdd0 => onEtcGmtAdd0(),
            _ when this == EtcGmtAdd1 => onEtcGmtAdd1(),
            _ when this == EtcGmtAdd10 => onEtcGmtAdd10(),
            _ when this == EtcGmtAdd11 => onEtcGmtAdd11(),
            _ when this == EtcGmtAdd12 => onEtcGmtAdd12(),
            _ when this == EtcGmtAdd2 => onEtcGmtAdd2(),
            _ when this == EtcGmtAdd3 => onEtcGmtAdd3(),
            _ when this == EtcGmtAdd4 => onEtcGmtAdd4(),
            _ when this == EtcGmtAdd5 => onEtcGmtAdd5(),
            _ when this == EtcGmtAdd6 => onEtcGmtAdd6(),
            _ when this == EtcGmtAdd7 => onEtcGmtAdd7(),
            _ when this == EtcGmtAdd8 => onEtcGmtAdd8(),
            _ when this == EtcGmtAdd9 => onEtcGmtAdd9(),
            _ when this == EtcGmtNeg0 => onEtcGmtNeg0(),
            _ when this == EtcGmtNeg1 => onEtcGmtNeg1(),
            _ when this == EtcGmtNeg10 => onEtcGmtNeg10(),
            _ when this == EtcGmtNeg11 => onEtcGmtNeg11(),
            _ when this == EtcGmtNeg12 => onEtcGmtNeg12(),
            _ when this == EtcGmtNeg13 => onEtcGmtNeg13(),
            _ when this == EtcGmtNeg14 => onEtcGmtNeg14(),
            _ when this == EtcGmtNeg2 => onEtcGmtNeg2(),
            _ when this == EtcGmtNeg3 => onEtcGmtNeg3(),
            _ when this == EtcGmtNeg4 => onEtcGmtNeg4(),
            _ when this == EtcGmtNeg5 => onEtcGmtNeg5(),
            _ when this == EtcGmtNeg6 => onEtcGmtNeg6(),
            _ when this == EtcGmtNeg7 => onEtcGmtNeg7(),
            _ when this == EtcGmtNeg8 => onEtcGmtNeg8(),
            _ when this == EtcGmtNeg9 => onEtcGmtNeg9(),
            _ when this == EuropeDublin => onEuropeDublin(),
            _ when this == EuropeLondon => onEuropeLondon(),
            _ when this == EuropeParis => onEuropeParis(),
            _ when this == EuropeStockholm => onEuropeStockholm(),
            _ when this == EuropeZurich => onEuropeZurich(),
            _ when this == Israel => onIsrael(),
            _ when this == MexicoGeneral => onMexicoGeneral(),
            _ when this == Mst7Mdt => onMst7Mdt(),
            _ when this == PacificAuckland => onPacificAuckland(),
            _ when this == UsCentral => onUsCentral(),
            _ when this == UsEastern => onUsEastern(),
            _ when this == UsMountain => onUsMountain(),
            _ when this == UsPacific => onUsPacific(),
            _ => otherwise(Value)
        };

    public void Match(Action onUtc,
        Action onAfricaJohannesburg,
        Action onAmericaMontreal,
        Action onAmericaSaoPaulo,
        Action onAsiaBahrain,
        Action onAsiaBangkok,
        Action onAsiaCalcutta,
        Action onAsiaDubai,
        Action onAsiaHongKong,
        Action onAsiaJakarta,
        Action onAsiaKualaLumpur,
        Action onAsiaSeoul,
        Action onAsiaShanghai,
        Action onAsiaSingapore,
        Action onAsiaTaipei,
        Action onAsiaTokyo,
        Action onAustraliaMelbourne,
        Action onAustraliaSydney,
        Action onCanadaCentral,
        Action onCet,
        Action onCst6Cdt,
        Action onEtcGmt,
        Action onEtcGmt0,
        Action onEtcGmtAdd0,
        Action onEtcGmtAdd1,
        Action onEtcGmtAdd10,
        Action onEtcGmtAdd11,
        Action onEtcGmtAdd12,
        Action onEtcGmtAdd2,
        Action onEtcGmtAdd3,
        Action onEtcGmtAdd4,
        Action onEtcGmtAdd5,
        Action onEtcGmtAdd6,
        Action onEtcGmtAdd7,
        Action onEtcGmtAdd8,
        Action onEtcGmtAdd9,
        Action onEtcGmtNeg0,
        Action onEtcGmtNeg1,
        Action onEtcGmtNeg10,
        Action onEtcGmtNeg11,
        Action onEtcGmtNeg12,
        Action onEtcGmtNeg13,
        Action onEtcGmtNeg14,
        Action onEtcGmtNeg2,
        Action onEtcGmtNeg3,
        Action onEtcGmtNeg4,
        Action onEtcGmtNeg5,
        Action onEtcGmtNeg6,
        Action onEtcGmtNeg7,
        Action onEtcGmtNeg8,
        Action onEtcGmtNeg9,
        Action onEuropeDublin,
        Action onEuropeLondon,
        Action onEuropeParis,
        Action onEuropeStockholm,
        Action onEuropeZurich,
        Action onIsrael,
        Action onMexicoGeneral,
        Action onMst7Mdt,
        Action onPacificAuckland,
        Action onUsCentral,
        Action onUsEastern,
        Action onUsMountain,
        Action onUsPacific,
        Action<string> otherwise)
    {
        if (this == Utc) onUtc();
        else if (this == AfricaJohannesburg) onAfricaJohannesburg();
        else if (this == AmericaMontreal) onAmericaMontreal();
        else if (this == AmericaSaoPaulo) onAmericaSaoPaulo();
        else if (this == AsiaBahrain) onAsiaBahrain();
        else if (this == AsiaBangkok) onAsiaBangkok();
        else if (this == AsiaCalcutta) onAsiaCalcutta();
        else if (this == AsiaDubai) onAsiaDubai();
        else if (this == AsiaHongKong) onAsiaHongKong();
        else if (this == AsiaJakarta) onAsiaJakarta();
        else if (this == AsiaKualaLumpur) onAsiaKualaLumpur();
        else if (this == AsiaSeoul) onAsiaSeoul();
        else if (this == AsiaShanghai) onAsiaShanghai();
        else if (this == AsiaSingapore) onAsiaSingapore();
        else if (this == AsiaTaipei) onAsiaTaipei();
        else if (this == AsiaTokyo) onAsiaTokyo();
        else if (this == AustraliaMelbourne) onAustraliaMelbourne();
        else if (this == AustraliaSydney) onAustraliaSydney();
        else if (this == CanadaCentral) onCanadaCentral();
        else if (this == Cet) onCet();
        else if (this == Cst6Cdt) onCst6Cdt();
        else if (this == EtcGmt) onEtcGmt();
        else if (this == EtcGmt0) onEtcGmt0();
        else if (this == EtcGmtAdd0) onEtcGmtAdd0();
        else if (this == EtcGmtAdd1) onEtcGmtAdd1();
        else if (this == EtcGmtAdd10) onEtcGmtAdd10();
        else if (this == EtcGmtAdd11) onEtcGmtAdd11();
        else if (this == EtcGmtAdd12) onEtcGmtAdd12();
        else if (this == EtcGmtAdd2) onEtcGmtAdd2();
        else if (this == EtcGmtAdd3) onEtcGmtAdd3();
        else if (this == EtcGmtAdd4) onEtcGmtAdd4();
        else if (this == EtcGmtAdd5) onEtcGmtAdd5();
        else if (this == EtcGmtAdd6) onEtcGmtAdd6();
        else if (this == EtcGmtAdd7) onEtcGmtAdd7();
        else if (this == EtcGmtAdd8) onEtcGmtAdd8();
        else if (this == EtcGmtAdd9) onEtcGmtAdd9();
        else if (this == EtcGmtNeg0) onEtcGmtNeg0();
        else if (this == EtcGmtNeg1) onEtcGmtNeg1();
        else if (this == EtcGmtNeg10) onEtcGmtNeg10();
        else if (this == EtcGmtNeg11) onEtcGmtNeg11();
        else if (this == EtcGmtNeg12) onEtcGmtNeg12();
        else if (this == EtcGmtNeg13) onEtcGmtNeg13();
        else if (this == EtcGmtNeg14) onEtcGmtNeg14();
        else if (this == EtcGmtNeg2) onEtcGmtNeg2();
        else if (this == EtcGmtNeg3) onEtcGmtNeg3();
        else if (this == EtcGmtNeg4) onEtcGmtNeg4();
        else if (this == EtcGmtNeg5) onEtcGmtNeg5();
        else if (this == EtcGmtNeg6) onEtcGmtNeg6();
        else if (this == EtcGmtNeg7) onEtcGmtNeg7();
        else if (this == EtcGmtNeg8) onEtcGmtNeg8();
        else if (this == EtcGmtNeg9) onEtcGmtNeg9();
        else if (this == EuropeDublin) onEuropeDublin();
        else if (this == EuropeLondon) onEuropeLondon();
        else if (this == EuropeParis) onEuropeParis();
        else if (this == EuropeStockholm) onEuropeStockholm();
        else if (this == EuropeZurich) onEuropeZurich();
        else if (this == Israel) onIsrael();
        else if (this == MexicoGeneral) onMexicoGeneral();
        else if (this == Mst7Mdt) onMst7Mdt();
        else if (this == PacificAuckland) onPacificAuckland();
        else if (this == UsCentral) onUsCentral();
        else if (this == UsEastern) onUsEastern();
        else if (this == UsMountain) onUsMountain();
        else if (this == UsPacific) onUsPacific();
        else otherwise(Value);
    }
}
