using System;
using System.Globalization;

internal static class PlaytestTextLog
{
    private static readonly CultureInfo Slovak = CultureInfo.GetCultureInfo("sk-SK");

    public static string Event(string action, GameplayEventData data)
    {
        string description = action switch
        {
            "player_position" or "free_roam_sector" => null,
            "session_start" => "Začiatok relácie",
            "mission_start" => $"Začiatok misie {Label(data.missionId)} (pokus {data.attempt})",
            "objective_complete" => $"Splnený cieľ {Label(data.objectiveId)} v misii {Label(data.missionId)}",
            "choice_selected" => $"Voľba v dialógu {Label(data.dialogueId)} – {Choice(data)}",
            "item_collected" => $"Získaný predmet {Label(data.itemId)}",
            "mission_failed" => $"Misia {Label(data.missionId)} zlyhala – {Reason(data.reason)}",
            "mission_complete" => $"Dokončená misia {Label(data.missionId)} za {Seconds(data.duration)} ({data.score} bodov)",
            "campaign_complete" => $"Kampaň dokončená ({data.totalScore} bodov)",
            "police_alert" => $"Polícia začala prenasledovanie – {Reason(data.reason)}",
            "police_escape" => "Úspešný únik pred políciou",
            "police_arrest" => "Polícia zatkla hráča",
            "drug_sale_attempt" => $"Ponuka pre {Label(data.actorId)} – {Label(data.itemId)} ({Reason(data.reason)})",
            "drug_sale_completed" => $"Predaj pre {Label(data.actorId)} – {data.quantity}× {Label(data.itemId)} za {Cash(data.cash)}",
            "warehouse_purchase" => $"Nákup vo warehouse – {Label(data.itemId)} za {Cash(data.cash)}",
            "camera_mode" => data.reason == "initial" ? $"Počiatočná kamera {Camera(data.cameraMode)}" : $"Kamera prepnutá na {Camera(data.cameraMode)}",
            "free_roam_start" => "Prechod do Free Roam",
            "campaign_restart" => "Spustenie novej kampane",
            "player_idle" => $"Hráč je bez vstupu {Seconds(data.idleSeconds)}",
            "player_active_again" => $"Hráč pokračuje po {Seconds(data.idleSeconds)} bez vstupu",
            "playtest_exit" => Exit(data),
            "playtest_progress" => $"Priebežný čas – misie {Seconds(data.missionSeconds)}, Free Roam {Seconds(data.freeRoamSeconds)}",
            "validation_run" => $"Overovací test ({Label(data.reason)})",
            _ => Label(action)
        };
        return description == null ? null : $"[+{Seconds(data.sessionSeconds)}] [HRANIE] {description}";
    }

    public static string Summary(GameplayEventData data, GameplayEventData exit)
    {
        string camera = data.usedFps && data.usedTps ? "FPS, TPS" : Camera(data.cameraMode);
        return string.Join(Environment.NewLine,
            "",
            "================== SÚHRN RELÁCIE ==================",
            $"Trvanie relácie                {Seconds(data.duration)}",
            $"Aktívny čas hrania             {Seconds(data.activePlaySeconds)}",
            $"  Misie                        {Seconds(data.missionSeconds)}",
            $"  Free Roam                    {Seconds(data.freeRoamSeconds)}",
            $"Úspešné úniky pred políciou     {data.policeEscapes}",
            $"Zatknutia                      {data.policeArrests}",
            $"Pokusy o predaj drog           {data.saleAttempts}",
            $"Úspešné predaje drog           {data.salesCompleted}",
            $"Predané kusy a zárobok         {data.unitsSold} ks, {Cash(data.saleIncome)}",
            $"Výdavky vo warehouse          {Cash(data.warehouseCashSpent)}",
            $"Kamera                         {camera} (počet prepnutí {data.cameraSwitches})",
            $"Štýl hrania                    {Style(data)}",
            $"Podklady pre odhad             Splnené ciele {data.missionObjectives}, oblasti vo Free Roam {data.exploredSectors}",
            $"Kampaň dokončená               {(data.completed ? "áno" : "nie")}",
            $"Odchod                         {(exit == null ? "Nezaznamenaný" : Exit(exit))}",
            "===================================================");
    }

    public static string IncompleteSummary(double duration) => string.Join(Environment.NewLine,
        "", "================== SÚHRN RELÁCIE ==================",
        $"Trvanie relácie                {Seconds(duration)}",
        "Záverečný súhrn hrania nie je dostupný.",
        "===================================================");

    private static string Exit(GameplayEventData data)
    {
        string activity = data.activity switch
        {
            "unfocused" => "okno mimo popredia",
            "game_over" => "koniec hry",
            "results" => "výsledky",
            "paused" => "pauza",
            "dialogue" => "dialóg",
            "input_locked" => "ovládanie pozastavené",
            "playing" => "hra",
            "menu" => "hlavné menu",
            _ => Label(data.activity)
        };
        string location = data.mode != "mission" ? "" : $", misia {Label(data.missionId)}, cieľ {Label(data.objectiveId)}";
        string input = data.activity == "menu" ? "" : $", bez vstupu {Seconds(data.idleSeconds)}";
        return $"{Reason(data.reason)} ({activity}{location}{input})";
    }

    private static string Style(GameplayEventData data) => data.playStyle switch
    {
        "mission_focused" => "Zameraný na misie",
        "exploration_focused" => "Prieskumný",
        "mixed" => "Zmiešaný",
        _ when data.activePlaySeconds < 120 => "Nedostatok údajov (minimum 120 s aktívneho hrania)",
        _ => "Nedostatok údajov na určenie štýlu hrania"
    };

    private static string Reason(string value) => value switch
    {
        "timeout" => "vypršal čas",
        "caught" => "zatknutie",
        "restart" => "reštart misie",
        "alarm_call" => "poplach",
        "visual_detection" => "policajt zbadal hráča",
        "negotiate" => "kupujúci začal vyjednávať",
        "ignore" => "kupujúci ponuku ignoroval",
        "report" => "kupujúci zavolal políciu",
        "application_quit" => "Ukončenie hry",
        "return_to_menu" => "Návrat do hlavného menu",
        "quit_from_menu" => "Ukončenie z hlavného menu",
        "quit_from_pause" => "Ukončenie z pauzy",
        "quit_from_results" => "Ukončenie z obrazovky výsledkov",
        _ => Label(value)
    };

    private static string Choice(GameplayEventData data) =>
        string.IsNullOrEmpty(data.signal) && int.TryParse(data.choice, out int index)
            ? $"možnosť {index + 1}"
            : Label(data.signal);

    private static string Camera(string mode) => mode switch
    {
        "fps" => "FPS",
        "tps" => "TPS",
        _ => "Nezaznamenaná"
    };

    private static string Label(string value) => string.IsNullOrWhiteSpace(value) ? "neuvedené" : value.Replace('_', ' ');
    private static string Seconds(double seconds) => seconds.ToString("0.0", Slovak) + " s";
    private static string Cash(long cash) => "$" + cash.ToString("N0", Slovak);
}
